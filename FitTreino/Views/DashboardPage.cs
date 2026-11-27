using FitTreino.Data;
using FitTreino.ViewModels;

namespace FitTreino.Views;

public sealed class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(GymDao database)
    {
        _viewModel = new DashboardViewModel(database);
        BindingContext = _viewModel;
        Title = "Início";
        BackgroundColor = UiKit.Background;
        Padding = new Thickness(20, 24);

        var header = new VerticalStackLayout
        {
            Spacing = 4,
            Children =
            {
                UiKit.Heading("FitTreino", 26),
                UiKit.Subheading("Suas fichas de treino e exercícios.")
            }
        };

        // Um único painel com três colunas, como o cabeçalho de uma ficha.
        var stats = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = 1 },
                new ColumnDefinition { Width = GridLength.Star },
                new ColumnDefinition { Width = 1 },
                new ColumnDefinition { Width = GridLength.Star }
            }
        };
        stats.Add(CreateStat("treinos", nameof(DashboardViewModel.WorkoutCount)), 0, 0);
        stats.Add(new BoxView { Color = UiKit.Line, Margin = new Thickness(0, 4) }, 1, 0);
        stats.Add(CreateStat("ativos", nameof(DashboardViewModel.ActiveWorkoutCount)), 2, 0);
        stats.Add(new BoxView { Color = UiKit.Line, Margin = new Thickness(0, 4) }, 3, 0);
        stats.Add(CreateStat("exercícios", nameof(DashboardViewModel.ExerciseCount)), 4, 0);

        var statsPanel = UiKit.CardFrame(stats);
        statsPanel.Padding = new Thickness(0, 18);

        var workoutsButton = UiKit.PrimaryButton("Abrir meus treinos");
        workoutsButton.Clicked += async (_, _) => await Shell.Current.GoToAsync("//principal/treinos");
        var exercisesButton = UiKit.SecondaryButton("Ver exercícios");
        exercisesButton.Clicked += async (_, _) => await Shell.Current.GoToAsync("//principal/exercicios");

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 20,
                Children =
                {
                    header,
                    statsPanel,
                    new VerticalStackLayout
                    {
                        Spacing = 10,
                        Children = { workoutsButton, exercisesButton }
                    }
                }
            }
        };
    }

    private static View CreateStat(string caption, string bindingPath)
    {
        var value = new Label
        {
            FontSize = 30,
            FontFamily = UiKit.Semibold,
            TextColor = UiKit.MainText,
            HorizontalTextAlignment = TextAlignment.Center
        };
        value.SetBinding(Label.TextProperty, bindingPath);

        var label = UiKit.Body(caption, 13, UiKit.MutedText);
        label.HorizontalTextAlignment = TextAlignment.Center;

        return new VerticalStackLayout { Spacing = 0, Children = { value, label } };
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadAsync();
    }
}
