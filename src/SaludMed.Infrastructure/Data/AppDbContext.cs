using Microsoft.EntityFrameworkCore;
using SaludMed.Domain.Entities;
using SaludMed.Domain.Enums;

namespace SaludMed.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PatientRecord> PatientRecords => Set<PatientRecord>();
    public DbSet<Triage> Triages => Set<Triage>();
    public DbSet<Diagnosis> Diagnoses => Set<Diagnosis>();
    public DbSet<Block> Blocks => Set<Block>();
    public DbSet<DiagnosisTemplate> DiagnosisTemplates => Set<DiagnosisTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.HasIndex(u => u.Usuario).IsUnique();
            e.Property(u => u.Usuario).HasMaxLength(100);
            e.Property(u => u.Clave).HasMaxLength(500);
            e.Property(u => u.NombreApellido).HasMaxLength(200);
            e.Property(u => u.DNI).HasMaxLength(20);
            e.Property(u => u.Sexo).HasMaxLength(50);
            e.Property(u => u.Categoria).HasMaxLength(100);
        });

        modelBuilder.Entity<Patient>(e =>
        {
            e.HasIndex(p => p.DNI).IsUnique();
            e.Property(p => p.DNI).HasMaxLength(20);
            e.Property(p => p.NombreApellido).HasMaxLength(200);
            e.Property(p => p.Domicilio).HasMaxLength(500);
            e.Property(p => p.ObraSocialNombre).HasMaxLength(200);
        });

        modelBuilder.Entity<PatientRecord>(e =>
        {
            e.HasOne(pr => pr.Patient)
                .WithMany(p => p.Records)
                .HasForeignKey(pr => pr.PatientId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(pr => pr.Recepcionista)
                .WithMany()
                .HasForeignKey(pr => pr.RecepcionistaId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Triage>(e =>
        {
            e.HasOne(t => t.PatientRecord)
                .WithOne(pr => pr.Triage)
                .HasForeignKey<Triage>(t => t.PatientRecordId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(t => t.Enfermero)
                .WithMany()
                .HasForeignKey(t => t.EnfermeroId)
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(t => t.MotivoConsulta).HasMaxLength(1000);
            e.Property(t => t.SaturacionOxigeno).HasMaxLength(50);
            e.Property(t => t.PresionArterial).HasMaxLength(50);
            e.Property(t => t.HGT).HasMaxLength(50);
        });

        modelBuilder.Entity<Diagnosis>(e =>
        {
            e.HasOne(d => d.PatientRecord)
                .WithOne(pr => pr.Diagnosis)
                .HasForeignKey<Diagnosis>(d => d.PatientRecordId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(d => d.Medico)
                .WithMany()
                .HasForeignKey(d => d.MedicoId)
                .OnDelete(DeleteBehavior.Restrict);
            e.Property(d => d.Diagnostico).HasMaxLength(2000);
            e.Property(d => d.Tratamiento).HasMaxLength(2000);
            e.Property(d => d.Observaciones).HasMaxLength(4000);
        });

        modelBuilder.Entity<Block>(e =>
        {
            e.HasIndex(b => b.Index).IsUnique();
            e.HasOne(b => b.PatientRecord)
                .WithMany()
                .HasForeignKey(b => b.PatientRecordId)
                .OnDelete(DeleteBehavior.Cascade);
            e.Property(b => b.Hash).HasMaxLength(128);
            e.Property(b => b.PreviousHash).HasMaxLength(128);
            e.Property(b => b.DataHash).HasMaxLength(128);
        });

        modelBuilder.Entity<DiagnosisTemplate>(e =>
        {
            e.Property(d => d.Nombre).HasMaxLength(200);
            e.Property(d => d.Descripcion).HasMaxLength(1000);
        });
    }
}
