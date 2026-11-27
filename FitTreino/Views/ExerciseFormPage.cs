using FitTreino.Data;
using FitTreino.Models;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class ExerciseFormPage : ContentPage
{
    private readonly ExerciseFormViewModel _viewModel;

    public ExerciseFormPage(GymDao database, Exercise? exercise = null)
    {
        _viewModel = new ExerciseFormViewModel(database, exercise);
        BindingContext = _viewModel;
        Title = _viewModel.Title;
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20);

        var name = UiKit.Entry("Ex.: Supino inclinado");
        name.SetBinding(Entry.TextProperty, nameof(ExerciseFormViewModel.Name));

        var equipment = UiKit.Entry("Ex.: Barra, halteres ou máquina");
        equipment.SetBinding(Entry.TextProperty, nameof(ExerciseFormViewModel.Equipment));

        var groups = new VerticalStackLayout { Spacing = 4 };
        var groupRows = new[] { "Peito", "Costas", "Pernas", "Ombros", "Braços", "Abdômen" };
        foreach (var group in groupRows)
        {
            var radio = new RadioButton
            {
                Content = group,
                GroupName = "muscleGroup",
                IsChecked = _viewModel.MuscleGroup == group,
                TextColor = UiKit.MainText,
                FontFamily = UiKit.Regular,
                BackgroundColor = Colors.Transparent
            };
            radio.CheckedChanged += (_, e) =>
            {
                if (e.Value)
                    _viewModel.MuscleGroup = group;
            };
            groups.Children.Add(radio);
        }

        var favorite = new CheckBox { Color = UiKit.Primary };
        favorite.SetBinding(CheckBox.IsCheckedProperty, nameof(ExerciseFormViewModel.IsFavorite));
        var favoriteRow = new HorizontalStackLayout
        {
            Spacing = 8,
            VerticalOptions = LayoutOptions.Center,
            Children = { favorite, new Label { Text = "Marcar como favorito", FontFamily = UiKit.Regular, TextColor = UiKit.MainText, VerticalTextAlignment = TextAlignment.Center } }
        };

        var save = UiKit.PrimaryButton("Salvar exercício");
        save.Command = _viewModel.SaveCommand;
        var cancel = UiKit.SecondaryButton("Cancelar");
        cancel.Clicked += async (_, _) => await Navigation.PopModalAsync();

        _viewModel.Saved += async (_, _) =>
        {
            await UiKit.ShowToastAsync("Exercício salvo com sucesso.");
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
                    UiKit.Subheading("Nome, grupo muscular e equipamento."),
                    UiKit.FieldLabel("Nome do exercício"), UiKit.Field(name),
                    UiKit.FieldLabel("Grupo muscular"), groups,
                    UiKit.FieldLabel("Equipamento"), UiKit.Field(equipment),
                    favoriteRow,
                    new BoxView { HeightRequest = 8, Color = Colors.Transparent },
                    save,
                    cancel
                }
            }
        };
    }
}
