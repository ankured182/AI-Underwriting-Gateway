using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

var builder = WebApplication.CreateBuilder(args);

// 1. Connection String (Points to your Docker Postgres)
var connectionString = "Host=localhost;Port=5433;Database=underwriting_portal;Username=admin;Password=password123";
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

var app = builder.Build();

// 2. The "Entry Point" - This is where the Agent uploads the form
app.MapPost("/submit", async (ApplicationRequest request, AppDbContext db) =>
{
    var entry = new UnderwritingApplication
    {
        AgentName = request.AgentName,
        Status = "Pending", // The Python worker will look for this
        RawDataJson = "{}"   // Placeholder for AI results
    };

    db.Applications.Add(entry);
    await db.SaveChangesAsync();

    return Results.Accepted($"/status/{entry.Id}", new { entry.Id, Message = "Form received. AI processing started." });
});

// 3. The "Status Check" - To see if AI is done
app.MapGet("/status/{id}", async (int id, AppDbContext db) =>
    await db.Applications.FindAsync(id) is UnderwritingApplication app 
        ? Results.Ok(app) 
        : Results.NotFound());

// Automatically create the database table on startup (SVP Move)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.Run();

// --- DATA MODELS ---
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<UnderwritingApplication> Applications => Set<UnderwritingApplication>();
}

public class UnderwritingApplication
{
    public int Id { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    
    [Column(TypeName = "jsonb")] // The Magic Column for the AI results
    public string RawDataJson { get; set; } = "{}";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public record ApplicationRequest(string AgentName);