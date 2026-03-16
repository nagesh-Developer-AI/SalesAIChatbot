using Microsoft.EntityFrameworkCore;
using SalesAIChatbot.Data;
using SalesAIChatbot.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddControllers();

// Database connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Custom services
builder.Services.AddScoped<ChatService>();
builder.Services.AddScoped<ExcelService>();
builder.Services.AddSingleton<MLModelService>();

var app = builder.Build();

// Enable static files (for index.html)
app.UseStaticFiles();

app.UseRouting();

app.MapControllers();

// Load Excel data at startup
using (var scope = app.Services.CreateScope())
{
    var excelService = scope.ServiceProvider.GetRequiredService<ExcelService>();

    string filePath = Path.Combine("Dataset", "salesdata.xlsx");

    if (File.Exists(filePath))
    {
        excelService.ImportExcel(filePath);
    }
}

app.Run();