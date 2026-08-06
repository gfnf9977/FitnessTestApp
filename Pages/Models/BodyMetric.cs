namespace FitnessTestApp.Models;

public class BodyMetric
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime Date { get; set; } = DateTime.Now;
    public double Weight { get; set; }
    public double Height { get; set; }

    // Автоматичний розрахунок ІМТ: Вага (кг) / (Ріст (м) * Ріст (м))
    public double BMI => Height > 0 
        ? Math.Round(Weight / Math.Pow(Height / 100.0, 2), 1) 
        : 0;
}