namespace FitTreino.Models;

public class WorkoutExerciseItem
{
    public int Id { get; set; }
    public int WorkoutId { get; set; }
    public int ExerciseId { get; set; }
    public string ExerciseName { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = string.Empty;
    public int Sets { get; set; }
    public int Reps { get; set; }
    public int RestSeconds { get; set; }
    public string Notes { get; set; } = string.Empty;

    public string Prescription => $"{Sets} séries  ×  {Reps} repetições";
    public string RestLabel => $"Descanso: {RestSeconds}s";
}
