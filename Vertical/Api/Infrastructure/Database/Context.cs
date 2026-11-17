using Api.Domain.Models;
using Api.Infrastructure.Database.Maps;
using Microsoft.EntityFrameworkCore;

namespace Api.Infrastructure.Database
{
    public class Context(DbContextOptions options) : DbContext(options)
    {
        public DbSet<Keys> Keys => Set<Keys>();
        public DbSet<User> User => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserMap).Assembly);
        }
    }
}