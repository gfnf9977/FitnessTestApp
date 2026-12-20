using System.Text.Json.Serialization;

namespace FitnessTestApp.Models;

public class BodyMetric
{
    [JsonPropertyName("id")]
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Date { get; set; } = DateTime.Now;
    public double Weight { get; set; }
    public double Height { get; set; }

    public double BMI => Height > 0 
        ? Math.Round(Weight / Math.Pow(Height / 100.0, 2), 1) 
        : 0;
}