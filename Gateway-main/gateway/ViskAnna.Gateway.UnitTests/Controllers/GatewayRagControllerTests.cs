using Moq;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using ViskAnna.Gateway.Controllers;
using System.Net;
using Moq.Protected;
using ViskAnna.Gateway.Clients;
using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Models;
using System.Text.Json;

namespace ViskAnna.Gateway.UnitTests.Controllers;

[TestClass]
public class GatewayRagControllerTests
{
    private Mock<IHttpClientFactory> _mockHttpClientFactory;
    private Mock<ILogger<RagServiceClient>> _mockClientLogger;
    private Mock<ILogger<GatewayRagController>> _mockControllerLogger;
    private GatewayRagController _gatewayRagController;
    
    [TestInitialize]
    public void Initialize()
    {
        // Get Gateway Port by environment variable
        string? gatewayPortString = Environment.GetEnvironmentVariable("GATEWAY_PORT");
        int gatewayPort = 0;

        // Check if there is an environment variable named "gateway port"
        if(string.IsNullOrEmpty(gatewayPortString))
        {
            throw new Exception("There is no gateway port");
        }

        // Check if gateway port is valid.
        if(!int.TryParse(gatewayPortString, out gatewayPort))
        {
            throw new Exception("Not a valid gateway port");
        }

        // Sample HTTP requests/responses
        var getHealthRequest = new HttpRequestMessage(HttpMethod.Get, $"http://0.0.0.0:{gatewayPort}/api/rag/health");
        var getHealthResponse = new HttpResponseMessage () {StatusCode= HttpStatusCode.OK};

        // Mock HttpMessageHandler (for async requests)
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        // Mock Health Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                req.Method == getHealthRequest.Method &&
                req.RequestUri == getHealthRequest.RequestUri &&
                req.Content == getHealthRequest.Content
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(getHealthResponse);

        // Mock HTTPClient
        var mockHttpClient = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost:5002")
        };

        // Mock HTTPClientFactory
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockHttpClientFactory
            .Setup(factory => factory.CreateClient("RagClient"))
            .Returns(mockHttpClient);
        
        // Mock client logger
        _mockClientLogger = new Mock<ILogger<RagServiceClient>>();
        _mockClientLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));

        // Mock OllamaClient
        var mockRagClient = new RagServiceClient(_mockHttpClientFactory.Object, _mockClientLogger.Object);

        // Mock Controller Logger
        _mockControllerLogger = new Mock<ILogger<GatewayRagController>>();
        _mockControllerLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));

        // Subject Under Test (SUT)
        _gatewayRagController = new GatewayRagController(mockRagClient, _mockControllerLogger.Object);
    }

    [TestMethod]
    public async Task GetHealth_ForClientThatExists_ShouldReturnHealthy()
    {
        // Arrange
        Object statusResult = new {status = "healthy"};

        // Act
        IActionResult result = await _gatewayRagController.Health();

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);
        ok.Value.Should().Be(statusResult);
    }
}
