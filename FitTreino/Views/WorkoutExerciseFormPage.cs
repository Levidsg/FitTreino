using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class WorkoutExerciseFormPage : ContentPage
{
    private readonly WorkoutExerciseFormViewModel _viewModel;

    public WorkoutExerciseFormPage(GymDao database, int workoutId, int linkId = 0)
    {
        _viewModel = new WorkoutExerciseFormViewModel(database, workoutId, linkId);
        BindingContext = _viewModel;
        Title = _viewModel.Title;
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20);

        var exercisePicker = new Picker
        {
            Title = "Selecione um exercício",
            TitleColor = UiKit.MutedText,
            TextColor = UiKit.MainText,
            BackgroundColor = Colors.Transparent,
            FontFamily = UiKit.Regular,
            HeightRequest = 48,
            ItemDisplayBinding = new Binding(nameof(Exercise.Name))
        };
        exercisePicker.SetBinding(Picker.ItemsSourceProperty, nameof(WorkoutExerciseFormViewModel.Exercises));
        exercisePicker.SetBinding(Picker.SelectedItemProperty, nameof(WorkoutExerciseFormViewModel.SelectedExercise));

        var sets = UiKit.Entry("Ex.: 3", Keyboard.Numeric);
        sets.SetBinding(Entry.TextProperty, nameof(WorkoutExerciseFormViewModel.SetsText));
        var reps = UiKit.Entry("Ex.: 12", Keyboard.Numeric);
        reps.SetBinding(Entry.TextProperty, nameof(WorkoutExerciseFormViewModel.RepsText));
        var rest = UiKit.Entry("Ex.: 60", Keyboard.Numeric);
        rest.SetBinding(Entry.TextProperty, nameof(WorkoutExerciseFormViewModel.RestText));
        var notes = new Editor
        {
            Placeholder = "Observações opcionais...",
            PlaceholderColor = UiKit.MutedText,
            TextColor = UiKit.MainText,
            BackgroundColor = Colors.Transparent,
            FontFamily = UiKit.Regular,
            AutoSize = EditorAutoSizeOption.TextChanges,
            MinimumHeightRequest = 75
        };
        notes.SetBinding(Editor.TextProperty, nameof(WorkoutExerciseFormViewModel.Notes));

        // Séries, repetições e descanso lado a lado, como as colunas de uma ficha.
        var numbers = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = GridLength.Star }
            },
            ColumnSpacing = 10
        };
        numbers.Add(new VerticalStackLayout { Children = { UiKit.FieldLabel("Séries"), UiKit.Field(sets) } }, 0, 0);
        numbers.Add(new VerticalStackLayout { Children = { UiKit.FieldLabel("Repetições"), UiKit.Field(reps) } }, 1, 0);
        numbers.Add(new VerticalStackLayout { Children = { UiKit.FieldLabel("Descanso (s)"), UiKit.Field(rest) } }, 2, 0);

        var save = UiKit.PrimaryButton("Salvar exercício");
        save.Command = _viewModel.SaveCommand;
        var cancel = UiKit.SecondaryButton("Cancelar");
        cancel.Clicked += async (_, _) => await Navigation.PopModalAsync();

        _viewModel.Saved += async (_, _) =>
        {
            await UiKit.ShowToastAsync("Exercício do treino salvo.");
            await Navigation.PopModalAsync();
        };
        _viewModel.ValidationFailed += async message => await DisplayAlert("Atenção", message, "OK");

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 8,
                Children =
                {
                    UiKit.Heading(_viewModel.Title),
                    UiKit.Subheading("Escolha o exercício e defina séries, repetições e descanso."),
                    UiKit.FieldLabel("Exercício"), UiKit.Field(exercisePicker),
                    numbers,
                    UiKit.FieldLabel("Observações"), UiKit.Field(notes),
                    new BoxView { HeightRequest = 8, Color = Colors.Transparent },
                    save,
                    cancel
                }
            }
        };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
        if (_viewModel.Exercises.Count == 0)
            await DisplayAlert("Sem exercícios", "Cadastre pelo menos um exercício antes de montar seu treino.", "OK");
    }
}
