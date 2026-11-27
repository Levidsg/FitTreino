using SQLite;

namespace FitTreino.Models;

[Table("WorkoutExercises")]
public class WorkoutExercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Indexed]
    public int WorkoutId { get; set; }

    [Indexed]
    public int ExerciseId { get; set; }

    public int Sets { get; set; } = 3;
    public int Reps { get; set; } = 12;
    public int RestSeconds { get; set; } = 60;
    public int Position { get; set; }

    [MaxLength(200)]
    public string Notes { get; set; } = string.Empty;
}
