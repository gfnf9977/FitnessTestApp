namespace FitnessTestApp.Models;

public class WorkoutSet
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public double Weight { get; set; }
    public int Reps { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsWarmup { get; set; } = false;
}