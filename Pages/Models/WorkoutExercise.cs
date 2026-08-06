namespace FitnessTestApp.Models;

public class WorkoutExercise
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string ExerciseId { get; set; } = string.Empty; // ID з нашого каталогу
    public string ExerciseName { get; set; } = string.Empty; // Назва для зручності
    public List<WorkoutSet> Sets { get; set; } = new();
}