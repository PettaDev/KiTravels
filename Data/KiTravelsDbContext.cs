using System;
using System.Collections.Generic;
using KiTravelsApi.Models;
using Microsoft.EntityFrameworkCore;

namespace KiTravelsApi.Data;

public partial class KiTravelsDbContext : DbContext
{
    public KiTravelsDbContext()
    {
    }

    public KiTravelsDbContext(DbContextOptions<KiTravelsDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CategoriasGasto> CategoriasGastos { get; set; }

    public virtual DbSet<Gasto> Gastos { get; set; }

    public virtual DbSet<Roteiro> Roteiros { get; set; }

    public virtual DbSet<RoteiroItem> RoteiroItens { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Viagem> Viagens { get; set; }

    public virtual DbSet<Voo> Voos { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasPostgresEnum("tipo_roteiro_item", new[] { "atividade", "ponto_turistico", "restaurante", "evento", "outros" });

        modelBuilder.Entity<CategoriasGasto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("categorias_gastos_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
        });

        modelBuilder.Entity<Gasto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("gastos_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Moeda)
                .HasDefaultValueSql("'BRL'::bpchar")
                .IsFixedLength();

            entity.HasOne(d => d.Categoria).WithMany(p => p.Gastos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("gastos_categoria_id_fkey");

            entity.HasOne(d => d.RoteiroItem).WithMany(p => p.Gastos)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("gastos_roteiro_item_id_fkey");

            entity.HasOne(d => d.UsuarioPagou).WithMany(p => p.Gastos)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("gastos_usuario_pagou_id_fkey");

            entity.HasOne(d => d.Viagem).WithMany(p => p.Gastos).HasConstraintName("gastos_viagem_id_fkey");
        });

        modelBuilder.Entity<Roteiro>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roteiros_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(d => d.Viagem).WithMany(p => p.Roteiros).HasConstraintName("roteiros_viagem_id_fkey");
        });

        modelBuilder.Entity<RoteiroItem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("roteiro_itens_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.CustoEstimado).HasDefaultValueSql("0.00");
            entity.Property(e => e.Moeda)
                .HasDefaultValueSql("'BRL'::bpchar")
                .IsFixedLength();
            entity.Property(e => e.Ordem).HasDefaultValue(0);

            entity.HasOne(d => d.Roteiro).WithMany(p => p.RoteiroItens).HasConstraintName("roteiro_itens_roteiro_id_fkey");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("usuarios_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
        });

        modelBuilder.Entity<Viagem>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("viagens_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Moeda)
                .HasDefaultValueSql("'BRL'::bpchar")
                .IsFixedLength();

            entity.HasOne(d => d.Usuario).WithMany(p => p.Viagens).HasConstraintName("viagens_usuario_id_fkey");
        });

        modelBuilder.Entity<Voo>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("voos_pkey");

            entity.Property(e => e.Id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
            entity.Property(e => e.Moeda)
                .HasDefaultValueSql("'BRL'::bpchar")
                .IsFixedLength();

            entity.HasOne(d => d.Viagem).WithMany(p => p.Voos).HasConstraintName("voos_viagem_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
