using Microsoft.EntityFrameworkCore;
using Models;

namespace Data
{
    public class GesEmpDbContext : DbContext
    {
        public DbSet<Departement> Departements { get; set; } = null!;
        public DbSet<Employe> Employes { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Departement>()
                .ToTable("Departements");
            modelBuilder.Entity<Departement>()
                .HasKey(d => d.Id);
            modelBuilder.Entity<Departement>()
                .Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Employe>()
                .ToTable("Employes");
            modelBuilder.Entity<Employe>()
                .HasKey(e => e.Id);
            modelBuilder.Entity<Employe>()
                .Property(e => e.Numero)
                .IsRequired();
            modelBuilder.Entity<Employe>()
                .Property(e => e.NomComplet)
                .IsRequired()
                .HasMaxLength(100);
            modelBuilder.Entity<Employe>()
                .Property(e => e.Telephone)
                .IsRequired()
                .HasMaxLength(9);
            modelBuilder.Entity<Employe>()
                .Property(e => e.Addresse);
            modelBuilder.Entity<Employe>()
                .Property(e => e.DepartementId)
                .IsRequired();
            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Departement)
                .WithMany(d => d.Employes)
                .HasForeignKey(e => e.DepartementId);
            
            modelBuilder.Entity<Departement>()
                .HasMany(d => d.Employes)
                .WithOne(e => e.Departement)
                .HasForeignKey(e => e.DepartementId);
            
            
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;Port=3306;Database=gesempdb;User=root;Password=241205;", new MySqlServerVersion(new Version(9, 4, 0)));
        }
    }
}