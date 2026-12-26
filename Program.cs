using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using FitnessTestApp;
using FitnessTestApp.Services;
using TG.Blazor.IndexedDB;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");


builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddIndexedDB(dbStore =>
{
    dbStore.DbName = "FitnessAppDb";
    dbStore.Version = 9;

    dbStore.Stores.Add(new StoreSchema
    {
        Name = "BodyMetrics",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });

    dbStore.Stores.Add(new StoreSchema
    {
        Name = "Exercises",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });

    dbStore.Stores.Add(new StoreSchema
    {
        Name = "WorkoutSessions",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });

    dbStore.Stores.Add(new StoreSchema
    {
        Name = "NutritionLogs",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "CardioSessions",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "NutritionTargets",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "FavoriteExercises",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });
    dbStore.Stores.Add(new StoreSchema
    {
        Name = "HiddenExercises",
        PrimaryKey = new IndexSpec { Name = "id", KeyPath = "id", Auto = false }
    });
});

builder.Services.AddScoped<GeminiService>();

await builder.Build().RunAsync();