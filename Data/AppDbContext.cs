using Microsoft.EntityFrameworkCore;
using XestexanaSistemi.Models;

namespace XestexanaSistemi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
        {
            
        }
        public DbSet<Xeste> Xestes { get; set; }
        public DbSet<Hekim> Hekims { get; set; }
        public DbSet<Qebul> Qebuls { get; set; }
        public DbSet<Laboratoriya> Laboratoriyas { get; set; }
        public DbSet<Resept> Resepts { get; set; }
        public DbSet<Diaqnoz> Diaqnozs { get; set; }
        public DbSet<Yatis> Yatis { get; set; }
        public DbSet<Sobe> Sobes { get; set; }
        public DbSet<Palata> Palatas { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Palata>().HasKey(p => p.PalataNomresi);
            builder.Entity<Yatis>()
                .HasOne(y => y.Xeste)
                .WithMany(x => x.Yatislar)
                .HasForeignKey(y => y.XesteId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.Entity<Yatis>()
                .HasOne(y => y.Palata)
                .WithMany(p => p.Yatislar)
                .HasForeignKey(y => y.PalataNomresi)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
