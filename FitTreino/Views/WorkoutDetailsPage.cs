using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class WorkoutDetailsPage : ContentPage
{
    private readonly GymDao _database;
    private readonly WorkoutDetailsViewModel _viewModel;

    public WorkoutDetailsPage(GymDao database, int workoutId)
    {
        _database = database;
        _viewModel = new WorkoutDetailsViewModel(database, workoutId);
        BindingContext = _viewModel;
        Title = "Treino";
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20, 16, 20, 0);

        var nameLabel = UiKit.Heading("Treino", 24);
        nameLabel.SetBinding(Label.TextProperty, nameof(WorkoutDetailsViewModel.WorkoutName));

        var descriptionLabel = UiKit.Subheading(string.Empty);
        descriptionLabel.SetBinding(Label.TextProperty, nameof(WorkoutDetailsViewModel.Description));
        descriptionLabel.SetBinding(IsVisibleProperty, new Binding(nameof(WorkoutDetailsViewModel.Description), converter: new NotEmptyConverter()));

        var levelLabel = new Label { TextColor = UiKit.Primary, FontSize = 12, FontFamily = UiKit.Semibold };
        levelLabel.SetBinding(Label.TextProperty, nameof(WorkoutDetailsViewModel.Level));

        var addExercise = UiKit.PrimaryButton("Adicionar exercício");
        addExercise.Clicked += async (_, _) => await OpenExerciseFormAsync(0);

        var list = new CollectionView
        {
            SelectionMode = SelectionMode.None,
            ItemsSource = _viewModel.Items,
            EmptyView = new VerticalStackLayout
            {
                Spacing = 4,
                Margin = new Thickness(0, 40),
                Children =
                {
                    new Label { Text = "Treino sem exercícios", FontFamily = UiKit.Semibold, FontSize = 16, TextColor = UiKit.MainText, HorizontalTextAlignment = TextAlignment.Center },
                    new Label { Text = "Toque em Adicionar exercício para montar a ficha.", FontFamily = UiKit.Regular, FontSize = 14, TextColor = UiKit.MutedText, HorizontalTextAlignment = TextAlignment.Center }
                }
            },
            ItemTemplate = new DataTemplate(CreateWorkoutExerciseTemplate),
            Footer = new BoxView { HeightRequest = 12, Color = Colors.Transparent }
        };

        ToolbarItems.Add(new ToolbarItem
        {
            Text = "Editar",
            Order = ToolbarItemOrder.Primary,
            Priority = 0,
            Command = new Command(async () => await EditWorkoutAsync())
        });
        ToolbarItems.Add(new ToolbarItem
        {
            Text = "Excluir treino",
            Order = ToolbarItemOrder.Secondary,
            Priority = 1,
            Command = new Command(async () => await DeleteWorkoutAsync())
        });

        var header = new VerticalStackLayout
        {
            Spacing = 8,
            Margin = new Thickness(0, 0, 0, 14),
            Children =
            {
                nameLabel,
                UiKit.Tag(levelLabel),
                descriptionLabel,
                new BoxView { HeightRequest = 4, Color = Colors.Transparent },
                addExercise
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

    private View CreateWorkoutExerciseTemplate()
    {
        // Coluna da esquerda: séries × repetições em destaque, como numa ficha escrita.
        var setsReps = new Label
        {
            FontSize = 26,
            FontFamily = UiKit.Semibold,
            TextColor = UiKit.MainText,
            HorizontalTextAlignment = TextAlignment.Center
        };
        setsReps.SetBinding(Label.TextProperty, new MultiBinding
        {
            Bindings = { new Binding(nameof(WorkoutExerciseItem.Sets)), new Binding(nameof(WorkoutExerciseItem.Reps)) },
            StringFormat = "{0}×{1}"
        });
        var setsRepsCaption = UiKit.Body("séries × reps", 11, UiKit.MutedText);
        setsRepsCaption.HorizontalTextAlignment = TextAlignment.Center;

        var prescription = new VerticalStackLayout
        {
            WidthRequest = 84,
            VerticalOptions = LayoutOptions.Center,
            Spacing = 0,
            Children = { setsReps, setsRepsCaption }
        };

        var exerciseName = new Label { FontSize = 16, FontFamily = UiKit.Semibold, TextColor = UiKit.MainText };
        exerciseName.SetBinding(Label.TextProperty, nameof(WorkoutExerciseItem.ExerciseName));

        var meta = new Label { FontSize = 13, FontFamily = UiKit.Regular, TextColor = UiKit.MutedText };
        meta.SetBinding(Label.TextProperty, new MultiBinding
        {
            Bindings = { new Binding(nameof(WorkoutExerciseItem.MuscleGroup)), new Binding(nameof(WorkoutExerciseItem.RestSeconds)) },
            StringFormat = "{0}, descanso de {1}s"
        });

        var notes = new Label { FontSize = 13, FontFamily = UiKit.Regular, TextColor = UiKit.MainText, FontAttributes = FontAttributes.Italic };
        notes.SetBinding(Label.TextProperty, nameof(WorkoutExerciseItem.Notes));
        notes.SetBinding(IsVisibleProperty, new Binding(nameof(WorkoutExerciseItem.Notes), converter: new NotEmptyConverter()));

        var edit = UiKit.TextButton("Editar");
        edit.SetBinding(Button.CommandParameterProperty, new Binding("."));
        edit.Clicked += async (sender, _) =>
        {
            if (sender is Button button && button.CommandParameter is WorkoutExerciseItem item)
                await OpenExerciseFormAsync(item.Id);
        };

        var delete = UiKit.TextButton("Remover", UiKit.Danger);
        delete.SetBinding(Button.CommandParameterProperty, new Binding("."));
        delete.Clicked += async (sender, _) =>
        {
            if (sender is Button button && button.CommandParameter is WorkoutExerciseItem item)
            {
                var confirm = await DisplayAlert("Remover exercício", $"Remover {item.ExerciseName} deste treino?", "Remover", "Cancelar");
                if (!confirm) return;
                await _database.DeleteWorkoutExerciseAsync(item.Id);
                await _viewModel.LoadAsync();
                await UiKit.ShowToastAsync("Exercício removido do treino.");
            }
        };

        var info = new VerticalStackLayout
        {
            Spacing = 3,
            Children =
            {
                exerciseName,
                meta,
                notes,
                new HorizontalStackLayout { Spacing = 12, Margin = new Thickness(-4, 2, 0, 0), Children = { edit, delete } }
            }
        };

        var row = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = 1 },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 14
        };
        row.Add(prescription, 0, 0);
        row.Add(new BoxView { Color = UiKit.Line }, 1, 0);
        row.Add(info, 2, 0);

        return UiKit.StripedCard(row, new Binding(nameof(WorkoutExerciseItem.MuscleGroup), converter: new MuscleColorConverter()));
    }

    private async Task OpenExerciseFormAsync(int linkId)
    {
        var page = new WorkoutExerciseFormPage(_database, _viewModel.WorkoutId, linkId);
        await Navigation.PushModalAsync(UiKit.ModalNavigation(page));
    }

    private async Task EditWorkoutAsync()
    {
        var workout = await _database.GetWorkoutAsync(_viewModel.WorkoutId);
        if (workout == null) return;
        await Navigation.PushModalAsync(UiKit.ModalNavigation(new WorkoutFormPage(_database, workout)));
    }

    private async Task DeleteWorkoutAsync()
    {
        var confirm = await DisplayAlert("Excluir treino", "Excluir este treino e todos os exercícios dele?", "Excluir", "Cancelar");
        if (!confirm) return;

        await _database.DeleteWorkoutAsync(_viewModel.WorkoutId);
        await UiKit.ShowToastAsync("Treino excluído.");
        await Navigation.PopAsync();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var workout = await _viewModel.LoadAsync();
        if (workout == null)
        {
            await DisplayAlert("Treino indisponível", "Este treino foi excluído.", "OK");
            await Navigation.PopAsync();
        }
    }
}
