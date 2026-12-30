using Microsoft.EntityFrameworkCore;
using SeguiPOS_Domain.Entities;

namespace SeguiPOS_Infrastructure.Data;

public class SeguiPOSContext : DbContext
{
    public SeguiPOSContext(DbContextOptions<SeguiPOSContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios { get; set; }
    public DbSet<Nivel> Niveles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("usuarios");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo).HasColumnName("codigo").HasMaxLength(20).IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(100).IsRequired();
            entity.Property(e => e.PinHash).HasColumnName("pin_hash").HasMaxLength(255).IsRequired();
            entity.Property(e => e.NivelId).HasColumnName("nivel_id");
            entity.Property(e => e.Activo).HasColumnName("activo");
            entity.Property(e => e.PermiteAbrirCajon).HasColumnName("permite_abrir_cajon");
            entity.Property(e => e.CveXref).HasColumnName("cve_xref").HasMaxLength(254);
	    entity.Property(e => e.FechaCreacion)
	        .HasColumnName("fecha_creacion")
	        .HasDefaultValueSql("GETDATE()");
            entity.Property(e => e.UsuarioCreacion).HasColumnName("usuario_creacion").HasMaxLength(20);
            entity.Property(e => e.FechaModificacion).HasColumnName("fecha_modificacion");
            entity.Property(e => e.UsuarioModificacion).HasColumnName("usuario_modificacion").HasMaxLength(20);

            entity.HasOne(e => e.Nivel)
                  .WithMany(n => n.Usuarios)
                  .HasForeignKey(e => e.NivelId)
                  .HasConstraintName("FK_usuarios_niveles");
        });

        modelBuilder.Entity<Nivel>(entity =>
        {
            entity.ToTable("niveles");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Codigo).HasColumnName("codigo").HasMaxLength(10).IsRequired();
            entity.Property(e => e.Nombre).HasColumnName("nombre").HasMaxLength(50).IsRequired();
            entity.Property(e => e.VerCredito).HasColumnName("ver_credito");
            entity.Property(e => e.VerTarifas).HasColumnName("ver_tarifas");
            entity.Property(e => e.VerAlertas).HasColumnName("ver_alertas");
            entity.Property(e => e.VerSusVentas).HasColumnName("ver_sus_ventas");
            entity.Property(e => e.Activo).HasColumnName("activo");
        });
    }
}
