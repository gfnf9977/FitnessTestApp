using System.Text.Json.Serialization;

namespace FitnessTestApp.Models;

public class Exercise
{
    // Кажемо базі даних IndexedDB бачити це поле саме як "id" з маленької літери
    [JsonPropertyName("id")]
    public string Id { get; set; } = Guid.NewGuid().ToString();
    
    public string Name { get; set; } = string.Empty;
    public string MuscleGroup { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty; 
    public bool IsCustom { get; set; } = false; 
}