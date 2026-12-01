
using System;
using Microsoft.EntityFrameworkCore;
using GestionEntreprise.Models;

namespace GestionEntreprise.Donnees
{
    public class ApplicationDbContext : DbContext
    {
        // Constructeur du contexte de base de données.
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Configuration de la connexion à PostgreSQL.
        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            // Vérifier si la connexion n'est pas déjà configurée.
            if (!optionsBuilder.IsConfigured)
            {
                // Récupérer le mot de passe depuis la variable d'environnement.
                string motDePasse =
                    Environment.GetEnvironmentVariable("MotDePasseBD")
                    ?? throw new InvalidOperationException(
                        "La variable MotDePasseBD n'est pas définie.");

                // Construire la chaîne de connexion.
                string chaineConnexion =
                    $"Host=localhost;Database=postgres;Username=postgres;Password={motDePasse}";

                // Utiliser PostgreSQL avec Entity Framework Core.
                optionsBuilder.UseNpgsql(chaineConnexion);
            }
        }

        // Représentation des cinq tables de la base de données.
        public DbSet<Departement> Departements { get; set; }
        public DbSet<Employe> Employes { get; set; }
        public DbSet<Projet> Projets { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<EmployeProjet> EmployesProjets { get; set; }

        // Configuration des clés, contraintes et relations.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Un nom de département doit être unique.
            modelBuilder.Entity<Departement>()
                .HasIndex(d => d.NomDepartement)
                .IsUnique();

            // Un nom de rôle doit être unique.
            modelBuilder.Entity<Role>()
                .HasIndex(r => r.NomRole)
                .IsUnique();

            // Un nom de projet doit être unique.
            modelBuilder.Entity<Projet>()
                .HasIndex(p => p.NomProjet)
                .IsUnique();

            // Un employé ne peut pas avoir deux fois le même prénom et nom.
            modelBuilder.Entity<Employe>()
                .HasIndex(e => new { e.Prenom, e.Nom })
                .IsUnique();

            // Définir la clé primaire composée de employes_projets.
            modelBuilder.Entity<EmployeProjet>()
                .HasKey(ep => new { ep.IdEmploye, ep.IdProjet });

            // Relation entre employé et département.
            // Si le département est supprimé, l'identifiant devient NULL.
            modelBuilder.Entity<Employe>()
                .HasOne(e => e.Departement)
                .WithMany()
                .HasForeignKey(e => e.IdDepartement)
                .OnDelete(DeleteBehavior.SetNull);

            // Relation entre employe_projets et employé.
            modelBuilder.Entity<EmployeProjet>()
                .HasOne(ep => ep.Employe)
                .WithMany()
                .HasForeignKey(ep => ep.IdEmploye);

            // Relation entre employe_projets et projet.
            modelBuilder.Entity<EmployeProjet>()
                .HasOne(ep => ep.Projet)
                .WithMany()
                .HasForeignKey(ep => ep.IdProjet);

            // Relation entre employe_projets et rôle.
            modelBuilder.Entity<EmployeProjet>()
                .HasOne(ep => ep.Role)
                .WithMany()
                .HasForeignKey(ep => ep.IdRole);
        }
    }
}
