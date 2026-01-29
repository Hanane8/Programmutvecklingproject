using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Viskanna.Customer.Controllers;
using Viskanna.Customer.Data;
using Viskanna.Customer.Models;
using System.Text.Json;
using Xunit;
using FluentAssertions;
using CustomerModel = Viskanna.Customer.Models.Customer;

namespace Viskanna.Customer.Tests;

public class CustomersControllerDbTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly CustomersController _controller;

    // Helper methods for validating error responses
    private static void AssertBadRequestWithMessage(BadRequestObjectResult result, string expectedMessage)
    {
        result.Should().NotBeNull("BadRequest result should not be null");
        result.Value.Should().NotBeNull("BadRequest payload should not be null");

        var json = JsonSerializer.Serialize(result.Value);
        var jsonDoc = JsonDocument.Parse(json);
        
        jsonDoc.RootElement.TryGetProperty("message", out var messageProperty)
            .Should().BeTrue("Error response should contain 'message' property");
        
        messageProperty.GetString().Should().Be(expectedMessage, "Error message should match expected value");
    }

    private static void AssertBadRequestContainsMessage(BadRequestObjectResult result, string expectedMessagePart)
    {
        result.Should().NotBeNull("BadRequest result should not be null");
        result.Value.Should().NotBeNull("BadRequest payload should not be null");

        var json = JsonSerializer.Serialize(result.Value);
        var jsonDoc = JsonDocument.Parse(json);
        
        jsonDoc.RootElement.TryGetProperty("message", out var messageProperty)
            .Should().BeTrue("Error response should contain 'message' property");
        
        messageProperty.GetString().Should().Contain(expectedMessagePart, 
            $"Error message should contain '{expectedMessagePart}'");
    }

    private static void AssertNotFoundWithMessage(NotFoundObjectResult result, int expectedId)
    {
        result.Should().NotBeNull("NotFound result should not be null");
        result.Value.Should().NotBeNull("NotFound payload should not be null");

        var json = JsonSerializer.Serialize(result.Value);
        var jsonDoc = JsonDocument.Parse(json);
        
        jsonDoc.RootElement.TryGetProperty("message", out var messageProperty)
            .Should().BeTrue("Error response should contain 'message' property");
        
        var message = messageProperty.GetString();
        message.Should().Contain(expectedId.ToString(), "Error message should contain the ID");
        message.Should().Contain("not found", "Error message should indicate item not found");
    }

    private static void AssertNotFoundWithMessageString(NotFoundObjectResult result, string expectedMessage)
    {
        result.Should().NotBeNull("NotFound result should not be null");
        result.Value.Should().NotBeNull("NotFound payload should not be null");

        // Handle both string and object responses
        if (result.Value is string stringValue)
        {
            stringValue.Should().Be(expectedMessage);
        }
        else
        {
            var json = JsonSerializer.Serialize(result.Value);
            var jsonDoc = JsonDocument.Parse(json);
            
            if (jsonDoc.RootElement.ValueKind == JsonValueKind.String)
            {
                jsonDoc.RootElement.GetString().Should().Be(expectedMessage);
            }
            else
            {
                jsonDoc.RootElement.TryGetProperty("message", out var messageProperty)
                    .Should().BeTrue("Error response should contain 'message' property");
                messageProperty.GetString().Should().Be(expectedMessage);
            }
        }
    }

    public CustomersControllerDbTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _controller = new CustomersController(_context);
    }

    [Fact]
    public async Task GetAll_ShouldReturnAllCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 1, CustDesc1 = "Customer 1" },
            new CustomerModel { CustId = 2, CustDesc1 = "Customer 2" }
        };

        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        returnedCustomers.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAll_EmptyDatabase_ShouldReturnEmptyList()
    {
        // Arrange - empty database

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        returnedCustomers.Should().BeEmpty();
    }

    [Fact]
    public async Task GetById_ExistingCustomer_ShouldReturnCustomer()
    {
        // Arrange
        var customer = new CustomerModel { CustId = 100, CustDesc1 = "Test Customer" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.GetById(100);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomer = okResult.Value.Should().BeAssignableTo<CustomerModel>().Subject;
        returnedCustomer.CustId.Should().Be(100);
        returnedCustomer.CustDesc1.Should().Be("Test Customer");
    }

    [Fact]
    public async Task GetById_NonExistentCustomer_ShouldReturnNotFound()
    {
        // Arrange
        int nonExistentId = 9999;

        // Act
        var result = await _controller.GetById(nonExistentId);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        AssertNotFoundWithMessage(notFoundResult, nonExistentId);
    }

    [Fact]
    public async Task Create_ShouldAddCustomerToDatabase()
    {
        // Arrange
        var newCustomer = new CustomerModel
        {
            CustId = 200,
            CustDesc1 = "New Customer",
            InvCity = "Stockholm"
        };

        // Act
        var result = await _controller.Create(newCustomer);

        // Assert
        result.Result.Should().BeOfType<CreatedAtActionResult>();
        var createdResult = result.Result as CreatedAtActionResult;
        var createdCustomer = createdResult!.Value.Should().BeAssignableTo<CustomerModel>().Subject;
        createdCustomer.CustId.Should().Be(200);

        // Verify in database
        var dbCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 200);
        dbCustomer.Should().NotBeNull();
        dbCustomer!.CustDesc1.Should().Be("New Customer");
    }

    [Fact]
    public async Task Update_ExistingCustomer_ShouldModifyCustomer()
    {
        // Arrange
        var customer = new CustomerModel { CustId = 300, CustDesc1 = "Original" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        
        // Detach the entity to simulate a detached entity scenario (like from HTTP request)
        _context.Entry(customer).State = EntityState.Detached;

        var updatedCustomer = new CustomerModel { CustId = 300, CustDesc1 = "Updated" };

        // Act
        var result = await _controller.Update(300, updatedCustomer);

        // Assert
        result.Should().BeOfType<NoContentResult>();

        // Verify in database
        var dbCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 300);
        dbCustomer.Should().NotBeNull();
        dbCustomer!.CustDesc1.Should().Be("Updated");
    }

    [Fact]
    public async Task Update_IdMismatch_ShouldReturnBadRequest()
    {
        // Arrange
        var customer = new CustomerModel { CustId = 400, CustDesc1 = "Original" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        var updatedCustomer = new CustomerModel { CustId = 401, CustDesc1 = "Updated" };

        // Act
        var result = await _controller.Update(400, updatedCustomer);

        // Assert
        var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
        AssertBadRequestWithMessage(badRequestResult, "ID mismatch");
    }

    [Fact]
    public async Task Delete_ExistingCustomer_ShouldRemoveCustomer()
    {
        // Arrange
        var customer = new CustomerModel { CustId = 500, CustDesc1 = "To Delete" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.Delete(500);

        // Assert
        result.Should().BeOfType<NoContentResult>();

        // Verify removed from database
        var dbCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 500);
        dbCustomer.Should().BeNull();
    }

    [Fact]
    public async Task Delete_NonExistentCustomer_ShouldReturnNotFound()
    {
        // Arrange
        int nonExistentId = 9999;

        // Act
        var result = await _controller.Delete(nonExistentId);

        // Assert
        var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
        AssertNotFoundWithMessage(notFoundResult, nonExistentId);
    }

    [Fact]
    public async Task SearchAndChunk_ByCustId_ShouldReturnMatchingCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 1001, CustDesc1 = "Customer 1" },
            new CustomerModel { CustId = 1002, CustDesc1 = "Customer 2" },
            new CustomerModel { CustId = 1003, CustDesc1 = "Customer 3" }
        };
        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.SearchAndChunk(attribute: "custid", searchText: "1001", page: 0);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        returnedCustomers.Should().HaveCount(1);
        returnedCustomers.First().CustId.Should().Be(1001);
    }

    [Fact]
    public async Task SearchAndChunk_ByCustDesc1_ShouldReturnMatchingCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 2001, CustDesc1 = "Alpha Company" },
            new CustomerModel { CustId = 2002, CustDesc1 = "Beta Company" },
            new CustomerModel { CustId = 2003, CustDesc1 = "Alpha Beta Inc" }
        };
        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.SearchAndChunk(attribute: "cust_desc1", searchText: "Alpha", page: 0);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        returnedCustomers.Should().HaveCount(2);
        returnedCustomers.Should().Contain(c => c.CustId == 2001);
        returnedCustomers.Should().Contain(c => c.CustId == 2003);
    }

    [Fact]
    public async Task SearchAndChunk_ByCity_ShouldReturnMatchingCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 3001, InvCity = "Stockholm" },
            new CustomerModel { CustId = 3002, InvCity = "Göteborg" },
            new CustomerModel { CustId = 3003, InvCity = "Stockholm" }
        };
        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.SearchAndChunk(attribute: "inv_city", searchText: "Stockholm", page: 0);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        returnedCustomers.Should().HaveCount(2);
    }

    [Fact]
    public async Task SearchAndChunk_NegativePage_ShouldReturnBadRequest()
    {
        // Arrange - empty database

        // Act
        var result = await _controller.SearchAndChunk(attribute: "custid", searchText: "", page: -1);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        AssertBadRequestWithMessage(badRequestResult, "Page number cannot be negative.");
    }

    [Fact]
    public async Task SearchAndChunk_InvalidCustId_ShouldReturnBadRequest()
    {
        // Arrange - empty database

        // Act
        var result = await _controller.SearchAndChunk(attribute: "custid", searchText: "not-a-number", page: 0);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        AssertBadRequestWithMessage(badRequestResult, "Invalid ID format. CustId must be a number.");
    }

    [Fact]
    public async Task SearchAndChunk_UnsupportedAttribute_ShouldReturnBadRequest()
    {
        // Arrange
        string invalidAttribute = "invalid_attribute";

        // Act
        var result = await _controller.SearchAndChunk(attribute: invalidAttribute, searchText: "test", page: 0);

        // Assert
        var badRequestResult = result.Result.Should().BeOfType<BadRequestObjectResult>().Subject;
        AssertBadRequestContainsMessage(badRequestResult, "Unsupported search attribute");
        AssertBadRequestContainsMessage(badRequestResult, invalidAttribute);
    }

    [Fact]
    public async Task SearchAndChunk_Pagination_ShouldReturnLimitedResults()
    {
        // Arrange
        var customers = new List<CustomerModel>();
        for (int i = 1; i <= 60; i++)
        {
            customers.Add(new CustomerModel { CustId = 4000 + i, CustDesc1 = $"Customer {i}" });
        }
        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var result = await _controller.SearchAndChunk(attribute: "custid", searchText: "", page: 0);

        // Assert
        var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
        var returnedCustomers = okResult.Value.Should().BeAssignableTo<IEnumerable<CustomerModel>>().Subject;
        // Should return limit + 1 to check for next page (51 items)
        returnedCustomers.Should().HaveCount(51);
    }

    [Fact]
    public async Task SearchAndChunk_PageBeyondResults_ShouldReturnNotFound()
    {
        // Arrange - Only 5 customers in database
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 5001, CustDesc1 = "Customer 1" },
            new CustomerModel { CustId = 5002, CustDesc1 = "Customer 2" },
            new CustomerModel { CustId = 5003, CustDesc1 = "Customer 3" },
            new CustomerModel { CustId = 5004, CustDesc1 = "Customer 4" },
            new CustomerModel { CustId = 5005, CustDesc1 = "Customer 5" }
        };
        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act - Request page 1 (which would be beyond the 5 customers)
        var result = await _controller.SearchAndChunk(attribute: "custid", searchText: "", page: 1);

        // Assert
        var notFoundResult = result.Result.Should().BeOfType<NotFoundObjectResult>().Subject;
        AssertNotFoundWithMessageString(notFoundResult, 
            "No customers found for the specified page/offset, potentially due to end of results.");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

