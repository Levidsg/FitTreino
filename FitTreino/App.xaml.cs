namespace FitTreino;

public partial class App : Application
{
    public App(Data.GymDao database)
    {
        InitializeComponent();
        MainPage = new AppShell(database);
    }
}
