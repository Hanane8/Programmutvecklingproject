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
public class GatewayOllamaControllerTests
{
    private OllamaEmbedRequest _embedRequest;
    private string _embedRequestJSON;
    private OllamaChatRequest _chatRequest;
    private string _chatRequestJSON;
    private Mock<IHttpClientFactory> _mockHttpClientFactory;
    private Mock<ILogger<OllamaServiceClient>> _mockClientLogger;
    private Mock<ILogger<GatewayOllamaController>> _mockControllerLogger;
    private GatewayOllamaController _ollamaController;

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

        // Sample Data
        _embedRequest = new OllamaEmbedRequest() { Input = new List<string>(["Some data", "Some other data"]), Model = "Llama"};

        OllamaChatMessage message = new OllamaChatMessage() { Content="Hello!", Role="user"};
        _chatRequest = new OllamaChatRequest() { Messages=new List<OllamaChatMessage>([message]), Model="gpt-oss:latest", Stream = false};
        
        // Serialize sample data into JSON
        _embedRequestJSON = JsonSerializer.Serialize(_embedRequest);
        _chatRequestJSON = JsonSerializer.Serialize(_chatRequest);

        // Sample HTTP requests/responses
        var getModelsRequest = new HttpRequestMessage(HttpMethod.Get, $"http://0.0.0.0:{gatewayPort}/api/ollama/models");
        var getModelsResponse = new HttpResponseMessage() {StatusCode= HttpStatusCode.OK};
        var postEmbedRequest = new HttpRequestMessage(HttpMethod.Post, $"http://0.0.0.0:{gatewayPort}/api/ollama/embed");
        postEmbedRequest.Content = new StringContent(_embedRequestJSON);
        var postEmbedResponse = new HttpResponseMessage() {StatusCode= HttpStatusCode.OK};
        var postChatRequest = new HttpRequestMessage(HttpMethod.Post, $"http://0.0.0.0:{gatewayPort}/api/ollama/chat");
        postChatRequest.Content = new StringContent(_chatRequestJSON);
        var postChatResponse = new HttpResponseMessage() {StatusCode= HttpStatusCode.OK};

        // Mock HttpMessageHandler (for async requests)
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        // Mock ListModels Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                req.Method == getModelsRequest.Method &&
                req.RequestUri == getModelsRequest.RequestUri &&
                req.Content == getModelsRequest.Content
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(getModelsResponse);

        // Mock Chat(OllamaChatRequest request) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                req.Method == postChatRequest.Method &&
                req.RequestUri == postChatRequest.RequestUri &&
                req.Content != null 
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(postChatResponse);

        // Mock Embed(OllamaEmbedRequest request) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                req.Method == postEmbedRequest.Method &&
                req.RequestUri == postEmbedRequest.RequestUri &&
                req.Content != null
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(postEmbedResponse);

        // Mock HTTPClient
        var mockHttpClient = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://localhost:5001")
        };

        // Mock HTTPClientFactory
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockHttpClientFactory
            .Setup(factory => factory.CreateClient("OllamaClient"))
            .Returns(mockHttpClient);

        // Mock client logger
        _mockClientLogger = new Mock<ILogger<OllamaServiceClient>>();
        _mockClientLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));

        // Mock OllamaClient
        var mockOllamaClient = new OllamaServiceClient(_mockHttpClientFactory.Object, _mockClientLogger.Object);

        // Mock Controller Logger
        _mockControllerLogger = new Mock<ILogger<GatewayOllamaController>>();
        _mockControllerLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));

        // Subject Under Test (SUT)
        _ollamaController = new GatewayOllamaController(mockOllamaClient, _mockControllerLogger.Object);
    }

    // TODO: Get reference of Ollama models. 
    // Because there is no direct reference to what models are used in this project, 
    // there is nothing to arrange, especially if there is no expected results to assert with the actual result.
    [TestMethod]
    public async Task GetListOfModels_ForListingModels_ShouldReturnModels()
    {
        // Arrange

        // Act
        IActionResult result = await _ollamaController.ListModels();

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);
    }

    [TestMethod]
    public async Task SendEmbed_ForSendingEmbedVideos_ShouldReturnResponse()
    {
        // Arrange
        OllamaEmbedRequest request = new OllamaEmbedRequest() { Input = new List<string>(["Some data", "Some other data"]), Model = "Llama"};

        // Act
        IActionResult result = await _ollamaController.Embed(request);

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);
    }

    [TestMethod]
    public async Task SendChat_ForSendingTextChat_ShouldReturnResponse()
    {
        // Arrange
        OllamaChatRequest request = _chatRequest;

        // Act
        IActionResult result = await _ollamaController.Chat(request);

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);
    }
}