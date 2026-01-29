using Microsoft.EntityFrameworkCore;
using ViskAnna.Rag.Models;

namespace ViskAnna.Rag.Data;

public class ProductDbContext : DbContext
{
    public ProductDbContext(DbContextOptions<ProductDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ProductEntity> Products { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductEntity>(entity =>
        {
            // Table name mapping
            entity.ToTable("Products");

            // Primary key
            entity.HasKey(e => e.ProdId).HasName("PK_Product");

            // Column mappings
            entity.Property(e => e.ProdId)
                .HasColumnName("prod_id");

            entity.Property(e => e.ArtId)
                .HasColumnName("art_id");

            entity.Property(e => e.ArtName)
                .HasColumnName("artname");

            entity.Property(e => e.AttrCode)
                .HasColumnName("attr1_code");

            entity.Property(e => e.AttrDescription)
                .HasColumnName("attr1_desc");

            entity.Property(e => e.PriceSales)
                .HasColumnName("price_sales");

            entity.Property(e => e.CurrentPrice)
                .HasColumnName("current_price");

            entity.Property(e => e.Vat)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("vat");
        });
    }
}
