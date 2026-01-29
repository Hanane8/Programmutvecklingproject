using Microsoft.EntityFrameworkCore;
using Viskanna.Customer.Data;
using Viskanna.Customer.Models;
using Xunit;
using FluentAssertions;
using CustomerModel = Viskanna.Customer.Models.Customer;

namespace Viskanna.Customer.Tests;

public class AppDbContextTests : IDisposable
{
    private readonly AppDbContext _context;

    public AppDbContextTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
    }

    [Fact]
    public async Task Customers_DbSet_ShouldBeInitialized()
    {
        // Arrange & Act
        var customers = _context.Customers;

        // Assert
        customers.Should().NotBeNull();
        var count = await customers.CountAsync();
        count.Should().Be(0);
    }

    [Fact]
    public async Task AddCustomer_ShouldSaveToDatabase()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 1,
            CustDesc1 = "Test Customer",
            CustDesc2 = "Description 2",
            InvAdress = "Test Street 123",
            InvZipcode = "12345",
            InvCity = "Test City",
            LangId = 1
        };

        // Act
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Assert
        var savedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 1);
        savedCustomer.Should().NotBeNull();
        savedCustomer!.CustDesc1.Should().Be("Test Customer");
        savedCustomer.InvCity.Should().Be("Test City");
    }

    [Fact]
    public async Task GetCustomerById_ShouldReturnCorrectCustomer()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 100,
            CustDesc1 = "Customer 100",
            InvCity = "Stockholm"
        };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var retrievedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 100);

        // Assert
        retrievedCustomer.Should().NotBeNull();
        retrievedCustomer!.CustId.Should().Be(100);
        retrievedCustomer.CustDesc1.Should().Be("Customer 100");
    }

    [Fact]
    public async Task UpdateCustomer_ShouldModifyExistingCustomer()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 200,
            CustDesc1 = "Original Name",
            InvCity = "Original City"
        };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        customer.CustDesc1 = "Updated Name";
        customer.InvCity = "Updated City";
        _context.Entry(customer).State = EntityState.Modified;
        await _context.SaveChangesAsync();

        // Assert
        var updatedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 200);
        updatedCustomer.Should().NotBeNull();
        updatedCustomer!.CustDesc1.Should().Be("Updated Name");
        updatedCustomer.InvCity.Should().Be("Updated City");
    }

    [Fact]
    public async Task DeleteCustomer_ShouldRemoveFromDatabase()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 300,
            CustDesc1 = "To Be Deleted"
        };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        // Assert
        var deletedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 300);
        deletedCustomer.Should().BeNull();
    }

    [Fact]
    public async Task GetAllCustomers_ShouldReturnAllCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 401, CustDesc1 = "Customer 1" },
            new CustomerModel { CustId = 402, CustDesc1 = "Customer 2" },
            new CustomerModel { CustId = 403, CustDesc1 = "Customer 3" }
        };

        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var allCustomers = await _context.Customers.ToListAsync();

        // Assert
        allCustomers.Should().HaveCount(3);
        allCustomers.Should().Contain(c => c.CustId == 401);
        allCustomers.Should().Contain(c => c.CustId == 402);
        allCustomers.Should().Contain(c => c.CustId == 403);
    }

    [Fact]
    public async Task SearchCustomersByCustDesc1_ShouldReturnMatchingCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 501, CustDesc1 = "Alpha Customer" },
            new CustomerModel { CustId = 502, CustDesc1 = "Beta Customer" },
            new CustomerModel { CustId = 503, CustDesc1 = "Alpha Beta" }
        };

        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var searchResults = await _context.Customers
            .Where(c => c.CustDesc1 != null && c.CustDesc1.Contains("Alpha"))
            .ToListAsync();

        // Assert
        searchResults.Should().HaveCount(2);
        searchResults.Should().Contain(c => c.CustId == 501);
        searchResults.Should().Contain(c => c.CustId == 503);
    }

    [Fact]
    public async Task SearchCustomersByCity_ShouldReturnMatchingCustomers()
    {
        // Arrange
        var customers = new List<CustomerModel>
        {
            new CustomerModel { CustId = 601, InvCity = "Stockholm" },
            new CustomerModel { CustId = 602, InvCity = "Göteborg" },
            new CustomerModel { CustId = 603, InvCity = "Stockholm" }
        };

        _context.Customers.AddRange(customers);
        await _context.SaveChangesAsync();

        // Act
        var stockholmCustomers = await _context.Customers
            .Where(c => c.InvCity == "Stockholm")
            .ToListAsync();

        // Assert
        stockholmCustomers.Should().HaveCount(2);
        stockholmCustomers.Should().Contain(c => c.CustId == 601);
        stockholmCustomers.Should().Contain(c => c.CustId == 603);
    }

    [Fact]
    public async Task Customer_WithAllProperties_ShouldSaveCorrectly()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 700,
            CustDesc1 = "Full Customer",
            CustDesc2 = "Description 2",
            InvAdress = "Address 123",
            InvZipcode = "12345",
            InvCity = "City",
            AddressDate = new DateOnly(2024, 1, 1),
            LangId = 1,
            PurchaseFirst = new DateOnly(2024, 1, 15),
            PurchaseLast = new DateOnly(2024, 12, 31),
            PurchaseSum = 1000.50m,
            PurchaseCnt = 10,
            PrevcuupdateReason = 1,
            AmountCredited = 50.25m,
            CnaId = 1,
            CustomerUuid = "uuid-12345"
        };

        // Act
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Assert
        var savedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 700);
        savedCustomer.Should().NotBeNull();
        savedCustomer!.CustDesc1.Should().Be("Full Customer");
        savedCustomer.InvAdress.Should().Be("Address 123");
        savedCustomer.PurchaseSum.Should().Be(1000.50m);
        savedCustomer.PurchaseCnt.Should().Be(10);
        savedCustomer.CustomerUuid.Should().Be("uuid-12345");
    }

    [Fact]
    public async Task Customer_WithNullableProperties_ShouldHandleNulls()
    {
        // Arrange
        var customer = new CustomerModel
        {
            CustId = 800
            // All other properties are null
        };

        // Act
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Assert
        var savedCustomer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 800);
        savedCustomer.Should().NotBeNull();
        savedCustomer!.CustDesc1.Should().BeNull();
        savedCustomer.InvCity.Should().BeNull();
        savedCustomer.PurchaseSum.Should().BeNull();
    }

    [Fact]
    public async Task GetCustomerById_NonExistent_ShouldReturnNull()
    {
        // Arrange - empty database

        // Act
        var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == 9999);

        // Assert
        customer.Should().BeNull();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnTrue_WhenCustomerExists()
    {
        // Arrange
        var customer = new CustomerModel { CustId = 900, CustDesc1 = "Test" };
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();

        // Act
        var exists = await _context.Customers.AnyAsync(c => c.CustId == 900);

        // Assert
        exists.Should().BeTrue();
    }

    [Fact]
    public async Task AnyAsync_ShouldReturnFalse_WhenCustomerDoesNotExist()
    {
        // Arrange - empty database

        // Act
        var exists = await _context.Customers.AnyAsync(c => c.CustId == 9999);

        // Assert
        exists.Should().BeFalse();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

