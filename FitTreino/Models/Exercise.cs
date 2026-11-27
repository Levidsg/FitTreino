using SQLite;

namespace FitTreino.Models;

[Table("Exercises")]
public class Exercise
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull, MaxLength(80)]
    public string Name { get; set; } = string.Empty;

    [NotNull, MaxLength(40)]
    public string MuscleGroup { get; set; } = "Peito";

    [MaxLength(60)]
    public string Equipment { get; set; } = string.Empty;

    public bool IsFavorite { get; set; }
}
