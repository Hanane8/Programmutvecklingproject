using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Moq.EntityFrameworkCore;
using ViskAnna.Order.Controllers;
using ViskAnna.Order.Data;
using Microsoft.AspNetCore.Mvc;
using FluentAssertions;
using ViskAnna.Order.Models;
using Microsoft.EntityFrameworkCore;
using ViskAnna.Order.DTOs;

namespace ViskAnna.Order.UnitTests;

[TestClass]
public class OrderControllerTests
{
    // Test data from 3152034 to 3152037
    private List<OutOrder> _outOrders;

    // Test data from OutOrder 3152034 - 3152037
    private List<OutOrderRow> _outOrderRows;
    private OutOrder _outOrder3152034;
    private Mock<AppDbContext> _dbContextMock;
    private OrderController _orderController;

    [TestInitialize]
    public void Initialize()
    {
        // Sample test data
        _outOrderRows = new List<OutOrderRow>()
        {
            new OutOrderRow
            {
                outorderrow = 1,
                outorder = 3152034,
                art_id = 2760,
                attr1_id = 0,
                qty = 1,
                price_exvat = 48,
                price_incvat = 60,
                discount = 0,
                camp_id = 0,
                Id = 14
            },
            new OutOrderRow
            {
                outorderrow = 2,
                outorder = 3152034,
                art_id = 2760,
                attr1_id = 0,
                qty = 1,
                price_exvat = 40,
                price_incvat = 50,
                discount = 0,
                camp_id = 0,
                Id = 15
            },
            new OutOrderRow
            {
                outorderrow = 3,
                outorder = 3152034,
                art_id = 2413,
                attr1_id = 0,
                qty = 1,
                price_exvat = 24,
                price_incvat = 30,
                discount = 0,
                camp_id = 0,
                Id = 16
            },
            new OutOrderRow
            {
                outorderrow = 1,
                outorder = 3152035,
                art_id = 2369,
                attr1_id = 0,
                qty = 1,
                price_exvat = 24,
                price_incvat = 30,
                discount = 0,
                camp_id = 0,
                Id = 17
            },
            new OutOrderRow
            {
                outorderrow = 2,
                outorder = 3152035,
                art_id = 1840,
                attr1_id = 0,
                qty = 1,
                price_exvat = 56,
                price_incvat = 70,
                discount = 0,
                camp_id = 0,
                Id = 18
            },
            new OutOrderRow
            {
                outorderrow = 3,
                outorder = 3152035,
                art_id = 1749,
                attr1_id = 0,
                qty = 1,
                price_exvat = 32,
                price_incvat = 40,
                discount = 0,
                camp_id = 0,
                Id = 19
            },
            new OutOrderRow
            {
                outorderrow = 4,
                outorder = 3152035,
                art_id = 2411,
                attr1_id = 0,
                qty = 1,
                price_exvat = 40,
                price_incvat = 50,
                discount = 0,
                camp_id = 0,
                Id = 20
            },
            new OutOrderRow
            {
                outorderrow = 5,
                outorder = 3152035,
                art_id = 2512,
                attr1_id = 0,
                qty = 1,
                price_exvat = 48,
                price_incvat = 60,
                discount = 0,
                camp_id = 0,
                Id = 21
            },
            new OutOrderRow
            {
                outorderrow = 1,
                outorder = 3152036,
                art_id = 383,
                attr1_id = 241,
                qty = 1,
                price_exvat = 79.2,
                price_incvat = 99,
                discount = 0,
                camp_id = 0,
                Id = 22
            },
            new OutOrderRow
            {
                outorderrow = 1,
                outorder = 3152037,
                art_id = 2917,
                attr1_id = 284,
                qty = 1,
                price_exvat = 48,
                price_incvat = 60,
                discount = 0,
                camp_id = 0,
                Id = 23
            },
            new OutOrderRow
            {
                outorderrow = 2,
                outorder = 3152037,
                art_id = 1631,
                attr1_id = 284,
                qty = 1,
                price_exvat = 48,
                price_incvat = 60,
                discount = 0,
                camp_id = 0,
                Id = 24
            }
            
            // Add more test order rows as needed  
        };

        _outOrders = new List<OutOrder>()
        {
            new OutOrder
            {
                outorder = 3152034,
                cust_id = 250275,
                del_country_id = 0,
                inv_city = "Tovik",
                inv_country_id = 0,
                orderdate = new DateTime(2024, 1, 1),
                min_del_date = new DateTime(2024, 1, 1, 0, 12, 28, 413),
                camp_id = 0,
                discount = 0,
                tot_value = 169,
                cust_desc1 = "Bjorge",
                cust_desc2 = "Else",
                bundle_id = 0,
            },
            new OutOrder
            {
                outorder = 3152035,
                cust_id = 1001311,
                del_city = "Nödinge",
                del_country_id = 11,
                inv_city = "Nödinge",
                inv_country_id = 11,
                orderdate = new DateTime(2024, 1, 1),
                min_del_date = new DateTime(2024, 1, 1, 0, 23, 22, 117),
                camp_id = 0,
                discount = 0,
                tot_value = 279,
                cust_desc1 = "Antonsson",
                cust_desc2 = "Beatrice",
                bundle_id = 0,
            },
            new OutOrder
            {
                outorder = 3152036,
                cust_id = 1001312,
                del_country_id = 0,
                inv_city = "Oslo",
                inv_country_id = 0,
                orderdate = new DateTime(2024, 1, 1),
                min_del_date = new DateTime(2024, 1, 1, 0, 23, 22, 117),
                camp_id = 0,
                discount = 0,
                tot_value = 128,
                cust_desc1 = "Bjorge",
                cust_desc2 = "Mette",
                bundle_id = 0,
            },
            new OutOrder
            {
                outorder = 3152037,
                cust_id = 1001313,
                del_city = "Mo I Rana",
                del_country_id = 0,
                inv_city = "Mo I Rana",
                inv_country_id = 0,
                orderdate = new DateTime(2024, 1, 1),
                min_del_date = new DateTime(2024, 1, 1, 0, 24, 21, 193),
                camp_id = 0,
                discount = 0,
                tot_value = 149,
                cust_desc1 = "Braaten",
                cust_desc2 = "Ragnhild",
                bundle_id = 0,
            }
            // Add more test orders as needed  
        };

        _outOrders.ForEach(o => o.OutOrderRows = _outOrderRows.Where(r => r.outorder == o.outorder).ToList());

        _outOrder3152034 = _outOrders.First(o => o.outorder == 3152034);
        int Id = _outOrder3152034.outorder;

        DbContextOptions<AppDbContext> options;
        
        DbContextOptionsBuilder<AppDbContext> optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlServer("Server=172.31.31.204,15433;Database=WebappDb_group2_Dev;User Id=group2;Password=gr0up2!Webapp#2025;TrustServerCertificate=True;");

        options = optionsBuilder.Options;

        _dbContextMock = new Mock<AppDbContext>(options);

        _dbContextMock.Setup(db => db.OutOrders).ReturnsDbSet(_outOrders);
        _dbContextMock.Setup(db => db.OutOrderRows).ReturnsDbSet(_outOrderRows);

        // Subject of Test (SUT)
        _orderController = new OrderController(_dbContextMock.Object);
    }

    [TestMethod]
    public async Task GetOrders_ForExistingOrders_ReturnsOrders()
    {
        // Arrange
        // (Setup your mock DbContext to return test data)
        List<OutOrderDto> expected = new List<OutOrderDto>();

        List<OutOrderRowDto> orderRowsDto = new List<OutOrderRowDto>();

        foreach(var row in _outOrderRows)
        {
            orderRowsDto.Add(new OutOrderRowDto
            {
                outorderrow = row.outorderrow,
                outorder = row.outorder,
                art_id = row.art_id,
                attr1_id = row.attr1_id,
                qty = row.qty,
                price_exvat = row.price_exvat,
                price_incvat = row.price_incvat,
                discount = row.discount,
                camp_id = row.camp_id
            });
        }

        foreach(var order in _outOrders)
        {
            expected.Add(new OutOrderDto
            {
                outorder = order.outorder,
                cust_id = order.cust_id,
                tot_value = order.tot_value,
                OutOrderRows = orderRowsDto.Where(r => r.outorder == order.outorder).ToList(),
                del_country_id = order.del_country_id,
                inv_city = order.inv_city,
                inv_country_id = order.inv_country_id,
                orderdate = order.orderdate,
                min_del_date = order.min_del_date,
                camp_id = order.camp_id,
                discount = order.discount,
                cust_desc1 = order.cust_desc1,
                cust_desc2 = order.cust_desc2,
                bundle_id = order.bundle_id
            });
        }

        // Act
        IActionResult result = await _orderController.GetOrders();

        // Assert

        // Verify correct status code
        OkObjectResult? okResult = (OkObjectResult)result;
        okResult.StatusCode.Should().Be(200);

        // Verify correct response and returned data
        List<OutOrderDto>? actual = okResult.Value as List<OutOrderDto>;
        actual.Should().NotBeNull();
        actual.Should().HaveCount(expected.Count);
        for(int i = 0; i < expected.Count; i++)
        {
            actual[i].outorder.Should().Be(expected[i].outorder);
            actual[i].cust_id.Should().Be(expected[i].cust_id);
            actual[i].tot_value.Should().Be(expected[i].tot_value);
            actual[i].OutOrderRows.Should().HaveCount(expected[i].OutOrderRows.Count);
        }
    }

    [TestMethod]
    public async Task GetOrder_ForNonExistingId_ReturnsNotFound()
    {
        // Arrange
        int nonExistingOrderId = 9999;
        // (Setup your mock DbContext to return null for the non-existing order)

        // Act
        IActionResult result = await _orderController.GetOrder(nonExistingOrderId);

        // Assert

        // Verify correct status code
        NotFoundResult? notFoundResult = (NotFoundResult)result;
        notFoundResult.StatusCode.Should().Be(404);
    }

    [TestMethod]
    public async Task GetOrder_ForExistingId_ReturnsOrder()
    {
        // Arrange
        int existingOrderId = _outOrder3152034.outorder;
        OutOrderDto expected = new OutOrderDto
        {
            outorder = _outOrder3152034.outorder,
            cust_id = _outOrder3152034.cust_id,
            del_country_id = _outOrder3152034.del_country_id,
            inv_city = _outOrder3152034.inv_city,
            inv_country_id = _outOrder3152034.inv_country_id,
            orderdate = _outOrder3152034.orderdate,
            min_del_date = _outOrder3152034.min_del_date,
            camp_id = _outOrder3152034.camp_id,
            discount = _outOrder3152034.discount,
            tot_value = _outOrder3152034.tot_value,
            cust_desc1 = _outOrder3152034.cust_desc1,
            cust_desc2 = _outOrder3152034.cust_desc2,
            bundle_id = _outOrder3152034.bundle_id,
            OutOrderRows = _outOrder3152034.OutOrderRows.Select(r => new OutOrderRowDto
            {
                outorderrow = r.outorderrow,
                outorder = r.outorder,
                art_id = r.art_id,
                attr1_id = r.attr1_id,
                qty = r.qty,
                price_exvat = r.price_exvat,
                price_incvat = r.price_incvat,
                discount = r.discount,
                camp_id = r.camp_id
            }).ToList()
        };

        // (Setup your mock DbContext to return a test order for the existing order ID)

        // Act
        IActionResult result = await _orderController.GetOrder(existingOrderId);

        // Assert

        // Verify correct status code
        OkObjectResult? okResult = (OkObjectResult)result;
        okResult.StatusCode.Should().Be(200);

        // Verify correct response and returned data
        OutOrderDto? actual = okResult.Value as OutOrderDto;
        actual.Should().NotBeNull();
        actual.outorder.Should().Be(expected.outorder);
        actual.cust_id.Should().Be(expected.cust_id);
        actual.tot_value.Should().Be(expected.tot_value);
        actual.OutOrderRows.Should().HaveCount(expected.OutOrderRows.Count);
        actual.OutOrderRows.Should().BeEquivalentTo(expected.OutOrderRows);
    }

    [TestMethod]
    public async Task GetOrderByQuery_ForExistingOrders_ReturnsOrders()
    {
        // Arrange
        List<OutOrderDto> expected = new List<OutOrderDto>();

        List<OutOrderRowDto> orderRowsDto = new List<OutOrderRowDto>();

        foreach (var row in _outOrderRows)
        {
            orderRowsDto.Add(new OutOrderRowDto
            {
                outorderrow = row.outorderrow,
                outorder = row.outorder,
                art_id = row.art_id,
                attr1_id = row.attr1_id,
                qty = row.qty,
                price_exvat = row.price_exvat,
                price_incvat = row.price_incvat,
                discount = row.discount,
                camp_id = row.camp_id
            });
        }

        foreach (var order in _outOrders.Take(4))
        {
            expected.Add(new OutOrderDto
            {
                outorder = order.outorder,
                cust_id = order.cust_id,
                tot_value = order.tot_value,
                OutOrderRows = orderRowsDto.Where(r => r.outorder == order.outorder).ToList(),
                del_country_id = order.del_country_id,
                inv_city = order.inv_city,
                inv_country_id = order.inv_country_id,
                orderdate = order.orderdate,
                min_del_date = order.min_del_date,
                camp_id = order.camp_id,
                discount = order.discount,
                cust_desc1 = order.cust_desc1,
                cust_desc2 = order.cust_desc2,
                bundle_id = order.bundle_id
            });
        }

        // Act
        IActionResult result = await _orderController.GetOrders(page: 0, pageSize: 4);

        // Assert

        // Verify correct status code
        OkObjectResult? okResult = (OkObjectResult)result;
        okResult.StatusCode.Should().Be(200);

        // Verify correct response and returned data
        List<OutOrderDto>? actual = okResult.Value as List<OutOrderDto>;
        actual.Should().NotBeNull();
        actual.Should().HaveCount(expected.Count);
        for (int i = 0; i < expected.Count; i++)
        {
            actual[i].outorder.Should().Be(expected[i].outorder);
            actual[i].cust_id.Should().Be(expected[i].cust_id);
            actual[i].tot_value.Should().Be(expected[i].tot_value);
            actual[i].OutOrderRows.Should().HaveCount(expected[i].OutOrderRows.Count);
        }
    }

    [TestMethod]
    public async Task GetOrderRows_ForExistingOrderId_ReturnsOrderRows()
    {
        // Arrange
        int existingOrderId = 3152034;
        List<OutOrderRowDto> expected = _outOrderRows
            .Where(r => r.outorder == existingOrderId)
            .Select(r => new OutOrderRowDto
            {
                outorder = r.outorder,
                outorderrow = r.outorderrow,
                art_id = r.art_id,
                attr1_id = r.attr1_id,
                qty = r.qty,
                price_exvat = r.price_exvat,
                price_incvat = r.price_incvat,
                discount = r.discount,
                camp_id = r.camp_id
            })
            .ToList();
        
        // Act
        IActionResult result = await _orderController.GetOrderRows(existingOrderId);

        // Assert

        // Verify correct status code
        OkObjectResult? okResult = (OkObjectResult)result;
        okResult.StatusCode.Should().Be(200);

        // Verify correct response and returned data
        List<OutOrderRowDto>? actual = okResult.Value as List<OutOrderRowDto>;
        actual.Should().NotBeNull();
        actual.Should().HaveCount(expected.Count);

        for (int i = 0; i < expected.Count; i++)
        {
            actual[i].outorderrow.Should().Be(expected[i].outorderrow);
            actual[i].outorder.Should().Be(expected[i].outorder);
            actual[i].art_id.Should().Be(expected[i].art_id);
            actual[i].attr1_id.Should().Be(expected[i].attr1_id);
            actual[i].qty.Should().Be(expected[i].qty);
            actual[i].price_exvat.Should().Be(expected[i].price_exvat);
            actual[i].price_incvat.Should().Be(expected[i].price_incvat);
            actual[i].discount.Should().Be(expected[i].discount);
            actual[i].camp_id.Should().Be(expected[i].camp_id);
        }
    }
}
