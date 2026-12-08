using FİNAL_ÖDEVİ.Models;
using Microsoft.EntityFrameworkCore;

namespace FİNAL_ÖDEVİ.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Platform> Platforms { get; set; }
        public DbSet<Developer> Developers { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Achievement> Achievements { get; set; }
        public DbSet<DLC> DLCs { get; set; }
        public DbSet<GameImage> GameImages { get; set; }
        public DbSet<SystemRequirement> SystemRequirements { get; set; }
        public DbSet<UserLibrary> UserLibraries { get; set; }
        public DbSet<Wishlist> Wishlists { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<News> News { get; set; }
    }
}