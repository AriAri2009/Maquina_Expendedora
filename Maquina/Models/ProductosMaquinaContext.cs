using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Maquina.Models;

public partial class ProductosMaquinaContext : DbContext
{
    public ProductosMaquinaContext()
    {
    }

    public ProductosMaquinaContext(DbContextOptions<ProductosMaquinaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Producto> Productos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=LAPTOP-PHTCMGVS\\SQLEXPRESS;Database=ProductosMaquina;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.Codigo).HasName("PK__Producto__06370DADC1C54B19");

            entity.Property(e => e.Codigo).HasMaxLength(100);
            entity.Property(e => e.Precio).HasColumnType("decimal(18, 0)");
            entity.Property(e => e.Producto1)
                .HasMaxLength(200)
                .HasColumnName("Producto");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
