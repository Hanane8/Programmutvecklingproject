using Microsoft.AspNetCore.Mvc;
using ViskAnna.Campaign.Models;
using ViskAnna.Campaign.Mappings;
using ViskAnna.Campaign.Data;
using Microsoft.EntityFrameworkCore;
using CampaignModel = ViskAnna.Campaign.Models.Campaign;
using CampaignDto = ViskAnna.Campaign.Models.CampaignDTO;

namespace ViskAnna.Campaign.Controllers
{
    [ApiController]
    [Route("api/campaign")]
    public class CampaignController : ControllerBase
    {
            private readonly AppDbContext _context; 
          public CampaignController(AppDbContext context)
    {
        _context = context;
    }
    //get all campaigns
       [HttpGet]
        public async Task<IActionResult> GetCampaigns()
        {
            var campaigns = await _context.Campaigns.ToListAsync();
            if (campaigns == null || !campaigns.Any())
            return NoContent();
        //convert to DTO
        var campaignDtos = campaigns.Select(c => c.ToDto()).ToList();
        return Ok(campaignDtos);
        }
    //get a chunk of campaigns
    [HttpGet("amount")]
        public async Task<IActionResult> GetCampaigns(int amount = 10)
        {
        if (amount <= 0)
            return BadRequest("Amount must be greater than 0.");

        var campaigns = await _context.Campaigns
            .Take(amount)
            .ToListAsync();

        //convert to DTO
        var campaignDtos = campaigns.Select(c => c.ToDto()).ToList();
        return Ok(campaignDtos);
        }

    //get pages of campaigns
    [HttpGet("page")]
        public async Task<IActionResult> GetCampaignsPaged(
    [FromQuery] int pageNumber = 1,
    [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
        return BadRequest("Page number and page size must be greater than 0.");


        var totalCount = await _context.Campaigns.CountAsync();
        var campaigns = await _context.Campaigns
            .OrderBy(c => c.CampId)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        //convert to DTO
        var campaignDtos = campaigns.Select(c => c.ToDto()).ToList();

        return Ok(campaignDtos);
        }


    //get by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCampaignById(int id)
        {
            var campaign = await _context.Campaigns
                .FirstOrDefaultAsync(c => c.CampId == id);

            if (campaign == null)
            {
                return NotFound(new { message = $"Campaign with ID {id} not found" });
            }

            //convert to DTO
        var campaignDto = campaign.ToDto();
        return Ok(campaignDto);
        }

    //create Campaign
       [HttpPost]
        public async Task<IActionResult> CreateCampaign([FromBody] CampaignDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Map DTO to entity
            var sqlMinDate = new DateTime(1753, 1, 1);
            var now = DateTime.UtcNow;
           var campaign = new CampaignModel
            {
                CompId = 1,
                ActiveFlg = 1,

                CampName = dto.CampName,
                CampName2 = dto.CampName,
                CampDesc = dto.CampDesc,
                CampCode = dto.CampCode,

                Startdate = dto.Startdate < sqlMinDate ? sqlMinDate : dto.Startdate,
                Enddate   = dto.Enddate   < sqlMinDate ? sqlMinDate : dto.Enddate,
                SendDate = sqlMinDate,
                SendDatePlanned = sqlMinDate,
                MtrlDate = sqlMinDate,

                StampDat = now,
                StampDatCr = now,
                LastModified = now,

                StampId = "API",
                StampFunc = "CREATE",
                StampIdCr = "API",
                StampFuncCr = "CREATE",

                AddressSource = "API",
                CatDesc = "DEFAULT",
                Collection1 = "DEFAULT",
                PublisherCode = "SYSTEM",

                ReducedPricePercentage = dto.ReducedPricePercentage,
                ReducedPrice = dto.ReducedPrice
            };

            _context.Campaigns.Add(campaign);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Campaign created successfully." });
        }

    //edit campaign
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCampaign(int id, [FromBody] CampaignDto dto)
        {
            if (id != dto.CampId)
                return BadRequest("ID in URL does not match ID in DTO.");

            var campaign = await _context.Campaigns.FirstOrDefaultAsync(c => c.CampId == id);

            if (campaign == null)
                return NotFound(new { message = $"Campaign with ID {id} not found." });

            // Mapping
            campaign.CampName = dto.CampName;
            campaign.Startdate = dto.Startdate;
            campaign.Enddate = dto.Enddate;
            campaign.CampDesc = dto.CampDesc;
            campaign.CampCode = dto.CampCode;
            campaign.ReducedPricePercentage = dto.ReducedPricePercentage;
            campaign.ReducedPrice = dto.ReducedPrice;
            campaign.LastModified = DateTime.UtcNow;

            // Save changes
            await _context.SaveChangesAsync();
            return NoContent();
        }
}
}