using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ViskAnna.Campaign.Models;

namespace ViskAnna.Campaign.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Models.Campaign> Campaigns { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
         if (!optionsBuilder.IsConfigured)
            {
              optionsBuilder.UseSqlServer("Server=172.31.31.204,15433;Database=WebappDb_group2_Dev;User Id=group2;Password=gr0up2!Webapp#2025;TrustServerCertificate=True;");   
            }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("Finnish_Swedish_CI_AS");

        modelBuilder.Entity<Models.Campaign>(entity =>
        {
            entity.HasKey(e => new { e.CompId, e.CampId }).HasName("pk_campaign");

            entity.ToTable("campaign");

            entity.HasIndex(e => new { e.CompId, e.CampName }, "s1_campaign").IsUnique();

            entity.Property(e => e.CompId).HasColumnName("comp_id");
            entity.Property(e => e.CampId).HasColumnName("camp_id");
            entity.Property(e => e.ActiveFlg).HasColumnName("active_flg");
            entity.Property(e => e.AddressSource)
                .HasMaxLength(200)
                .HasColumnName("address_source");
            entity.Property(e => e.BudCost)
                .HasColumnType("decimal(18, 3)")
                .HasColumnName("bud_cost");
            entity.Property(e => e.BudCostPc)
                .HasColumnType("decimal(15, 2)")
                .HasColumnName("bud_cost_pc");
            entity.Property(e => e.BudOrdvalue)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("bud_ordvalue");
            entity.Property(e => e.BudQtyOpt).HasColumnName("bud_qty_opt");
            entity.Property(e => e.BudQtyResp).HasColumnName("bud_qty_resp");
            entity.Property(e => e.CampCode)
                .HasMaxLength(100)
                .HasColumnName("camp_code");
            entity.Property(e => e.CampDesc)
                .HasMaxLength(2000)
                .IsUnicode(false)
                .HasColumnName("camp_desc");
            entity.Property(e => e.CampName)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("camp_name");
            entity.Property(e => e.CampName2)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("camp_name2");
            entity.Property(e => e.CampaignType).HasColumnName("campaign_type");
            entity.Property(e => e.CamptypeId).HasColumnName("camptype_id");
            entity.Property(e => e.Carriage).HasColumnName("carriage");
            entity.Property(e => e.CarriageFlg).HasColumnName("carriage_flg");
            entity.Property(e => e.CatDesc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("cat_desc");
            entity.Property(e => e.Charge).HasColumnName("charge");
            entity.Property(e => e.ChargeFlg).HasColumnName("charge_flg");
            entity.Property(e => e.ClubId).HasColumnName("club_id");
            entity.Property(e => e.ClubIdOrigin).HasColumnName("club_id_origin");
            entity.Property(e => e.ClubIdPrice).HasColumnName("club_id_price");
            entity.Property(e => e.Collection1)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("collection1");
            entity.Property(e => e.CountryId).HasColumnName("country_id");
            entity.Property(e => e.CreditprofileId).HasColumnName("creditprofile_id");
            entity.Property(e => e.CustRecruiterBonusType).HasColumnName("cust_recruiter_bonus_type");
            entity.Property(e => e.DefaultFlg).HasColumnName("default_flg");
            entity.Property(e => e.Enddate)
                .HasColumnType("datetime")
                .HasColumnName("enddate");
            entity.Property(e => e.EntryId).HasColumnName("entry_id");
            entity.Property(e => e.InternetFlg).HasColumnName("internet_flg");
            entity.Property(e => e.LastModified)
                .HasColumnType("datetime")
                .HasColumnName("lastModified");
            entity.Property(e => e.MediaId).HasColumnName("media_id");
            entity.Property(e => e.MtrlDate)
                .HasColumnType("datetime")
                .HasColumnName("mtrl_date");
            entity.Property(e => e.NoteId).HasColumnName("note_id");
            entity.Property(e => e.PageNo).HasColumnName("page_no");
            entity.Property(e => e.PageSetup).HasColumnName("page_setup");
            entity.Property(e => e.PrenId).HasColumnName("pren_id");
            entity.Property(e => e.PrentypeId).HasColumnName("prentype_id");
            entity.Property(e => e.PublisherCode)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("publisher_code");
            entity.Property(e => e.QtyDel).HasColumnName("qty_del");
            entity.Property(e => e.QtyResp).HasColumnName("qty_resp");
            entity.Property(e => e.ReducedPrice).HasColumnName("reducedPrice");
            entity.Property(e => e.ReducedPricePercentage)
                .HasColumnType("numeric(3, 2)")
                .HasColumnName("reducedPricePercentage");
            entity.Property(e => e.ReducedPriceTarget).HasColumnName("reducedPriceTarget");
            entity.Property(e => e.ReturnPostage)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("return_postage");
            entity.Property(e => e.ReturnPostageFlg).HasColumnName("return_postage_flg");
            entity.Property(e => e.RevBudQtyResp).HasColumnName("rev_bud_qty_resp");
            entity.Property(e => e.SellerIdTm).HasColumnName("seller_id_tm");
            entity.Property(e => e.SendDate)
                .HasColumnType("datetime")
                .HasColumnName("send_date");
            entity.Property(e => e.SendDatePlanned)
                .HasColumnType("datetime")
                .HasColumnName("send_date_planned");
            entity.Property(e => e.SendQty).HasColumnName("send_qty");
            entity.Property(e => e.StampDat)
                .HasColumnType("datetime")
                .HasColumnName("stamp_dat");
            entity.Property(e => e.StampDatCr)
                .HasColumnType("datetime")
                .HasColumnName("stamp_dat_cr");
            entity.Property(e => e.StampFunc)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("stamp_func");
            entity.Property(e => e.StampFuncCr)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("stamp_func_cr");
            entity.Property(e => e.StampId)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("stamp_id");
            entity.Property(e => e.StampIdCr)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("stamp_id_cr");
            entity.Property(e => e.Startdate)
                .HasColumnType("datetime")
                .HasColumnName("startdate");
            entity.Property(e => e.TestFlg).HasColumnName("test_flg");
            entity.Property(e => e.TmConfirmation).HasColumnName("tm_confirmation");
            entity.Property(e => e.TmType).HasColumnName("tm_type");
            entity.Property(e => e.ViewInOutorderFlg).HasColumnName("view_in_outorder_flg");
            entity.Property(e => e.XCatId).HasColumnName("x_cat_id");
            entity.Property(e => e.XCatalogueId).HasColumnName("x_catalogue_id");
            entity.Property(e => e.XCrossrecruitingAmountDelta)
                .HasColumnType("numeric(19, 2)")
                .HasColumnName("x_crossrecruiting_amount_delta");
            entity.Property(e => e.XExtraorder1Carriage)
                .HasColumnType("decimal(8, 2)")
                .HasColumnName("x_extraorder1_carriage");
            entity.Property(e => e.XExtraorder1CarriageFlg).HasColumnName("x_extraorder1_carriage_flg");
            entity.Property(e => e.XOldcustFlg).HasColumnName("x_oldcust_flg");
            entity.Property(e => e.XPrenIdRecruitment).HasColumnName("x_pren_id_recruitment");
            entity.Property(e => e.XPrice1)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_1");
            entity.Property(e => e.XPrice2)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_2");
            entity.Property(e => e.XPrice3)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_3");
            entity.Property(e => e.XPrice4)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_4");
            entity.Property(e => e.XPrice5)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_5");
            entity.Property(e => e.XPrice6)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_6");
            entity.Property(e => e.XPrice7)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_7");
            entity.Property(e => e.XPrice8)
                .HasColumnType("numeric(8, 2)")
                .HasColumnName("x_price_8");
            entity.Property(e => e.XPricesOkFlg).HasColumnName("x_prices_ok_flg");
            entity.Property(e => e.XRecruitmentFlg).HasColumnName("x_recruitment_flg");
            entity.Property(e => e.XSutregionId).HasColumnName("x_sutregion_id");
            entity.Property(e => e.XTmConfirmationFlg).HasColumnName("x_tm_confirmation_flg");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
