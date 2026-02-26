using TestTask.Api.Services;

var b = WebApplication.CreateBuilder(args);
b.Services.AddControllers();
b.Services.AddScoped<IItemDataService, ItemDataService>();

var app = b.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapFallbackToFile("index.html");
app.Run();
