using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Viskanna.Customer.Models;

namespace Viskanna.Customer.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Models.Customer> Customers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Models.Customer>(entity =>
        {
            entity.HasKey(e => e.CustId).HasName("PK__Customer__A1B71F9093FD5D6C");

            entity.Property(e => e.CustId)
                .ValueGeneratedNever()
                .HasColumnName("cust_id");
            entity.Property(e => e.AddressDate).HasColumnName("address_date");
            entity.Property(e => e.AmountCredited)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("amount_credited");
            entity.Property(e => e.CnaId).HasColumnName("cna_id");
            entity.Property(e => e.CustDesc1)
                .HasMaxLength(50)
                .HasColumnName("cust_desc1");
            entity.Property(e => e.CustDesc2)
                .HasMaxLength(50)
                .HasColumnName("cust_desc2");
            entity.Property(e => e.CustomerUuid)
                .HasMaxLength(50)
                .HasColumnName("customerUUID");
            entity.Property(e => e.InvAdress)
                .HasMaxLength(150)
                .HasColumnName("inv_adress");
            entity.Property(e => e.InvCity)
                .HasMaxLength(50)
                .HasColumnName("inv_city");
            entity.Property(e => e.InvZipcode)
                .HasMaxLength(20)
                .HasColumnName("inv_zipcode");
            entity.Property(e => e.LangId).HasColumnName("lang_id");
            entity.Property(e => e.PrevcuupdateReason).HasColumnName("prevcuupdate_reason");
            entity.Property(e => e.PurchaseCnt).HasColumnName("purchase_cnt");
            entity.Property(e => e.PurchaseFirst).HasColumnName("purchase_first");
            entity.Property(e => e.PurchaseLast).HasColumnName("purchase_last");
            entity.Property(e => e.PurchaseSum)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("purchase_sum");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
