namespace FitnessTestApp.Models;

public class WorkoutSession
{
    public string id { get; set; } = Guid.NewGuid().ToString(); // id з маленької літери для БД!
    public DateTime Date { get; set; } = DateTime.Now;
    public string Title { get; set; } = "Нове тренування";
    
    public List<WorkoutExercise> Exercises { get; set; } = new();
}