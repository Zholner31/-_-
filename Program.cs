using DeepSeekPromptPlatform.Data;
using DeepSeekPromptPlatform.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = ".DeepSeekPromptPlatform.Session";
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var aiProvider = builder.Configuration["Ai:Provider"] ?? "Ollama";

switch (aiProvider.ToLowerInvariant())
{
    case "ollama":
        builder.Services.AddHttpClient<IAiService, OllamaAiService>(client =>
        {
            var baseUrl = builder.Configuration["Ollama:BaseUrl"] ?? "http://localhost:11434";
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromMinutes(5);
        });
        break;

    case "deepseek":
        builder.Services.AddHttpClient<IAiService, DeepSeekService>(client =>
        {
            var baseUrl = builder.Configuration["DeepSeek:BaseUrl"] ?? "https://api.deepseek.com";
            client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromMinutes(2);
        });
        break;

    case "yandex":
    case "yandexgpt":
        builder.Services.AddHttpClient<IAiService, YandexGptService>(client =>
        {
            client.BaseAddress = new Uri("https://llm.api.cloud.yandex.net/");
            client.Timeout = TimeSpan.FromMinutes(2);
        });
        break;

    case "gemini":
        builder.Services.AddHttpClient<IAiService, GeminiAiService>(client =>
        {
            client.BaseAddress = new Uri("https://generativelanguage.googleapis.com/");
            client.Timeout = TimeSpan.FromMinutes(2);
        });
        break;

    default:
        builder.Services.AddSingleton<IAiService, DemoAiService>();
        break;
}

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
