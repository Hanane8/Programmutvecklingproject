using System;
using System.Collections.Generic;

namespace ViskAnna.Campaign.Models;

public partial class Campaign
{
    public short CompId { get; set; }

    public int CampId { get; set; }

    public string CampName { get; set; } = null!;

    public int CamptypeId { get; set; }

    public DateTime Startdate { get; set; }

    public DateTime Enddate { get; set; }

    public short ActiveFlg { get; set; }

    public int NoteId { get; set; }

    public string StampId { get; set; } = null!;

    public string StampFunc { get; set; } = null!;

    public DateTime StampDat { get; set; }

    public string StampIdCr { get; set; } = null!;

    public string StampFuncCr { get; set; } = null!;

    public DateTime StampDatCr { get; set; }

    public int CountryId { get; set; }

    public short DefaultFlg { get; set; }

    public string CampDesc { get; set; } = null!;

    public int SendQty { get; set; }

    public DateTime SendDate { get; set; }

    public short InternetFlg { get; set; }

    public int ClubIdPrice { get; set; }

    public string CampCode { get; set; } = null!;

    public int ClubId { get; set; }

    public int PrenId { get; set; }

    public string CatDesc { get; set; } = null!;

    public int BudQtyResp { get; set; }

    public decimal BudOrdvalue { get; set; }

    public decimal BudCost { get; set; }

    public decimal BudCostPc { get; set; }

    public short XOldcustFlg { get; set; }

    public short TestFlg { get; set; }

    public string Collection1 { get; set; } = null!;

    public int RevBudQtyResp { get; set; }

    public DateTime SendDatePlanned { get; set; }

    public int BudQtyOpt { get; set; }

    public int QtyResp { get; set; }

    public int QtyDel { get; set; }

    public int PageSetup { get; set; }

    public int PageNo { get; set; }

    public DateTime MtrlDate { get; set; }

    public int XCatalogueId { get; set; }

    public int XCatId { get; set; }

    public short ChargeFlg { get; set; }

    public double Charge { get; set; }

    public short CarriageFlg { get; set; }

    public double Carriage { get; set; }

    public string PublisherCode { get; set; } = null!;

    public short XExtraorder1CarriageFlg { get; set; }

    public decimal XExtraorder1Carriage { get; set; }

    public short ReturnPostageFlg { get; set; }

    public decimal ReturnPostage { get; set; }

    public short XTmConfirmationFlg { get; set; }

    public int SellerIdTm { get; set; }

    public short TmType { get; set; }

    public int ClubIdOrigin { get; set; }

    public int PrentypeId { get; set; }

    public decimal XPrice1 { get; set; }

    public decimal XPrice2 { get; set; }

    public decimal XPrice3 { get; set; }

    public decimal XPrice4 { get; set; }

    public decimal XPrice5 { get; set; }

    public decimal XPrice6 { get; set; }

    public decimal XPrice7 { get; set; }

    public decimal XPrice8 { get; set; }

    public string CampName2 { get; set; } = null!;

    public short XPricesOkFlg { get; set; }

    public int EntryId { get; set; }

    public short ViewInOutorderFlg { get; set; }

    public short XRecruitmentFlg { get; set; }

    public int XPrenIdRecruitment { get; set; }

    public int XSutregionId { get; set; }

    public string AddressSource { get; set; } = null!;

    public decimal XCrossrecruitingAmountDelta { get; set; }

    public short TmConfirmation { get; set; }

    public short CustRecruiterBonusType { get; set; }

    public int CreditprofileId { get; set; }

    public short CampaignType { get; set; }

    public decimal? ReducedPricePercentage { get; set; }

    public short ReducedPriceTarget { get; set; }

    public int MediaId { get; set; }

    public double? ReducedPrice { get; set; }

    public DateTime LastModified { get; set; }
}
