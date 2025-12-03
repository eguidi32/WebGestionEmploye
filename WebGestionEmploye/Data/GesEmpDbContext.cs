using Microsoft.EntityFrameworkCore;
using Models;
namespace Data
{
    public class GesEmpDbContext : DbContext
    {
        public DbSet<Departement>? Departements { get; set; }=null;
        public DbSet<Employe>? Employes { get; set; }=null;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Departement>()
            .ToTable("departements");
            modelBuilder.Entity<Departement>()
            .HasKey(d => d.Id);
            modelBuilder.Entity<Departement>()
            .Property(d => d.Name)
            .IsRequired()
            .HasMaxLength(100);
            
            // Configuration de l'entité Employe
            modelBuilder.Entity<Employe>()
            .ToTable("employes");
            modelBuilder.Entity<Employe>()
            .HasKey(e => e.Id);
            modelBuilder.Entity<Employe>()
            .Property(e => e.Numero)
            .IsRequired()
            .HasMaxLength(50);
            modelBuilder.Entity<Employe>()
            .Property(e => e.NomPrenom)
            .IsRequired()
            .HasMaxLength(200);
            
            // Configuration de la relation entre Employe et Departement
            modelBuilder.Entity<Employe>()
            .HasOne(e => e.Departement)
            .WithMany(d => d.Employes)
            .HasForeignKey(e => e.DepartementId)
            .OnDelete(DeleteBehavior.Restrict);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySql("Server=localhost;Port=3306;Database=GesEmpDB;User=root;Password=;", new MySqlServerVersion(new Version(8, 0, 0)));
        }
    }
}