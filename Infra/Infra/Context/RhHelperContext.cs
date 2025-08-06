using Domain.Entidades;
using Microsoft.EntityFrameworkCore;

namespace Infra.Context;

public partial class RhHelperContext : DbContext
{
    public RhHelperContext(DbContextOptions<RhHelperContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Candidato> Candidato { get; set; }

    public virtual DbSet<Cargo> Cargo { get; set; }

    public virtual DbSet<Status> Status { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Candidato>(entity =>
        {
            entity.ToTable("Candidatos");
            entity.HasKey(e => e.Id).HasName("Candidatos_pkey");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CidadeNaturalidade).HasColumnName("cidadeNaturalidade");
            entity.Property(e => e.Cpf).HasColumnName("cpf");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Curriculo)
                .HasMaxLength(255)
                .HasColumnName("curriculo");
            entity.Property(e => e.DataNascimento).HasColumnName("dataNascimento");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Endereco).HasColumnName("endereco");
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .HasColumnName("nome");
            entity.Property(e => e.ObsStatus).HasColumnName("obsStatus");
            entity.Property(e => e.Status).HasColumnName("status");
            entity.Property(e => e.Telefone).HasColumnName("telefone");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");

            entity.HasOne(d => d.Cargo).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.CargoId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("Candidatos_CargoId_fkey");

            entity.HasOne(d => d.StatusNavigation).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("Candidatos_StatusId_fkey");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Candidatos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("Candidatos_UsuarioId_fkey");
        });

        modelBuilder.Entity<Cargo>(entity =>
        {
            entity.ToTable("Cargos");
            entity.HasKey(e => e.Id).HasName("Cargos_pkey");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ativo).HasColumnName("ativo");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Descricao)
                .HasMaxLength(255)
                .HasColumnName("descricao");
            entity.Property(e => e.MediaSalarial).HasColumnName("mediaSalarial");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.VagasAbertas).HasColumnName("vagasAbertas");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Cargos)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("Cargos_UsuarioId_fkey");
        });

        modelBuilder.Entity<Status>(entity =>
        {
            entity.ToTable("Statuses");
            entity.HasKey(e => e.Id).HasName("Statuses_pkey");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Ativo).HasColumnName("ativo");
            entity.Property(e => e.Cor)
                .HasMaxLength(255)
                .HasColumnName("cor");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Descricao).HasColumnName("descricao");
            entity.Property(e => e.Obs).HasColumnName("obs");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Statuses)
                .HasForeignKey(d => d.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("Statuses_UsuarioId_fkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.Id).HasName("Usuarios_pkey");

            entity.HasIndex(e => e.Email, "Usuarios_email_key").IsUnique();

            entity.HasIndex(e => e.Login, "Usuarios_login_key").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Admin).HasColumnName("admin");
            entity.Property(e => e.CreatedAt).HasColumnName("createdAt");
            entity.Property(e => e.Email)
                .HasMaxLength(255)
                .HasColumnName("email");
            entity.Property(e => e.Login)
                .HasMaxLength(255)
                .HasColumnName("login");
            entity.Property(e => e.Nome)
                .HasMaxLength(255)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .HasColumnName("senha");
            entity.Property(e => e.UpdatedAt).HasColumnName("updatedAt");
            entity.Property(e => e.UrlImagemPerfil)
                .HasMaxLength(255)
                .HasColumnName("urlImagemPerfil");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
