using System.Collections.ObjectModel;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class WorkoutsViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private string _searchText = string.Empty;

    public WorkoutsViewModel(GymDao database)
    {
        _database = database;
        Title = "Treinos";
    }

    public ObservableCollection<Workout> Workouts { get; } = new();

    public string SearchText
    {
        get => _searchText;
        set => SetProperty(ref _searchText, value);
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var records = await _database.GetWorkoutsAsync(SearchText);
            Workouts.Clear();
            foreach (var workout in records)
                Workouts.Add(workout);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
