using Microsoft.EntityFrameworkCore;
using Probenmanagement.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace Probenmanagement.Data;

public class ProbenContext : DbContext
{
    public ProbenContext(DbContextOptions<ProbenContext> options) : base(options) { }

    public DbSet<Probe> Proben => Set<Probe>();
    public DbSet<Bramme> Brammen => Set<Bramme>();
    public DbSet<Status> Status => Set<Status>();
    public DbSet<Lagerplatz> Lagerplaetze => Set<Lagerplatz>();
    public DbSet<Benutzer> Benutzer => Set<Benutzer>();
    public DbSet<Historie> Historien => Set<Historie>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Brammennummer eindeutig
        modelBuilder.Entity<Bramme>()
            .HasIndex(b => b.Brammennummer)
            .IsUnique();

        // Status eindeutig
        modelBuilder.Entity<Status>()
            .HasIndex(s => s.Statusname)
            .IsUnique();

        // Lagerplatz eindeutig
        modelBuilder.Entity<Lagerplatz>()
            .HasIndex(l => l.Bezeichnung)
            .IsUnique();

        // Probe → Bramme
        modelBuilder.Entity<Probe>()
            .HasOne(p => p.Bramme)
            .WithMany(b => b.Proben)
            .HasForeignKey(p => p.BrammeId)
            .OnDelete(DeleteBehavior.Restrict);

        // Probe → Status
        modelBuilder.Entity<Probe>()
            .HasOne(p => p.Status)
            .WithMany(s => s.Proben)
            .HasForeignKey(p => p.StatusId)
            .OnDelete(DeleteBehavior.Restrict);

        // Probe → Lagerplatz (optional)
        modelBuilder.Entity<Probe>()
            .HasOne(p => p.Lagerplatz)
            .WithMany(l => l.Proben)
            .HasForeignKey(p => p.LagerplatzId)
            .OnDelete(DeleteBehavior.SetNull);

        // Probe → Ersteller (optional)
        modelBuilder.Entity<Probe>()
            .HasOne(p => p.Ersteller)
            .WithMany(u => u.ErstellteProben)
            .HasForeignKey(p => p.ErstelltVon)
            .OnDelete(DeleteBehavior.SetNull);

        // Historie → Probe
        modelBuilder.Entity<Historie>()
            .HasOne(h => h.Probe)
            .WithMany(p => p.Historien)
            .HasForeignKey(h => h.ProbeId)
            .OnDelete(DeleteBehavior.Cascade);

        // Seed-Daten: Status
        modelBuilder.Entity<Status>().HasData(
            new Status { StatusId = 1, Statusname = "angelegt" },
            new Status { StatusId = 2, Statusname = "geschnitten" },
            new Status { StatusId = 3, Statusname = "beschriftet" },
            new Status { StatusId = 4, Statusname = "gelagert" },
            new Status { StatusId = 5, Statusname = "abgeholt" },
            new Status { StatusId = 6, Statusname = "im Labor eingegangen" },
            new Status { StatusId = 7, Statusname = "abgeschlossen" }
        );

        // Seed-Daten: Lagerplätze
        modelBuilder.Entity<Lagerplatz>().HasData(
            new Lagerplatz { LagerplatzId = 1, Bezeichnung = "Probenständer 1" },
            new Lagerplatz { LagerplatzId = 2, Bezeichnung = "Probenständer 2" },
            new Lagerplatz { LagerplatzId = 3, Bezeichnung = "Übergabeplatz Labor" },
            new Lagerplatz { LagerplatzId = 4, Bezeichnung = "Zwischenlager BBN" }
        );

        // Seed-Daten: Benutzer
        modelBuilder.Entity<Benutzer>().HasData(
            new Benutzer { BenutzerId = 1, Name = "Bediener Max", Rolle = "BEDIENER" },
            new Benutzer { BenutzerId = 2, Name = "Vorarbeiter Eva", Rolle = "VORARBEITER" },
            new Benutzer { BenutzerId = 3, Name = "Labor Anna", Rolle = "LABOR" },
            new Benutzer { BenutzerId = 4, Name = "Admin Leo", Rolle = "ADMIN" }
        );
    }
}

