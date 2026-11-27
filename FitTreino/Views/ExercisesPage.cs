using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class ExercisesPage : ContentPage
{
    private readonly GymDao _database;
    private readonly ExercisesViewModel _viewModel;

    public ExercisesPage(GymDao database)
    {
        _database = database;
        _viewModel = new ExercisesViewModel(database);
        BindingContext = _viewModel;
        Title = "Exercícios";
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20, 20, 20, 0);

        var search = UiKit.Entry("Buscar por exercício ou grupo");
        search.TextChanged += async (_, e) =>
        {
            _viewModel.SearchText = e.NewTextValue ?? string.Empty;
            await _viewModel.LoadAsync();
        };

        var addButton = UiKit.PrimaryButton("Novo exercício");
        addButton.Clicked += async (_, _) => await OpenExerciseFormAsync(null);

        var list = new CollectionView
        {
            SelectionMode = SelectionMode.None,
            ItemsSource = _viewModel.Exercises,
            EmptyView = new VerticalStackLayout
            {
                Spacing = 4,
                Margin = new Thickness(0, 40),
                Children =
                {
                    new Label { Text = "Nenhum exercício encontrado", FontFamily = UiKit.Semibold, FontSize = 16, TextColor = UiKit.MainText, HorizontalTextAlignment = TextAlignment.Center },
                    new Label { Text = "Cadastre um exercício ou mude a busca.", FontFamily = UiKit.Regular, FontSize = 14, TextColor = UiKit.MutedText, HorizontalTextAlignment = TextAlignment.Center }
                }
            },
            ItemTemplate = new DataTemplate(CreateExerciseTemplate),
            Footer = new BoxView { HeightRequest = 12, Color = Colors.Transparent }
        };

        var header = new VerticalStackLayout
        {
            Spacing = 12,
            Margin = new Thickness(0, 0, 0, 14),
            Children =
            {
                UiKit.Heading("Exercícios"),
                UiKit.Field(search),
                addButton
            }
        };

        var layout = new Grid
        {
            RowDefinitions =
            {
                new RowDefinition { Height = GridLength.Auto },
                new RowDefinition { Height = GridLength.Star }
            }
        };
        layout.Add(header, 0, 0);
        layout.Add(list, 0, 1);
        Content = layout;
    }

    private View CreateExerciseTemplate()
    {
        var name = new Label { FontSize = 17, FontFamily = UiKit.Semibold, TextColor = UiKit.MainText };
        name.SetBinding(Label.TextProperty, nameof(Exercise.Name));

        var favorite = new Label { FontSize = 16, TextColor = Color.FromArgb("#D9A400"), VerticalOptions = LayoutOptions.Center };
        favorite.SetBinding(Label.TextProperty, new Binding(nameof(Exercise.IsFavorite), converter: new FavoriteLabelConverter()));

        var titleRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 8
        };
        titleRow.Add(name, 0, 0);
        titleRow.Add(favorite, 1, 0);

        var details = new Label { FontSize = 14, FontFamily = UiKit.Regular, TextColor = UiKit.MutedText };
        details.SetBinding(Label.TextProperty, new MultiBinding
        {
            Bindings =
            {
                new Binding(nameof(Exercise.MuscleGroup)),
                new Binding(nameof(Exercise.Equipment))
            },
            Converter = new GroupAndEquipmentConverter()
        });

        var edit = UiKit.TextButton("Editar");
        edit.SetBinding(Button.CommandParameterProperty, new Binding("."));
        edit.Clicked += async (sender, _) =>
        {
            if (sender is Button button && button.CommandParameter is Exercise exercise)
                await OpenExerciseFormAsync(exercise);
        };

        var delete = UiKit.TextButton("Excluir", UiKit.Danger);
        delete.SetBinding(Button.CommandParameterProperty, new Binding("."));
        delete.Clicked += async (sender, _) =>
        {
            if (sender is Button button && button.CommandParameter is Exercise exercise)
            {
                var confirm = await DisplayAlert("Excluir exercício", $"Excluir {exercise.Name}? Ele também sai dos treinos em que estiver.", "Excluir", "Cancelar");
                if (!confirm) return;
                await _viewModel.DeleteAsync(exercise);
                await UiKit.ShowToastAsync("Exercício excluído.");
            }
        };

        var actions = new HorizontalStackLayout
        {
            Spacing = 12,
            Margin = new Thickness(-4, 2, 0, 0),
            Children = { edit, delete }
        };

        return UiKit.StripedCard(
            new VerticalStackLayout { Spacing = 4, Children = { titleRow, details, actions } },
            new Binding(nameof(Exercise.MuscleGroup), converter: new MuscleColorConverter()));
    }

    private async Task OpenExerciseFormAsync(Exercise? exercise)
    {
        await Navigation.PushModalAsync(UiKit.ModalNavigation(new ExerciseFormPage(_database, exercise)));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}

public sealed class FavoriteLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => value is bool favorite && favorite ? "★" : string.Empty;

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class GroupAndEquipmentConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
    {
        var group = values.Length > 0 ? values[0] as string : null;
        var equipment = values.Length > 1 ? values[1] as string : null;
        return string.IsNullOrWhiteSpace(equipment) ? group ?? string.Empty : $"{group}, {equipment.ToLowerInvariant()}";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}
