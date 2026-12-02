using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace PetShop.Models;

public partial class DbPetShopContext : DbContext
{
    public DbPetShopContext()
    {
    }

    public DbPetShopContext(DbContextOptions<DbPetShopContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Agendamento> Agendamento { get; set; }

    public virtual DbSet<Pet> Pet { get; set; }

    public virtual DbSet<Tutor> Tutor { get; set; }

    public virtual DbSet<Usuario> Usuario { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=ConexaoSqlServer");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Agendamento>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("Agendamento");

            entity.Property(e => e.DataHora).HasColumnType("datetime");
            entity.Property(e => e.StatusAgendamento)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Valor).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.CodigoPetNavigation).WithMany(p => p.Agendamento)
                .HasForeignKey(d => d.CodigoPet)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Agendamento_Pet");

            entity.HasOne(d => d.CodigoTutorNavigation).WithMany(p => p.Agendamento)
                .HasForeignKey(d => d.CodigoTutor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Agendamento_Tutor");
        });

        modelBuilder.Entity<Pet>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("Pet");

            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Raca)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Tutor>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("Tutor");

            entity.Property(e => e.Cpf)
                .HasMaxLength(64)
                .IsUnicode(false);
            entity.Property(e => e.Nome)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefone)
                .HasMaxLength(15)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Codigo);

            entity.ToTable("Usuario");

            entity.Property(e => e.Login)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Senha)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
