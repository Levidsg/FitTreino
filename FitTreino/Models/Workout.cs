using SQLite;

namespace FitTreino.Models;

[Table("Workouts")]
public class Workout
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Description { get; set; } = string.Empty;

    [NotNull, MaxLength(30)]
    public string Level { get; set; } = "Iniciante";

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
}
