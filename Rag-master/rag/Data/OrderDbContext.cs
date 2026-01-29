using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ViskAnna.Rag.Models;

namespace ViskAnna.Rag.Data;

public partial class OrderDbContext : DbContext
{
    public OrderDbContext(DbContextOptions<OrderDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<OutOrder> OutOrders { get; set; }

    public virtual DbSet<OutOrderRow> OutOrderRows { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<OutOrder>(entity =>
        {
            entity.Property(e => e.outorder).ValueGeneratedNever();
            entity.Property(e => e.cust_desc1).UseCollation("Finnish_Swedish_CI_AS");
            entity.Property(e => e.cust_desc2).UseCollation("Finnish_Swedish_CI_AS");
            entity.Property(e => e.del_city).UseCollation("Finnish_Swedish_CI_AS");
            entity.Property(e => e.inv_city).UseCollation("Finnish_Swedish_CI_AS");
        });

        modelBuilder.Entity<OutOrderRow>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__OutOrder__3214EC07CF6C2BB0");

            entity.HasOne(d => d.outorderNavigation).WithMany(p => p.OutOrderRows)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_OutOrderRow_OutOrder");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
