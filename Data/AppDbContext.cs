
using CoreWebAPI.DTOs.Auth;
using CoreWebAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace CoreWebAPI.Data
{
    public class AppDbContext: DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Users> LoginUsers { get; set; }
        public DbSet<UserViewDto> UserViewDto { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)=> optionsBuilder.UseSqlServer("Name=DefaultConnection");
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Username).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Password).IsRequired().HasMaxLength(200);
                entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(254);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.Property(e => e.UserId).IsRequired(false);
            });
            modelBuilder.Entity<UserViewDto>().HasNoKey();
        }
    }
}
