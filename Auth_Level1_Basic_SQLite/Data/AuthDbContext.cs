using Microsoft.EntityFrameworkCore;
using Auth_Level1_Basic_SQLite.Models;

namespace Auth_Level1_Basic_SQLite.Data
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
    }
}
