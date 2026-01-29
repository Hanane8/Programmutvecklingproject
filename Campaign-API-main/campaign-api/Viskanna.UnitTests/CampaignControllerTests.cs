using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViskAnna.Campaign.Controllers;
using ViskAnna.Campaign.Models;
using ViskAnna.Campaign.Data;
using Xunit;

public class CampaignControllerTests
{
    private AppDbContext GetDbContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .EnableSensitiveDataLogging()
            .Options;

        var context = new AppDbContext(options);

        context.Database.EnsureCreated();

        context.Campaigns.Add(CreateValidCampaign(1));

        context.SaveChanges();
        return context;
    }

    private AppDbContext GetRealDbContext()
    {
        // Replace this with your actual connection string
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer("Server=172.31.31.204,15433;Database=WebappDb_group2_Dev;User Id=group2;Password=gr0up2!Webapp#2025;TrustServerCertificate=True;")
            .Options;

        return new AppDbContext(options);
    }

    //function to add custom campaign
    private static Campaign CreateValidCampaign(int id)
    {
        return new Campaign
        {
            CampId = id,
            CampName = "Test Campaign",
            CampName2 = "Test Campaign 2",
            CampDesc = "Test Desc",
            CampCode = "TEST",

            AddressSource = "TEST",
            CatDesc = "TEST",
            Collection1 = "TEST",
            PublisherCode = "TEST",

            StampId = "UNITTEST",
            StampFunc = "CREATE",
            StampDat = DateTime.UtcNow,
            StampIdCr = "UNITTEST",
            StampFuncCr = "CREATE",
            StampDatCr = DateTime.UtcNow,

            Startdate = DateTime.UtcNow,
            Enddate = DateTime.UtcNow.AddDays(10),

            ActiveFlg = 1,
            CompId = 1,
            LastModified = DateTime.UtcNow
        };
    }

    private CampaignController CreateControllerWithData(int count)
    {
        var context = GetDbContext();
        ClearCampaigns(context);
        for (int i = 1; i <= count; i++)
        {
            context.Campaigns.Add(CreateValidCampaign(i));
        }

        context.SaveChanges();
        return new CampaignController(context);
    }

    private void ClearCampaigns(AppDbContext context)
    {
        context.Campaigns.RemoveRange(context.Campaigns);
        context.SaveChanges();
    }


    [Fact]
    public async Task GetCampaigns_Test()
    {

        var controller = CreateControllerWithData(3);

        var result = await controller.GetCampaigns();

        var ok = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsAssignableFrom<IEnumerable<object>>(ok.Value);
        Assert.Equal(3, data.Count());
    }

    [Fact]
    public async Task GetCampaignsPaged_Test()
    {

        var context = GetDbContext();
        var controller = CreateControllerWithData(50);
        var result = await controller.GetCampaignsPaged(1, 10);
        //test
        var okResult = Assert.IsType<OkObjectResult>(result);
        var campaigns = Assert.IsAssignableFrom<IEnumerable<object>>(okResult.Value);
        Assert.NotEmpty(campaigns);
    }

    [Fact]
    public async Task GetCampaignsPaged_CorrectPageTest()
    {
        var controller = CreateControllerWithData(10);

        var result = await controller.GetCampaignsPaged(2, 3);

        var ok = Assert.IsType<OkObjectResult>(result);
        var data = Assert.IsAssignableFrom<IEnumerable<CampaignDTO>>(ok.Value);

        Assert.Equal(3, data.Count());
        Assert.Equal("Test Campaign", data.First().CampName);
    }

    [Fact]
    public async Task GetCampaignById_ReturnsCampaign_WhenExists()
    {
        var controller = CreateControllerWithData(1);

        var result = await controller.GetCampaignById(1);

        var ok = Assert.IsType<OkObjectResult>(result);
        var dto = Assert.IsType<CampaignDTO>(ok.Value);
        Assert.Equal(1, dto.CampId);
    }

    [Fact]
    public async Task CreateCampaign_ReturnsValidTest()
    {
        var context = GetDbContext();
        ClearCampaigns(context);
        var controller = new CampaignController(context);

        var dto = new CampaignDTO
        {
            CampName = "New Campaign",
            CampDesc = "Desc",
            CampCode = "NEW",
            Startdate = DateTime.UtcNow,
            Enddate = DateTime.UtcNow.AddDays(10)
        };

        var result = await controller.CreateCampaign(dto);

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(1, context.Campaigns.Count());
    }

    [Fact]
    public async Task UpdateCampaign_SuccessfulTest()
    {
        var controller = CreateControllerWithData(1);

        var dto = new CampaignDTO
        {
            CampId = 1,
            CampName = "Updated",
            CampDesc = "Updated Desc",
            CampCode = "UPD",
            Startdate = DateTime.UtcNow,
            Enddate = DateTime.UtcNow.AddDays(3)
        };

        var result = await controller.UpdateCampaign(1, dto);

        Assert.IsType<NoContentResult>(result);
    }

     [Fact]
    public async Task CampaignTable_HasData()
    {
        using var context = GetRealDbContext();

        var count = await context.Campaigns.CountAsync();

        Assert.True(count > 0, "Campaign table has no data in the database!");
    }

     [Fact]
    public async Task GetFirstCampaignName_ReturnsCampName()
    {
        using var context = GetRealDbContext();
        var firstCampaign = await context.Campaigns.FirstOrDefaultAsync();

        Assert.NotNull(firstCampaign); 
        Assert.False(string.IsNullOrEmpty(firstCampaign.CampName));

        Console.WriteLine($"First campaign name: {firstCampaign.CampName}");
    }
}