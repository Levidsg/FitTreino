using FitTreino.Models;
using SQLite;

namespace FitTreino.Data;

/// <summary>
/// DAO responsável por centralizar a persistência local do aplicativo em SQLite.
/// </summary>
public sealed class GymDao
{
    private readonly SQLiteAsyncConnection _database;
    private readonly SemaphoreSlim _initializationLock = new(1, 1);
    private bool _initialized;

    public GymDao()
    {
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, "fittreino.db3");
        _database = new SQLiteAsyncConnection(databasePath);
    }

    public async Task InitializeAsync()
    {
        if (_initialized)
            return;

        await _initializationLock.WaitAsync();
        try
        {
            if (_initialized)
                return;

            await _database.CreateTableAsync<Workout>();
            await _database.CreateTableAsync<Exercise>();
            await _database.CreateTableAsync<WorkoutExercise>();
            await SeedAsync();
            _initialized = true;
        }
        finally
        {
            _initializationLock.Release();
        }
    }

    private async Task SeedAsync()
    {
        var exerciseCount = await _database.Table<Exercise>().CountAsync();
        if (exerciseCount == 0)
        {
            var initialExercises = new List<Exercise>
            {
                new() { Name = "Supino reto", MuscleGroup = "Peito", Equipment = "Barra", IsFavorite = true },
                new() { Name = "Crucifixo", MuscleGroup = "Peito", Equipment = "Halteres" },
                new() { Name = "Puxada frontal", MuscleGroup = "Costas", Equipment = "Máquina" },
                new() { Name = "Remada curvada", MuscleGroup = "Costas", Equipment = "Barra" },
                new() { Name = "Agachamento livre", MuscleGroup = "Pernas", Equipment = "Barra", IsFavorite = true },
                new() { Name = "Cadeira extensora", MuscleGroup = "Pernas", Equipment = "Máquina" },
                new() { Name = "Rosca direta", MuscleGroup = "Braços", Equipment = "Barra" },
                new() { Name = "Desenvolvimento", MuscleGroup = "Ombros", Equipment = "Halteres" }
            };

            await _database.InsertAllAsync(initialExercises);
        }

        var workoutCount = await _database.Table<Workout>().CountAsync();
        if (workoutCount == 0)
        {
            var workouts = new List<Workout>
            {
                new() { Name = "Treino A — Peito e Tríceps", Description = "Foco em movimentos de empurrar.", Level = "Intermediário", IsActive = true },
                new() { Name = "Treino B — Costas e Bíceps", Description = "Foco em puxadas e remadas.", Level = "Intermediário", IsActive = true },
                new() { Name = "Treino C — Pernas", Description = "Fortalecimento dos membros inferiores.", Level = "Iniciante", IsActive = true }
            };

            await _database.InsertAllAsync(workouts);
            var exercises = await _database.Table<Exercise>().ToListAsync();
            var links = new List<WorkoutExercise>();

            void AddLink(int workoutId, string exerciseName, int sets, int reps, int rest, int position)
            {
                var exercise = exercises.FirstOrDefault(x => x.Name == exerciseName);
                if (exercise != null)
                {
                    links.Add(new WorkoutExercise
                    {
                        WorkoutId = workoutId,
                        ExerciseId = exercise.Id,
                        Sets = sets,
                        Reps = reps,
                        RestSeconds = rest,
                        Position = position
                    });
                }
            }

            AddLink(workouts[0].Id, "Supino reto", 4, 10, 90, 1);
            AddLink(workouts[0].Id, "Crucifixo", 3, 12, 60, 2);
            AddLink(workouts[1].Id, "Puxada frontal", 4, 10, 90, 1);
            AddLink(workouts[1].Id, "Remada curvada", 3, 12, 75, 2);
            AddLink(workouts[1].Id, "Rosca direta", 3, 12, 60, 3);
            AddLink(workouts[2].Id, "Agachamento livre", 4, 10, 90, 1);
            AddLink(workouts[2].Id, "Cadeira extensora", 3, 12, 60, 2);

            if (links.Count > 0)
                await _database.InsertAllAsync(links);
        }
    }

    public async Task<List<Workout>> GetWorkoutsAsync(string search = "")
    {
        await InitializeAsync();
        var workouts = await _database.Table<Workout>().OrderBy(x => x.Name).ToListAsync();
        if (string.IsNullOrWhiteSpace(search))
            return workouts;

        return workouts
            .Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || x.Description.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || x.Level.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<Workout?> GetWorkoutAsync(int id)
    {
        await InitializeAsync();
        return await _database.FindAsync<Workout>(id);
    }

    public async Task<int> SaveWorkoutAsync(Workout workout)
    {
        await InitializeAsync();
        if (workout.Id == 0)
            return await _database.InsertAsync(workout);

        return await _database.UpdateAsync(workout);
    }

    public async Task DeleteWorkoutAsync(int id)
    {
        await InitializeAsync();
        var links = await _database.Table<WorkoutExercise>().Where(x => x.WorkoutId == id).ToListAsync();
        foreach (var link in links)
            await _database.DeleteAsync(link);
        await _database.DeleteAsync<Workout>(id);
    }

    public async Task<List<Exercise>> GetExercisesAsync(string search = "")
    {
        await InitializeAsync();
        var exercises = await _database.Table<Exercise>().OrderBy(x => x.Name).ToListAsync();
        if (string.IsNullOrWhiteSpace(search))
            return exercises;

        return exercises
            .Where(x => x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || x.MuscleGroup.Contains(search, StringComparison.OrdinalIgnoreCase)
                     || x.Equipment.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public async Task<Exercise?> GetExerciseAsync(int id)
    {
        await InitializeAsync();
        return await _database.FindAsync<Exercise>(id);
    }

    public async Task<int> SaveExerciseAsync(Exercise exercise)
    {
        await InitializeAsync();
        if (exercise.Id == 0)
            return await _database.InsertAsync(exercise);

        return await _database.UpdateAsync(exercise);
    }

    public async Task DeleteExerciseAsync(int id)
    {
        await InitializeAsync();
        var links = await _database.Table<WorkoutExercise>().Where(x => x.ExerciseId == id).ToListAsync();
        foreach (var link in links)
            await _database.DeleteAsync(link);
        await _database.DeleteAsync<Exercise>(id);
    }

    public async Task<List<WorkoutExerciseItem>> GetWorkoutExerciseItemsAsync(int workoutId)
    {
        await InitializeAsync();
        var links = await _database.Table<WorkoutExercise>()
            .Where(x => x.WorkoutId == workoutId)
            .OrderBy(x => x.Position)
            .ToListAsync();

        var result = new List<WorkoutExerciseItem>();
        foreach (var link in links)
        {
            var exercise = await _database.FindAsync<Exercise>(link.ExerciseId);
            if (exercise == null)
                continue;

            result.Add(new WorkoutExerciseItem
            {
                Id = link.Id,
                WorkoutId = link.WorkoutId,
                ExerciseId = link.ExerciseId,
                ExerciseName = exercise.Name,
                MuscleGroup = exercise.MuscleGroup,
                Sets = link.Sets,
                Reps = link.Reps,
                RestSeconds = link.RestSeconds,
                Notes = link.Notes
            });
        }

        return result;
    }

    public async Task<WorkoutExercise?> GetWorkoutExerciseAsync(int id)
    {
        await InitializeAsync();
        return await _database.FindAsync<WorkoutExercise>(id);
    }

    public async Task<int> SaveWorkoutExerciseAsync(WorkoutExercise item)
    {
        await InitializeAsync();
        if (item.Id == 0)
            return await _database.InsertAsync(item);

        return await _database.UpdateAsync(item);
    }

    public async Task DeleteWorkoutExerciseAsync(int id)
    {
        await InitializeAsync();
        await _database.DeleteAsync<WorkoutExercise>(id);
    }

    public async Task<(int Workouts, int Exercises, int ActiveWorkouts)> GetDashboardCountsAsync()
    {
        await InitializeAsync();
        var workouts = await _database.Table<Workout>().CountAsync();
        var exercises = await _database.Table<Exercise>().CountAsync();
        var active = await _database.Table<Workout>().Where(x => x.IsActive).CountAsync();
        return (workouts, exercises, active);
    }
}
