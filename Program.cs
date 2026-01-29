using LocationAPI.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using LocationAPI.Models;


var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Lägg till den DbContext ni skapar för er databas här
builder.Services.AddDbContext<ApiDbContext>(options =>
   options.UseSqlite("Data Source=location.db"));


//Låt detta vara kvar! Utan denna inställning kommer inte websidan att få access till API:et.
// Läs mer här: https://developer.mozilla.org/en-US/docs/Web/HTTP/Guides/CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApiDbContext>();
    
    if (!context.Locations.Any())
    {
        var json = File.ReadAllText("se.json");
        
        
        var options = new JsonSerializerOptions
        {
            NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.AllowReadingFromString
        };
        
        
        var locations = JsonSerializer.Deserialize<List<LocationData>>(json, options);
        
        if (locations != null)
        {
            context.Locations.AddRange(locations);
            context.SaveChanges();
        }
    }
}

// Denna hör ihop med CORS-inställningen ovan
app.UseCors();

//Ni ska inte skriva era endpoints här i Program.cs utan i separata controllers, så använd denna:
app.MapControllers();

app.Run();