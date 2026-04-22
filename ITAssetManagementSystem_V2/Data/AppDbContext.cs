using ITAssetManagementSystem_V2.Models;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManagementSystem_V2.Data
{
    public class AppDbContext : DbContext
    {
        // tabele iz baze koje koristim u aplikaciji
        public DbSet<User> Users { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
        public DbSet<Assignment> Assignments { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // konekcija prema sqlite bazi
            optionsBuilder.UseSqlite("Data Source=itassetmanagement.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // poziv bazne metode
            base.OnModelCreating(modelBuilder);

            // username mora biti jedinstven za svakog korisnika
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // asset tag mora biti jedinstven za svaku opremu
            modelBuilder.Entity<Equipment>()
                .HasIndex(e => e.AssetTag)
                .IsUnique();

            // veza izmedju assignment i user tabele
            // jedan user moze imati vise assignment zapisa
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.User)
                .WithMany(u => u.Assignments)
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // veza izmedju assignment i equipment tabele
            // jedna oprema moze imati vise assignment zapisa kroz historiju
            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Equipment)
                .WithMany(e => e.Assignments)
                .HasForeignKey(a => a.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}