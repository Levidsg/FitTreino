using FitTreino.Data;
using FitTreino.Views;

namespace FitTreino;

public partial class AppShell : Shell
{
    public AppShell(GymDao database)
    {
        InitializeComponent();

        Title = "FitTreino";
        FlyoutBehavior = FlyoutBehavior.Flyout;
        FlyoutBackgroundColor = UiKit.Card;

        // Barra de navegação e abas em branco, com a cor de ação nos itens selecionados.
        SetBackgroundColor(this, UiKit.Card);
        SetForegroundColor(this, UiKit.MainText);
        SetTitleColor(this, UiKit.MainText);
        SetTabBarBackgroundColor(this, UiKit.Card);
        SetTabBarForegroundColor(this, UiKit.Primary);
        SetTabBarTitleColor(this, UiKit.Primary);
        SetTabBarUnselectedColor(this, UiKit.MutedText);
        SetUnselectedColor(this, UiKit.MutedText);

        var home = new FlyoutItem
        {
            Title = "Início",
            Route = "inicio"
        };

        home.Items.Add(new ShellContent
        {
            Title = "Visão geral",
            Route = "painel",
            ContentTemplate = new DataTemplate(() => new DashboardPage(database))
        });

        Items.Add(home);

        var tabs = new TabBar { Route = "principal" };
        tabs.Items.Add(new ShellContent
        {
            Title = "Treinos",
            Route = "treinos",
            ContentTemplate = new DataTemplate(() => new WorkoutsPage(database))
        });
        tabs.Items.Add(new ShellContent
        {
            Title = "Exercícios",
            Route = "exercicios",
            ContentTemplate = new DataTemplate(() => new ExercisesPage(database))
        });

        Items.Add(tabs);
    }
}
