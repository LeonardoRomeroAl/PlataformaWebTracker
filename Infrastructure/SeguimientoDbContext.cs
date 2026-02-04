using Microsoft.EntityFrameworkCore;
using Seguimiento.Domain.Entities;

namespace Seguimiento.Infrastructure;

public class SeguimientoDbContext : DbContext
{
    public SeguimientoDbContext(DbContextOptions<SeguimientoDbContext> options)
        : base(options)
    {
    }

    public DbSet<UsuarioSeguimiento> UsuariosSeguimiento => Set<UsuarioSeguimiento>();
    public DbSet<Transportista> Transportistas => Set<Transportista>();
    public DbSet<UnidadTransporte> UnidadesTransporte => Set<UnidadTransporte>();
    public DbSet<AsignacionUnidad> AsignacionesUnidad => Set<AsignacionUnidad>();
    public DbSet<Envio> Envios => Set<Envio>();
    public DbSet<PosicionUnidad> PosicionesUnidad => Set<PosicionUnidad>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<UsuarioSeguimiento>(b =>
        {
            b.ToTable("UsuariosSeguimiento");
            b.HasKey(x => x.UsuarioId);
            b.HasIndex(x => x.Username).IsUnique();
        });

        modelBuilder.Entity<Transportista>(b =>
        {
            b.ToTable("Transportistas");
            b.HasKey(x => x.TransportistaId);

            b.HasOne(x => x.Usuario)
             .WithMany(u => u.Transportistas)
             .HasForeignKey(x => x.UsuarioId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<UnidadTransporte>(b =>
        {
            b.ToTable("UnidadesTransporte");
            b.HasKey(x => x.UnidadId);
        });

        modelBuilder.Entity<AsignacionUnidad>(b =>
        {
            b.ToTable("AsignacionesUnidad");
            b.HasKey(x => x.AsignacionId);

            b.HasOne(x => x.Unidad)
             .WithMany(u => u.Asignaciones)
             .HasForeignKey(x => x.UnidadId);

            b.HasOne(x => x.Transportista)
             .WithMany(t => t.Asignaciones)
             .HasForeignKey(x => x.TransportistaId);
        });

        modelBuilder.Entity<Envio>(b =>
        {
            b.ToTable("Envios");
            b.HasKey(x => x.EnvioId);

            b.HasOne(x => x.Unidad)
             .WithMany(u => u.Envios)
             .HasForeignKey(x => x.UnidadId)
             .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(x => x.Transportista)
             .WithMany(t => t.Envios)
             .HasForeignKey(x => x.TransportistaId)
             .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PosicionUnidad>(b =>
        {
            b.ToTable("PosicionesUnidad");
            b.HasKey(x => x.PosicionId);

            b.HasOne(x => x.Unidad)
             .WithMany(u => u.Posiciones)
             .HasForeignKey(x => x.UnidadId);

            b.HasOne(x => x.Envio)
             .WithMany(e => e.Posiciones)
             .HasForeignKey(x => x.EnvioId)
             .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(x => new { x.UnidadId, x.FechaHora });
        });
    }
}
