using System.Collections.ObjectModel;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class ExercisesViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private string _searchText = string.Empty;

    public ExercisesViewModel(GymDao database)
    {
        _database = database;
        Title = "Exercícios";
    }

    public ObservableCollection<Exercise> Exercises { get; } = new();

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
            var records = await _database.GetExercisesAsync(SearchText);
            Exercises.Clear();
            foreach (var exercise in records)
                Exercises.Add(exercise);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task DeleteAsync(Exercise exercise)
    {
        await _database.DeleteExerciseAsync(exercise.Id);
        await LoadAsync();
    }
}
