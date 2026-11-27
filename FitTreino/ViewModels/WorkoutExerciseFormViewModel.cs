using System.Collections.ObjectModel;
using System.Windows.Input;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class WorkoutExerciseFormViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private readonly int _workoutId;
    private readonly int _linkId;
    private Exercise? _selectedExercise;
    private string _setsText = "3";
    private string _repsText = "12";
    private string _restText = "60";
    private string _notes = string.Empty;

    public WorkoutExerciseFormViewModel(GymDao database, int workoutId, int linkId = 0)
    {
        _database = database;
        _workoutId = workoutId;
        _linkId = linkId;
        Title = linkId == 0 ? "Adicionar exercício" : "Editar exercício do treino";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public event EventHandler? Saved;
    public event Action<string>? ValidationFailed;
    public ICommand SaveCommand { get; }
    public ObservableCollection<Exercise> Exercises { get; } = new();

    public Exercise? SelectedExercise
    {
        get => _selectedExercise;
        set => SetProperty(ref _selectedExercise, value);
    }

    public string SetsText
    {
        get => _setsText;
        set => SetProperty(ref _setsText, value);
    }

    public string RepsText
    {
        get => _repsText;
        set => SetProperty(ref _repsText, value);
    }

    public string RestText
    {
        get => _restText;
        set => SetProperty(ref _restText, value);
    }

    public string Notes
    {
        get => _notes;
        set => SetProperty(ref _notes, value);
    }

    public async Task LoadAsync()
    {
        var exercises = await _database.GetExercisesAsync();
        Exercises.Clear();
        foreach (var exercise in exercises)
            Exercises.Add(exercise);

        if (_linkId == 0)
            return;

        var link = await _database.GetWorkoutExerciseAsync(_linkId);
        if (link == null)
            return;

        SelectedExercise = Exercises.FirstOrDefault(x => x.Id == link.ExerciseId);
        SetsText = link.Sets.ToString();
        RepsText = link.Reps.ToString();
        RestText = link.RestSeconds.ToString();
        Notes = link.Notes;
    }

    private async Task SaveAsync()
    {
        if (SelectedExercise == null)
        {
            ValidationFailed?.Invoke("Selecione um exercício.");
            return;
        }

        if (!int.TryParse(SetsText, out var sets) || sets < 1 ||
            !int.TryParse(RepsText, out var reps) || reps < 1 ||
            !int.TryParse(RestText, out var rest) || rest < 0)
        {
            ValidationFailed?.Invoke("Informe séries e repetições maiores que zero e descanso igual ou maior que zero.");
            return;
        }

        if (IsBusy) return;
        try
        {
            IsBusy = true;
            await _database.SaveWorkoutExerciseAsync(new WorkoutExercise
            {
                Id = _linkId,
                WorkoutId = _workoutId,
                ExerciseId = SelectedExercise.Id,
                Sets = sets,
                Reps = reps,
                RestSeconds = rest,
                Notes = Notes.Trim()
            });
            Saved?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ValidationFailed?.Invoke($"Não foi possível salvar: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
