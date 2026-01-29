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
public sealed class CustomersControllerTests
{
    private List<CustomerModel> _customers;
    private string _customers_json;
    private CustomerModel _customer5;
    private string _customer5_json;
    private CustomerModel _customer5Updated;
    private string _customer5Updated_json;
    private CustomerModel _customer29;
    private string _customer29_json;
    private Mock<IHttpClientFactory> _mockHttpClientFactory;
    private Mock<ILogger<CustomersServiceClient>> _mockClientLogger;
    private Mock<ILogger<CustomersController>> _mockControllerLogger;
    private CustomersController _customersController;
    
    [TestInitialize()]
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

        // Sample data
        _customers = new List<CustomerModel>()
        {
            new CustomerModel() {CustId = 29, CustDesc1 = "Abrahamsson", CustDesc2 = "Arvid", CustomerUuid = "8ADE8BC4-CA6A-468E-9BC0-6B8DFE742AED"},
            new CustomerModel() {CustId = 32, CustDesc1 = "Sabo", CustDesc2 = "Birgit", CustomerUuid = "27135713-0BC7-46D5-9C2A-155633B96C28"}
        };

        // Sample data that is not inside database
        _customer5 = new CustomerModel() {CustId = 5, CustDesc1 = "Sara", CustDesc2="Desc", CustomerUuid="7c073c74-a9a0-4914-bc97-4b0ca617104f"};
        _customer5Updated = _customer5;
        _customer5Updated.CustDesc1 = "Sama";

        // Sample data that is inside database
        _customer29 = _customers[0];
        int Id29 = _customer29.CustId;
        int Id5 = _customer5.CustId;

        // Sample data for search and chunk
        string attributeInput = "CustDesc1";
        string? searchTextInput = _customer29.CustDesc1;
        int page = 0;

        // Serialize sample data into JSON
        _customers_json = JsonSerializer.Serialize(_customers);
        _customer29_json = JsonSerializer.Serialize(_customer29);
        _customer5_json = JsonSerializer.Serialize(_customer5);
        _customer5Updated_json = JsonSerializer.Serialize(_customer5Updated);

        // Sample HTTP requests/responses
        var getCustomersRequest = new HttpRequestMessage(HttpMethod.Get, $"http://0.0.0.0:{gatewayPort}/api/Customers");
        var getCustomersResponse = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK, Content = new StringContent(_customers_json)};
        var getCustomerBySearchAndChunkRequest = new HttpRequestMessage(HttpMethod.Get, $"http://0.0.0.0:{gatewayPort}/api/Customers/searchAndChunk?attribute={attributeInput}&searchText={searchTextInput}&page={page}");
        var getCustomerBySearchAndChunkResponse = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK, Content= new StringContent(_customer29_json)};
        var getCustomer29Request = new HttpRequestMessage(HttpMethod.Get, $"http://0.0.0.0:{gatewayPort}/api/Customers/{Id29}");
        var getCustomer29Response = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK, Content = new StringContent(_customer29_json)};
        var postCustomer5Request = new HttpRequestMessage(HttpMethod.Post, $"http://0.0.0.0:{gatewayPort}/api/Customers");
        postCustomer5Request.Content = new StringContent(_customer5_json);
        var postCustomer5Response = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK, Content = new StringContent(_customer5_json)};
        var putCustomer5Request = new HttpRequestMessage(HttpMethod.Put, $"http://0.0.0.0:{gatewayPort}/api/Customers{Id5}");
        putCustomer5Request.Content = new StringContent(_customer5Updated_json);
        var putCustomer5Response = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK, Content = new StringContent(_customer5Updated_json)};
        var deleteCustomer5Request = new HttpRequestMessage(HttpMethod.Delete, $"http://0.0.0.0:{gatewayPort}/api/Customers{Id5}");
        var deleteCustomer5Response = new HttpResponseMessage() {StatusCode = HttpStatusCode.OK };

        // Mock HttpMessageHandler (for async requests)
        var mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        // Mock GetCustomers Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req => 
                req.Method == getCustomersRequest.Method &&
                req.RequestUri == getCustomersRequest.RequestUri &&
                req.Content == getCustomersRequest.Content
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(getCustomersResponse);

        // Mock GetCustomersBySearchAndClunk(string? attribute, string? searchText, int page) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == getCustomerBySearchAndChunkRequest.Method &&
                req.RequestUri == getCustomerBySearchAndChunkRequest.RequestUri &&
                req.Content == getCustomerBySearchAndChunkRequest.Content
                ),
                ItExpr.IsAny<CancellationToken>()
            ).ReturnsAsync(getCustomerBySearchAndChunkResponse);
        
        // Mock GetCustomer(int id)
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == getCustomer29Request.Method &&
                    req.RequestUri == getCustomer29Request.RequestUri &&
                    req.Content == getCustomer29Request.Content
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(getCustomer29Response);
        
        // Mock CreateCustomer(object customer) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == postCustomer5Request.Method &&
                    req.RequestUri == postCustomer5Request.RequestUri &&
                    req.Content != null &&
                    req.Content.ReadAsStringAsync().Result.Contains(_customer5.CustId.ToString())
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(postCustomer5Response);
        
        // Mock UpdateCustomer(int id, object customer) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == putCustomer5Request.Method &&
                    req.RequestUri == putCustomer5Request.RequestUri &&
                    req.Content == putCustomer5Request.Content &&
                    req.Content.ReadAsStringAsync().Result.Contains(_customer5Updated.CustId.ToString())
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(putCustomer5Response);
        
        // Mock DeleteCustomer(int id) Request/Response
        mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>(
                "SendAsync",
                ItExpr.Is<HttpRequestMessage>(req =>
                    req.Method == deleteCustomer5Request.Method &&
                    req.RequestUri == deleteCustomer5Request.RequestUri &&
                    req.Content == deleteCustomer5Request.Content
                ),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(deleteCustomer5Response);
        
        // Mock HTTPClient
        var mockHttpClient = new HttpClient(mockHttpMessageHandler.Object)
        {
            BaseAddress = new Uri("http://customer:8080")
        };

        // Mock HTTPClientFactory
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockHttpClientFactory
            .Setup(factory => factory.CreateClient("CustomerClient"))
            .Returns(mockHttpClient);
        
        // Mock client logger
        _mockClientLogger = new Mock<ILogger<CustomersServiceClient>>();
        _mockClientLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));
        
        // Mock CustomerClient
        var mockCustomerClient = new CustomersServiceClient(_mockHttpClientFactory.Object, _mockClientLogger.Object);

        // Mock Controller Logger
        _mockControllerLogger = new Mock<ILogger<CustomersController>>();
        _mockControllerLogger.Setup(x => x.Log(
            It.IsAny<LogLevel>(),
            It.IsAny<EventId>(),
            It.IsAny<It.IsAnyType>(),
            It.IsAny<Exception>(),
            (Func<It.IsAnyType, Exception?, string>)It.IsAny<object>()
        ));

        // Subject Under Test (SUT)
        _customersController = new CustomersController(mockCustomerClient, _mockControllerLogger.Object);
    }

    [TestMethod]
    public async Task GetCustomers_ForExistingCustomers_ShouldReturnCustomers()
    {
        // Arrange
        List<CustomerModel> expected = _customers;

        // Act
        IActionResult result = await _customersController.GetAll();

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);

        List<CustomerModel> actual = (List<CustomerModel>)ok.Value!;
        actual.Count.Should().BeGreaterThan(expected.Count);
        for(int idx = 0; idx < expected.Count; idx++)
        {
            actual[idx].CustId.Should().Be(expected[idx].CustId);
            actual[idx].CustDesc1.Should().Be(expected[idx].CustDesc1);
            actual[idx].CustDesc2.Should().Be(expected[idx].CustDesc2);
            actual[idx].CustomerUuid.Should().Be(expected[idx].CustomerUuid);
        }
    }

    [TestMethod]
    public async Task GetCustomer_ForExistingId_ShouldReturnCustomer()
    {
        // Arrange
        int id = _customer29.CustId;
        CustomerModel expected = _customer29;

        // Act
        IActionResult result = await _customersController.GetById(id);

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);

        CustomerModel actual = (CustomerModel)ok.Value!;
        actual.CustId.Should().Be(expected.CustId);
        actual.CustDesc1.Should().Be(expected.CustDesc1);
        actual.CustDesc2.Should().Be(expected.CustDesc2);
        actual.CustomerUuid.Should().Be(expected.CustomerUuid);
    }

    [TestMethod]
    public async Task GetCustomerBySearchAndClunkViaAttribute_ForExistingCustomers_ShouldReturnCustomer()
    {
        // Arrange
        string attributeInput = "CustDesc1";
        string? searchTextInput = _customer29.CustDesc1;
        int page = 0;
        CustomerModel expected = _customer29;

        // Act
        IActionResult result = await _customersController.SearchAndChunk(attributeInput, searchTextInput, page);

        // Assert
    }

    [TestMethod]
    public async Task AddCustomer_ForNonExistingId_ShouldReturnNewlyCreatedCustomer()
    {
        // Arrange
        int id = _customer5.CustId;
        CustomerModel expected = _customer5;

        // Act
        IActionResult result = await _customersController.Create(expected);

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);

        HttpResponseMessage responseMessage = (HttpResponseMessage)ok.Value!;
        var responseContent = await responseMessage.Content.ReadAsStringAsync();
        CustomerModel? actual = JsonSerializer.Deserialize<CustomerModel>(responseContent);
        actual?.CustId.Should().Be(expected.CustId);
        actual?.CustDesc1.Should().Be(expected.CustDesc1);
        actual?.CustDesc2.Should().Be(expected.CustDesc2);
        actual?.CustomerUuid.Should().Be(expected.CustomerUuid);
    }

    [TestMethod]
    public async Task UpdateCustomer_ForExistingId_ShouldUpdateCustomer()
    {
        // Arrange
        int id = _customer5Updated.CustId;
        CustomerModel expected = _customer5Updated;

        // Act
        IActionResult result = await _customersController.Update(id, expected);

        // Assert
        OkObjectResult ok = (OkObjectResult)result;
        ok.StatusCode.Should().Be(200);

        HttpResponseMessage responseMessage = (HttpResponseMessage)ok.Value!;
        var responseContent = await responseMessage.Content.ReadAsStringAsync();
        CustomerModel? actual = JsonSerializer.Deserialize<CustomerModel>(responseContent);
        actual?.CustId.Should().Be(expected.CustId);
        actual?.CustDesc1.Should().Be(expected.CustDesc1);
        actual?.CustDesc2.Should().Be(expected.CustDesc2);
        actual?.CustomerUuid.Should().Be(expected.CustomerUuid);
    }

    [TestMethod]
    public async Task DeleteCustomer_ForExistingId_ShouldReturnDeletedCustomer()
    {
        // Arrange
        int id = _customer5.CustId;

        // Act
        IActionResult result = await _customersController.Delete(id);

        // Assert
        OkResult ok = (OkResult)result;
        ok.StatusCode.Should().Be(200);
    }
}
