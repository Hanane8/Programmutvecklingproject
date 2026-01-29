using CampaignModel = ViskAnna.Campaign.Models.Campaign;
using ViskAnna.Campaign.Models;

namespace ViskAnna.Campaign.Mappings
{
public static class CampaignMapper
{
    public static Models.CampaignDTO ToDto(this CampaignModel campaign)
    {
        return new Models.CampaignDTO
        {
            CampId = campaign.CampId,
            CampName = campaign.CampName,
            Startdate = campaign.Startdate,
            Enddate = campaign.Enddate,
            CampDesc = campaign.CampDesc,
            CampCode = campaign.CampCode,
            ReducedPricePercentage = campaign.ReducedPricePercentage,
            ReducedPrice = campaign.ReducedPrice
        };
    }
}
}