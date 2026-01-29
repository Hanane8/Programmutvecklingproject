namespace ViskAnna.Campaign.Models
{
    public class CampaignDTO
    {
    public int CampId { get; set; }

    public string CampName { get; set; } = null!;

    public DateTime Startdate { get; set; }

    public DateTime Enddate { get; set; }

    public string CampDesc { get; set; } = null!;

    public string CampCode { get; set; } = null!;

    public decimal? ReducedPricePercentage { get; set; }

    public double? ReducedPrice { get; set; }
    }
}