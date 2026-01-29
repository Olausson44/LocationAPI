using Microsoft.EntityFrameworkCore; // Vi behöver verktygen för databasen
using LocationAPI.Models;          // Vi behöver veta vad "LocationData" är

namespace LocationAPI.Data;

// Den här klassen ÄR din databas i koden
public class ApiDbContext : DbContext
{
    // Konstruktor: Tar emot inställningar (t.ex. "Använd SQLite") och skickar vidare
    public ApiDbContext(DbContextOptions<ApiDbContext> options)
        : base(options)
    {
    }

    // Detta motsvarar TABELLEN i databasen.
    // Vi döper tabellen till "Locations".
    public DbSet<LocationData> Locations { get; set; }
}