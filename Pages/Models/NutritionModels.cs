namespace FitnessTestApp.Models;

// Модель для налаштування твоїх цілей
public class NutritionTarget
{
    public string id { get; set; } = "my_target"; // Єдиний запис у базі
    public int Calories { get; set; } = 2500;
    public double Protein { get; set; } = 150;
    public double Fats { get; set; } = 80;
    public double Carbs { get; set; } = 300;
    public int WaterMl { get; set; } = 2500; // Стандартна потреба води
}

// Продукт у каталозі (на 100 грамів)
public class FoodItem
{
    public string Name { get; set; } = string.Empty;
    public double Calories { get; set; }
    public double Protein { get; set; }
    public double Fats { get; set; }
    public double Carbs { get; set; }
}

// Запис у щоденнику (те, що ти з'їв)
public class FoodEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string MealTime { get; set; } = "Прийом їжі №1"; 
    public string Name { get; set; } = string.Empty;
    public int Grams { get; set; } = 100; // Скільки грамів з'їв
    // Розраховані значення для конкретної ваги:
    public double Calories { get; set; }
    public double Protein { get; set; }
    public double Fats { get; set; }
    public double Carbs { get; set; }
}

// Щоденник за один день
public class DailyNutritionLog
{
    public string id { get; set; } = DateTime.Now.ToString("yyyy-MM-dd"); 
    public DateTime Date { get; set; } = DateTime.Now.Date;
    public int WaterMl { get; set; } = 0;
    public List<FoodEntry> Foods { get; set; } = new();

    public int TotalCalories => (int)Math.Round(Foods.Sum(f => f.Calories));
    public double TotalProtein => Math.Round(Foods.Sum(f => f.Protein), 1);
    public double TotalFats => Math.Round(Foods.Sum(f => f.Fats), 1);
    public double TotalCarbs => Math.Round(Foods.Sum(f => f.Carbs), 1);
}