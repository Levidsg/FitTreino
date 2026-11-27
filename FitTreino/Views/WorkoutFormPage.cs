using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class WorkoutFormPage : ContentPage
{
    private readonly WorkoutFormViewModel _viewModel;

    public WorkoutFormPage(GymDao database, Workout? workout = null)
    {
        _viewModel = new WorkoutFormViewModel(database, workout);
        BindingContext = _viewModel;
        Title = _viewModel.Title;
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20);

        var name = UiKit.Entry("Ex.: Treino A — Peito e tríceps");
        name.SetBinding(Entry.TextProperty, nameof(WorkoutFormViewModel.Name));

        var description = new Editor
        {
            Placeholder = "Descreva o objetivo deste treino...",
            PlaceholderColor = UiKit.MutedText,
            TextColor = UiKit.MainText,
            BackgroundColor = Colors.Transparent,
            FontFamily = UiKit.Regular,
            AutoSize = EditorAutoSizeOption.TextChanges,
            MinimumHeightRequest = 95
        };
        description.SetBinding(Editor.TextProperty, nameof(WorkoutFormViewModel.Description));

        var levels = new VerticalStackLayout { Spacing = 0 };
        foreach (var level in new[] { "Iniciante", "Intermediário", "Avançado" })
        {
            var radio = new RadioButton
            {
                Content = level,
                GroupName = "workoutLevel",
                IsChecked = _viewModel.Level == level,
                TextColor = UiKit.MainText,
                FontFamily = UiKit.Regular,
                BackgroundColor = Colors.Transparent
            };
            radio.CheckedChanged += (_, e) =>
            {
                if (e.Value)
                    _viewModel.Level = level;
            };
            levels.Children.Add(radio);
        }

        var active = new CheckBox { Color = UiKit.Primary };
        active.SetBinding(CheckBox.IsCheckedProperty, nameof(WorkoutFormViewModel.IsActive));
        var activeRow = new HorizontalStackLayout
        {
            Spacing = 8,
            VerticalOptions = LayoutOptions.Center,
            Children = { active, new Label { Text = "Treino ativo", FontFamily = UiKit.Regular, TextColor = UiKit.MainText, VerticalTextAlignment = TextAlignment.Center } }
        };

        var save = UiKit.PrimaryButton("Salvar treino");
        save.Command = _viewModel.SaveCommand;
        var cancel = UiKit.SecondaryButton("Cancelar");
        cancel.Clicked += async (_, _) => await Navigation.PopModalAsync();

        _viewModel.Saved += async (_, _) =>
        {
            await UiKit.ShowToastAsync("Treino salvo com sucesso.");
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
                    UiKit.Subheading("Dê um nome à ficha e escolha o nível."),
                    UiKit.FieldLabel("Nome do treino"), UiKit.Field(name),
                    UiKit.FieldLabel("Descrição"), UiKit.Field(description),
                    UiKit.FieldLabel("Nível"), levels,
                    activeRow,
                    new BoxView { HeightRequest = 8, Color = Colors.Transparent },
                    save,
                    cancel
                }
            }
        };
    }
}
