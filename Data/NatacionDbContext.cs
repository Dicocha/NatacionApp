using Microsoft.EntityFrameworkCore;
using NatacionApp.Models;

namespace NatacionApp.Data;

public class NatacionDbContext : DbContext
{
    public NatacionDbContext(DbContextOptions<NatacionDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Asistencia> Asistencias => Set<Asistencia>();
    public DbSet<Recuperacion> Recuperaciones => Set<Recuperacion>();
    public DbSet<MesCancelado> MesesCancelados => Set<MesCancelado>();
    public DbSet<Entrenador> Entrenadores => Set<Entrenador>();
    public DbSet<UsuarioSistema> UsuariosSistema => Set<UsuarioSistema>();
    public DbSet<Horario> Horarios => Set<Horario>();
    public DbSet<PersonaHorario> PersonasHorarios => Set<PersonaHorario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(u => u.Nombre).IsRequired().HasMaxLength(100);
            e.Property(u => u.Email).IsRequired().HasMaxLength(150);
            e.HasIndex(u => u.Email).IsUnique();
            e.Ignore(u => u.Edad);
        });

        modelBuilder.Entity<Asistencia>(e =>
        {
            e.HasOne(a => a.Usuario)
             .WithMany(u => u.Asistencias)
             .HasForeignKey(a => a.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Recuperacion>(e =>
        {
            e.HasOne(r => r.Usuario)
             .WithMany(u => u.Recuperaciones)
             .HasForeignKey(r => r.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<MesCancelado>(e =>
        {
            e.HasOne(m => m.Usuario)
             .WithMany(u => u.MesesCancelados)
             .HasForeignKey(m => m.UsuarioId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<UsuarioSistema>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasOne(u => u.Entrenador)
             .WithMany(t => t.UsuariosSistema)
             .HasForeignKey(u => u.EntrenadorId)
             .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Horario>(e =>
        {
            e.Property(h => h.Hora).HasColumnType("time");
        });

        modelBuilder.Entity<PersonaHorario>(e =>
        {
            e.HasOne(ph => ph.Horario)
             .WithMany(h => h.PersonasHorarios)
             .HasForeignKey(ph => ph.HorarioId)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasIndex(ph => new { ph.PersonaId, ph.PersonaTipo, ph.HorarioId }).IsUnique();
        });
    }
}
