using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;

[Route("api/campaign")]
[ApiController]
public class CampaignController : ControllerBase
{
    private readonly CampaignServiceClient _campaign;

    public CampaignController(CampaignServiceClient campaign)
    {
        _campaign = campaign;
    }

    [HttpGet]
    public async Task<IActionResult> GetCampaigns()
    {
        var result = await _campaign.GetCampaignsAsync<object>();
        return Ok(result);
    }

    [HttpGet("amount")]
    public async Task<IActionResult> GetCampaignsAmount([FromQuery] int amount = 10)
    {
        var result = await _campaign.GetCampaignsAmountAsync<object>(amount);
        return Ok(result);
    }

    [HttpGet("page")]
    public async Task<IActionResult> GetCampaignsPaged(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _campaign.GetCampaignsPagedAsync<object>(pageNumber, pageSize);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCampaignById(int id)
    {
        var result = await _campaign.GetCampaignByIdAsync<object>(id);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCampaign([FromBody] object campaign)
    {
        var result = await _campaign.CreateCampaignAsync<object>(campaign);
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCampaign(int id, [FromBody] object campaign)
    {
        await _campaign.UpdateCampaignAsync(id, campaign);
        return NoContent();
    }
}

