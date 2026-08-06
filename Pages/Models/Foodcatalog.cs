namespace FitnessTestApp.Models;

public static class FoodCatalog
{
    public static List<FoodItem> GetAll()
    {
        return new List<FoodItem>
        {
            // Крупи та гарніри (суха вага)
            new FoodItem { Name = "Вівсянка", Calories = 389, Protein = 16.9, Fats = 6.9, Carbs = 66.3 },
            new FoodItem { Name = "Гречка", Calories = 343, Protein = 13.2, Fats = 3.4, Carbs = 71.5 },
            new FoodItem { Name = "Рис білий", Calories = 360, Protein = 7.0, Fats = 0.6, Carbs = 79.0 },
            new FoodItem { Name = "Макарони з тв. сортів", Calories = 350, Protein = 12.0, Fats = 1.5, Carbs = 71.0 },
            new FoodItem { Name = "Картопля варена", Calories = 82, Protein = 2.0, Fats = 0.4, Carbs = 16.7 },
            
            // М'ясо та риба (сира вага)
            new FoodItem { Name = "Куряче філе", Calories = 113, Protein = 23.6, Fats = 1.9, Carbs = 0.4 },
            new FoodItem { Name = "Яловичина (пісна)", Calories = 187, Protein = 28.0, Fats = 8.0, Carbs = 0 },
            new FoodItem { Name = "Свинина (вирізка)", Calories = 143, Protein = 22.0, Fats = 7.0, Carbs = 0 },
            new FoodItem { Name = "Лосось", Calories = 208, Protein = 20.0, Fats = 13.0, Carbs = 0 },
            new FoodItem { Name = "Тунець (у власному соку)", Calories = 96, Protein = 21.0, Fats = 1.0, Carbs = 0 },
            
            // Яйця та молочка
            new FoodItem { Name = "Яйце куряче (1 шт ~50г)", Calories = 155, Protein = 13.0, Fats = 11.0, Carbs = 1.1 },
            new FoodItem { Name = "Сир кисломолочний 5%", Calories = 121, Protein = 21.0, Fats = 5.0, Carbs = 3.0 },
            new FoodItem { Name = "Молоко 2.5%", Calories = 52, Protein = 2.8, Fats = 2.5, Carbs = 4.7 },
            new FoodItem { Name = "Сметана 15%", Calories = 158, Protein = 2.6, Fats = 15.0, Carbs = 3.0 },
            new FoodItem { Name = "Сир твердий (Голландський)", Calories = 352, Protein = 26.0, Fats = 26.0, Carbs = 0 },
            
            // Овочі, фрукти, горіхи
            new FoodItem { Name = "Банан", Calories = 89, Protein = 1.1, Fats = 0.3, Carbs = 22.8 },
            new FoodItem { Name = "Яблуко", Calories = 52, Protein = 0.3, Fats = 0.2, Carbs = 13.8 },
            new FoodItem { Name = "Огірок", Calories = 15, Protein = 0.8, Fats = 0.1, Carbs = 2.8 },
            new FoodItem { Name = "Помідор", Calories = 18, Protein = 0.9, Fats = 0.2, Carbs = 3.9 },
            new FoodItem { Name = "Горіх волоський", Calories = 654, Protein = 15.2, Fats = 65.2, Carbs = 13.7 },
            new FoodItem { Name = "Арахісова паста", Calories = 588, Protein = 25.0, Fats = 50.0, Carbs = 20.0 },
            
            // Смаколики
            new FoodItem { Name = "Шоколад чорний 70%", Calories = 598, Protein = 10.9, Fats = 42.6, Carbs = 36.1 },
            new FoodItem { Name = "Протеїновий батончик", Calories = 360, Protein = 35.0, Fats = 12.0, Carbs = 30.0 }
        };
    }
}