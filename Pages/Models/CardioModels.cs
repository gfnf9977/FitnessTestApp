namespace FitnessTestApp.Models;

public class CardioSession
{
    public string id { get; set; } = Guid.NewGuid().ToString();
    public DateTime Date { get; set; } = DateTime.Now;
    public string Type { get; set; } = "Біг";
    public double DistanceKm { get; set; }
    public int DurationMinutes { get; set; }
    public int CaloriesBurned { get; set; }
    public string KomootLink { get; set; } = string.Empty;
}