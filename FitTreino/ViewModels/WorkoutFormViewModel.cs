using System.Windows.Input;
using FitTreino.Data;
using FitTreino.Models;

namespace FitTreino.ViewModels;

public sealed class WorkoutFormViewModel : BaseViewModel
{
    private readonly GymDao _database;
    private readonly int _id;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private string _level = "Iniciante";
    private bool _isActive = true;
    private readonly DateTime _createdAt;

    public WorkoutFormViewModel(GymDao database, Workout? workout = null)
    {
        _database = database;
        _id = workout?.Id ?? 0;
        _name = workout?.Name ?? string.Empty;
        _description = workout?.Description ?? string.Empty;
        _level = workout?.Level ?? "Iniciante";
        _isActive = workout?.IsActive ?? true;
        _createdAt = workout?.CreatedAt ?? DateTime.Now;
        Title = _id == 0 ? "Novo treino" : "Editar treino";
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

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ValidationFailed?.Invoke("Informe o nome do treino.");
            return;
        }

        if (IsBusy) return;
        try
        {
            IsBusy = true;
            await _database.SaveWorkoutAsync(new Workout
            {
                Id = _id,
                Name = Name.Trim(),
                Description = Description.Trim(),
                Level = Level,
                IsActive = IsActive,
                CreatedAt = _createdAt
            });
            Saved?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            ValidationFailed?.Invoke($"Não foi possível salvar o treino: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}
