using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using LogInCredential.Model;

namespace LogInCredential.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<TokenBlacklist> TokenBlacklist { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

    }
}
