using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Szerda_M7WXJ6.Models;

public partial class EdzoteremContext : DbContext
{
    public EdzoteremContext()
    {
    }

    public EdzoteremContext(DbContextOptions<EdzoteremContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Edzes> Edzes { get; set; }

    public virtual DbSet<Edzo> Edzo { get; set; }

    public virtual DbSet<Foglalas> Foglalas { get; set; }

    public virtual DbSet<Vendeg> Vendeg { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=EdzoteremDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Edzes>(entity =>
        {
            entity.HasKey(e => e.EdzesSk).HasName("PK__Edzes__F7E7E04522B9050C");

            entity.Property(e => e.EdzesSk).HasColumnName("EdzesSK");
            entity.Property(e => e.EdzoFk).HasColumnName("EdzoFK");
            entity.Property(e => e.Idopont).HasColumnType("datetime");
            entity.Property(e => e.KepUrl).HasMaxLength(300);
            entity.Property(e => e.Megnevezes).HasMaxLength(100);

            entity.HasOne(d => d.EdzoFkNavigation).WithMany(p => p.Edzes)
                .HasForeignKey(d => d.EdzoFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Edzes__EdzoFK__5165187F");
        });

        modelBuilder.Entity<Edzo>(entity =>
        {
            entity.HasKey(e => e.EdzoSk).HasName("PK__Edzo__2296C49E7AB65343");

            entity.HasIndex(e => e.Email, "UQ__Edzo__A9D1053400266362").IsUnique();

            entity.Property(e => e.EdzoSk).HasColumnName("EdzoSK");
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nev).HasMaxLength(100);
            entity.Property(e => e.Szakterulet).HasMaxLength(100);
        });

        modelBuilder.Entity<Foglalas>(entity =>
        {
            entity.HasKey(e => e.FoglalasSk).HasName("PK__Foglalas__5BAF7A4CE04D26A1");

            entity.Property(e => e.FoglalasSk).HasColumnName("FoglalasSK");
            entity.Property(e => e.EdzesFk).HasColumnName("EdzesFK");
            entity.Property(e => e.FoglalasDatuma)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Letszam).HasDefaultValue(1);
            entity.Property(e => e.VendegFk).HasColumnName("VendegFK");

            entity.HasOne(d => d.EdzesFkNavigation).WithMany(p => p.Foglalas)
                .HasForeignKey(d => d.EdzesFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Foglalas__EdzesF__571DF1D5");

            entity.HasOne(d => d.VendegFkNavigation).WithMany(p => p.Foglalas)
                .HasForeignKey(d => d.VendegFk)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Foglalas__Vendeg__5629CD9C");
        });

        modelBuilder.Entity<Vendeg>(entity =>
        {
            entity.HasKey(e => e.VendegSk).HasName("PK__Vendeg__A7C65383B69D9AE4");

            entity.HasIndex(e => e.Email, "UQ__Vendeg__A9D1053494267839").IsUnique();

            entity.Property(e => e.VendegSk).HasColumnName("VendegSK");
            entity.Property(e => e.BerletTipus).HasMaxLength(20);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Nev).HasMaxLength(100);
            entity.Property(e => e.Telefon).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
