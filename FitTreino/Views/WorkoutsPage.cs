using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;
using Microsoft.Maui.Controls.Shapes;

namespace FitTreino.Views;

public sealed class WorkoutsPage : ContentPage
{
    private readonly GymDao _database;
    private readonly WorkoutsViewModel _viewModel;
    private readonly CollectionView _list;

    public WorkoutsPage(GymDao database)
    {
        _database = database;
        _viewModel = new WorkoutsViewModel(database);
        BindingContext = _viewModel;
        Title = "Treinos";
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20, 20, 20, 0);

        var search = UiKit.Entry("Buscar por nome ou nível");
        search.TextChanged += async (_, e) =>
        {
            _viewModel.SearchText = e.NewTextValue ?? string.Empty;
            await _viewModel.LoadAsync();
        };

        var addButton = UiKit.PrimaryButton("Novo treino");
        addButton.Clicked += async (_, _) => await OpenWorkoutFormAsync(null);

        _list = new CollectionView
        {
            SelectionMode = SelectionMode.None,
            ItemsSource = _viewModel.Workouts,
            EmptyView = new VerticalStackLayout
            {
                Spacing = 4,
                Margin = new Thickness(0, 40),
                Children =
                {
                    new Label { Text = "Nenhum treino por aqui", FontFamily = UiKit.Semibold, FontSize = 16, TextColor = UiKit.MainText, HorizontalTextAlignment = TextAlignment.Center },
                    new Label { Text = "Toque em Novo treino para montar sua primeira ficha.", FontFamily = UiKit.Regular, FontSize = 14, TextColor = UiKit.MutedText, HorizontalTextAlignment = TextAlignment.Center }
                }
            },
            ItemTemplate = new DataTemplate(CreateWorkoutTemplate),
            Footer = new BoxView { HeightRequest = 12, Color = Colors.Transparent }
        };

        var header = new VerticalStackLayout
        {
            Spacing = 12,
            Margin = new Thickness(0, 0, 0, 14),
            Children =
            {
                UiKit.Heading("Meus treinos"),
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
        layout.Add(_list, 0, 1);
        Content = layout;
    }

    private View CreateWorkoutTemplate()
    {
        var name = new Label { FontSize = 17, FontFamily = UiKit.Semibold, TextColor = UiKit.MainText };
        name.SetBinding(Label.TextProperty, nameof(Workout.Name));

        var level = new Label { FontSize = 12, FontFamily = UiKit.Semibold, TextColor = UiKit.Primary };
        level.SetBinding(Label.TextProperty, nameof(Workout.Level));

        var description = new Label { FontSize = 14, FontFamily = UiKit.Regular, TextColor = UiKit.MutedText, LineBreakMode = LineBreakMode.TailTruncation, MaxLines = 2 };
        description.SetBinding(Label.TextProperty, nameof(Workout.Description));
        description.SetBinding(IsVisibleProperty, new Binding(nameof(Workout.Description), converter: new NotEmptyConverter()));

        var statusDot = new Ellipse { WidthRequest = 8, HeightRequest = 8, VerticalOptions = LayoutOptions.Center };
        statusDot.SetBinding(Shape.FillProperty, new Binding(nameof(Workout.IsActive), converter: new ActiveWorkoutColorConverter()));
        var statusText = new Label { FontSize = 13, FontFamily = UiKit.Regular, TextColor = UiKit.MutedText };
        statusText.SetBinding(Label.TextProperty, new Binding(nameof(Workout.IsActive), converter: new ActiveWorkoutLabelConverter()));

        var chevron = new Label { Text = "›", FontSize = 26, TextColor = UiKit.MutedText, VerticalOptions = LayoutOptions.Center };

        var info = new VerticalStackLayout
        {
            Spacing = 6,
            Children =
            {
                name,
                description,
                new HorizontalStackLayout
                {
                    Spacing = 10,
                    Children =
                    {
                        UiKit.Tag(level),
                        new HorizontalStackLayout { Spacing = 6, VerticalOptions = LayoutOptions.Center, Children = { statusDot, statusText } }
                    }
                }
            }
        };

        var row = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Auto }
            },
            ColumnSpacing = 12
        };
        row.Add(info, 0, 0);
        row.Add(chevron, 1, 0);

        var card = UiKit.CardFrame(row);
        var tap = new TapGestureRecognizer();
        tap.SetBinding(TapGestureRecognizer.CommandParameterProperty, new Binding("."));
        tap.Tapped += async (_, e) =>
        {
            if (e is TappedEventArgs { Parameter: Workout workout })
                await Navigation.PushAsync(new WorkoutDetailsPage(_database, workout.Id));
        };
        card.GestureRecognizers.Add(tap);
        return card;
    }

    private async Task OpenWorkoutFormAsync(Workout? workout)
    {
        await Navigation.PushModalAsync(UiKit.ModalNavigation(new WorkoutFormPage(_database, workout)));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}

public sealed class ActiveWorkoutLabelConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => value is bool active && active ? "Ativo" : "Inativo";

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class ActiveWorkoutColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => new SolidColorBrush(value is bool active && active ? Color.FromArgb("#2F7A4D") : Color.FromArgb("#A3AAB2"));

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}

public sealed class NotEmptyConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => value is string s && !string.IsNullOrWhiteSpace(s);

    public object ConvertBack(object? value, Type targetType, object? parameter, System.Globalization.CultureInfo culture)
        => throw new NotSupportedException();
}
