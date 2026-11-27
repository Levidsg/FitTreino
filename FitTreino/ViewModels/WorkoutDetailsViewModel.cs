using System.Collections.ObjectModel;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class WorkoutDetailsViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private string _workoutName = string.Empty;
    private string _description = string.Empty;
    private string _level = string.Empty;
    private bool _isActive;

    public WorkoutDetailsViewModel(GymDao database, int workoutId)
    {
        _database = database;
        WorkoutId = workoutId;
        Title = "Detalhes do treino";
    }

    public int WorkoutId { get; }
    public ObservableCollection<WorkoutExerciseItem> Items { get; } = new();

    public string WorkoutName
    {
        get => _workoutName;
        set => SetProperty(ref _workoutName, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string Level
    {
        get => _level;
        set => SetProperty(ref _level, value);
    }

    public bool IsActive
    {
        get => _isActive;
        set => SetProperty(ref _isActive, value);
    }

    public async Task<Workout?> LoadAsync()
    {
        if (IsBusy) return null;
        try
        {
            IsBusy = true;
            var workout = await _database.GetWorkoutAsync(WorkoutId);
            if (workout == null) return null;

            WorkoutName = workout.Name;
            Description = workout.Description;
            Level = workout.Level;
            IsActive = workout.IsActive;

            var items = await _database.GetWorkoutExerciseItemsAsync(WorkoutId);
            Items.Clear();
            foreach (var item in items)
                Items.Add(item);
            return workout;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
