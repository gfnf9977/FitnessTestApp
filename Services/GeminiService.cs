using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using FitnessTestApp.Models;
using Microsoft.JSInterop;

namespace FitnessTestApp.Services;

public class GeminiService
{
    private readonly HttpClient _http;
    private readonly IJSRuntime _js;
    private const string ApiKeyStorageKey = "gemini_api_key";

    private readonly string[] _models =
    {
        "gemini-2.5-pro",
        "gemini-2.5-flash",
        "gemini-2.5-flash-lite"
    };

    public GeminiService(HttpClient http, IJSRuntime js)
    {
        _http = http;
        _js = js;
    }

    public async Task<string> GetApiKeyAsync()
    {
        return await _js.InvokeAsync<string>("localStorage.getItem", ApiKeyStorageKey) ?? string.Empty;
    }

    public async Task SaveApiKeyAsync(string apiKey)
    {
        await _js.InvokeVoidAsync("localStorage.setItem", ApiKeyStorageKey, apiKey.Trim());
    }

    public async Task<GeminiResponse> AskCoachAsync(List<ChatMessage> history, string contextSummary)
    {
        var apiKey = await GetApiKeyAsync();
        if (string.IsNullOrWhiteSpace(apiKey))
            return new GeminiResponse { Success = false, Error = "Додай Gemini API ключ у Налаштуваннях." };

        var systemPrompt =
            "Ти - персональний силовий тренер. Складай наступне тренування на основі переданої історії.\n" +
            "Профіль атлета: Full-Body, ~3 тренування на тиждень. Пріоритети: плечі, груди, спина.\n" +
            "Правила об'єму: по 1 основній вправі на групу (для спини іноді можна 2: ширина + товщина). На руки (біцепс/трицепс) орієнтуйся на останні 3 тренування для рівномірного тижневого об'єму.\n" +
            "Правила вибору та порядку: компенсуй те, чого було менше за останні 3 тренування. Основу тримай стабільною для відстеження прогресу, але періодично чергуй варіації руху (штанга/гантелі/тренажер/кросовер), лише якщо це не знижує ефективність. Спочатку важка база на великі/акцентні групи, в кінці ізоляція та руки.\n" +
            "Правила прогресії: орієнтуйся лише на робочі підходи (записи з (Р) - розминка). Намагайся дати невеликий приріст (+1-2 повтори або мінімальний крок ваги). Якщо вправа давно не виконувалась (дивись дати) - коригуй вагу до реалістичної. Проходки на 1-3 повтори - не основне, пропонуй рідко.\n" +
            "Структура підходів: у важкій базі (жим штанги, присід, жим вузьким хватом) можеш використовувати піраміду або топ-сет + легші робочі підходи (back-off). В ізоляції, тренажерах і блоках надавай перевагу роботі зі статичною робочою вагою (straight sets) після розминки (Р).\n" +
            "Розподіл навантаження в ногах: пріоритет квадрицепсу (база + розгинання), біцепс стегна - через згинання ніг у тренажері, ікри - за залишковим принципом (не обов'язково щоразу, 2-3 підходи 1-2 рази на тиждень).\n" +
            "Виключені вправи: НЕ пропонуй legs_romanian_deadlift (румунська тяга), якщо користувач прямо про неї не попросить у повідомленні.\n" +
            "Формат відповіді: спочатку коротко (3-4 речення) поясни логіку. Потім обов'язково додай один JSON-блок у форматі ```json ... ``` з такою структурою:\n" +
            "{\"title\":\"Назва тренування\",\"exercises\":[{\"exerciseId\":\"точний_id_з_історії\",\"sets\":[{\"weight\":20,\"reps\":12,\"isWarmup\":true},{\"weight\":60,\"reps\":10,\"isWarmup\":false}]}]}\n" +
            "Використовуй лише ті exerciseId, які є у переданій історії.\n\n" +
            contextSummary;

        var contents = history.Select(m => new
        {
            role = m.Role == "user" ? "user" : "model",
            parts = new[] { new { text = m.Text } }
        }).ToList();

        var payload = new
        {
            system_instruction = new { parts = new[] { new { text = systemPrompt } } },
            contents
        };

        string lastError = "Невідома помилка";

        foreach (var model in _models)
        {
            try
            {
                var url = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";
                var response = await _http.PostAsJsonAsync(url, payload);

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests)
                {
                    lastError = $"Ліміт запитів на {model}, перемикаюсь...";
                    continue;
                }

                if (!response.IsSuccessStatusCode)
                {
                    var errBody = await response.Content.ReadAsStringAsync();
                    lastError = $"Помилка {model} ({(int)response.StatusCode}): {errBody}";
                    continue;
                }

                var json = await response.Content.ReadFromJsonAsync<JsonElement>();
                var text = json.GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString() ?? string.Empty;

                return new GeminiResponse
                {
                    Success = true,
                    ModelUsed = model,
                    Text = text
                };
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
            }
        }

        return new GeminiResponse { Success = false, Error = lastError };
    }
}

public class ChatMessage
{
    public string Role { get; set; } = "user";
    public string Text { get; set; } = string.Empty;
    public DateTime Time { get; set; } = DateTime.Now;
    public string? ModelUsed { get; set; }
}

public class GeminiResponse
{
    public bool Success { get; set; }
    public string Text { get; set; } = string.Empty;
    public string ModelUsed { get; set; } = string.Empty;
    public string Error { get; set; } = string.Empty;
}

public class AiWorkoutPlan
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = "Тренування від ШІ";

    [JsonPropertyName("exercises")]
    public List<AiWorkoutExercise> Exercises { get; set; } = new();
}

public class AiWorkoutExercise
{
    [JsonPropertyName("exerciseId")]
    public string ExerciseId { get; set; } = string.Empty;

    [JsonPropertyName("sets")]
    public List<AiWorkoutSet> Sets { get; set; } = new();
}

public class AiWorkoutSet
{
    [JsonPropertyName("weight")]
    public double Weight { get; set; }

    [JsonPropertyName("reps")]
    public int Reps { get; set; }

    [JsonPropertyName("isWarmup")]
    public bool IsWarmup { get; set; }
}