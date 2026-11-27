using System.Windows.Input;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class ExerciseFormViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private readonly int _id;
    private string _name = string.Empty;
    private string _muscleGroup = "Peito";
    private string _equipment = string.Empty;
    private bool _isFavorite;

    public ExerciseFormViewModel(GymDao database, Exercise? exercise = null)
    {
        _database = database;
        _id = exercise?.Id ?? 0;
        _name = exercise?.Name ?? string.Empty;
        _muscleGroup = exercise?.MuscleGroup ?? "Peito";
        _equipment = exercise?.Equipment ?? string.Empty;
        _isFavorite = exercise?.IsFavorite ?? false;
        Title = _id == 0 ? "Novo exercício" : "Editar exercício";
        SaveCommand = new Command(async () => await SaveAsync());
    }

    public event EventHandler? Saved;
    public event Action<string>? ValidationFailed;
    public ICommand SaveCommand { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string MuscleGroup
    {
        get => _muscleGroup;
        set => SetProperty(ref _muscleGroup, value);
    }

    public string Equipment
    {
        get => _equipment;
        set => SetProperty(ref _equipment, value);
    }

    public bool IsFavorite
    {
        get => _isFavorite;
        set => SetProperty(ref _isFavorite, value);
    }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ValidationFailed?.Invoke("Informe o nome do exercício.");
            return;
        }

        if (IsBusy) return;
        try
        {
            IsBusy = true;
            await _database.SaveExerciseAsync(new Exercise
            {
                Id = _id,
                Name = Name.Trim(),
                MuscleGroup = MuscleGroup,
                Equipment = Equipment.Trim(),
                IsFavorite = IsFavorite
            });
            Saved?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ValidationFailed?.Invoke($"Não foi possível salvar o exercício: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
