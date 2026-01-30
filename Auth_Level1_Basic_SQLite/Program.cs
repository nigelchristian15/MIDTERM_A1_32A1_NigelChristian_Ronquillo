using Auth_Level1_Basic_SQLite.Data;
using Auth_Level1_Basic_SQLite.Models;
using Auth_Level1_Basic_SQLite.Middleware;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// SQLite EF Core
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseSqlite("Data Source=auth.db"));

builder.Services.AddControllers();

var app = builder.Build();

// Auto-create SQLite DB + Users table
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AuthDbContext>();

    db.Database.EnsureCreated();

    if (!db.Users.Any())
    {
        db.Users.Add(new User
        {
            Username = "admin",
            Password = "password"
        });
        db.SaveChanges();
    }
}

app.UseMiddleware<BasicAuthMiddleware>();

app.MapControllers();
app.Run();
