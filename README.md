# 🏋️‍♂️ Fitness PWA (Blazor WebAssembly)

🌍 **Live Demo:** [admirable-tanuki-41fbc2.netlify.app](https://admirable-tanuki-41fbc2.netlify.app/)

A personal web application for comprehensive tracking of **strength training, cardio, nutrition, and body metrics**. Built with a focus on **Mobile-First UX** and **full offline functionality** (PWA).

The project is fully **"serverless"** and deployed on **Netlify**. All user data is stored **exclusively locally** in the device's browser:
- **IndexedDB** — for reliable storage of core databases (workout history, exercise catalog, body metrics, diet).
- **localStorage** — for instant auto-saving of drafts (e.g., active workouts) to prevent data loss if a tab is accidentally closed.

---

## ✨ Core Features

### 🏋️ Strength Training
- **Smart Recording:** Auto-saves current workout progress in `localStorage`.
- **Adaptive Keyboard:** Optimized input fields for iOS/Android Safari (`inputmode="decimal"` for weight, `numeric` for reps).
- **Set Tracking:** Mark completed sets. Smart history display during workouts: shows best results from the last 3 sessions for each exercise.
- **Volume Control:** Track target number of sets for full-body workouts across different muscle groups.

### 📚 Exercise Catalog & History
- **Exercise Database:** System exercises categorized by muscle groups + ability to create custom exercises (with custom photos).
- **Flexible Configuration:** Hide unnecessary system exercises and delete custom ones.
- **Progress Analytics:** Dynamic charts for each exercise.
  - For weightlifting: displays *maximum working weight*.
  - For bodyweight exercises: automatically shows *maximum repetitions*.

### 🏃 Cardio & Routes
- Track running, walking, and cycling.
- **Auto-Calorie Calculation:** Uses MET coefficients based on activity type, speed, and user's current weight.
- **Komoot Integration:** Supports embedding routes and maps.

### 🍽 Nutrition & Water
- **Daily Diet:** Track calories, proteins, fats, carbohydrates, and water using visual progress bars.
- **Built-in Directory:** Product database with automatic macronutrient calculation based on entered grams.
- Meal breakdown (Meal #1, Snack, etc.).

### 📈 My Body & Standards
- **Body Metrics:** Track weight, height, and BMI calculation.
- **Smart Weight Analytics:** Displays average weight (∅) and fluctuation range (min/max) over the last 30 days to eliminate weighing errors.
- **Strength Standards:** Classification tables (from III to CMS) for men in RAW division. User's current weight category is highlighted automatically.
- **1RM Calculator:** Accurate one-rep max prediction based on biomechanics:
  - *Epley formula* for upper body (bench press, biceps).
  - *Brzycki formula* for heavy compound lower body movements (squat, deadlift).

### ⚙️ Backup & Security
- Since the app works without a cloud backend, a **full data export/import system** in `.json` format is implemented. The archive contains both `IndexedDB` data and settings.
- Ability to completely clear local storage directly from the interface.

---
---
## 🛠 Tech Stack

- **Framework:** .NET 9.0 (Blazor WebAssembly)
- **Hosting:** Netlify
- **Styling:** Bootstrap 5.3 + custom CSS (Mobile-first Bottom Navigation)
- **Data Storage:** IndexedDB (via `TG.Blazor.IndexedDB` package) and `localStorage`
- **Maps:** Leaflet.js
- **Icons:** Bootstrap Icons / Open Iconic

---
---
## 🚀 Local Project Setup

1. Ensure you have [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) installed.
2. Clone the repository:
   ```bash
   git clone https://github.com/yourusername/FitnessTestApp.git
   ```
3. Navigate to the project folder and run it:
   ```bash
   cd FitnessTestApp
   dotnet run
   ```
```
