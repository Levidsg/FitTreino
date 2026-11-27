using FitTreino.Data;

namespace FitTreino.ViewModels;

public sealed class DashboardViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private int _workoutCount;
    private int _exerciseCount;
    private int _activeWorkoutCount;

    public DashboardViewModel(GymDao database)
    {
        _database = database;
        Title = "Visão geral";
    }

    public int WorkoutCount
    {
        get => _workoutCount;
        set => SetProperty(ref _workoutCount, value);
    }

    public int ExerciseCount
    {
        get => _exerciseCount;
        set => SetProperty(ref _exerciseCount, value);
    }

    public int ActiveWorkoutCount
    {
        get => _activeWorkoutCount;
        set => SetProperty(ref _activeWorkoutCount, value);
    }

    public async Task LoadAsync()
    {
        if (IsBusy) return;
        try
        {
            IsBusy = true;
            var counts = await _database.GetDashboardCountsAsync();
            WorkoutCount = counts.Workouts;
            ExerciseCount = counts.Exercises;
            ActiveWorkoutCount = counts.ActiveWorkouts;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
