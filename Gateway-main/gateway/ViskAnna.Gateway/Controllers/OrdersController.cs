using Microsoft.AspNetCore.Mvc;
using ViskAnna.Gateway.Clients;

[Route("api/orders")]
[ApiController]
public class OrdersController : ControllerBase
{
    private readonly OrdersServiceClient _orders;

    public OrdersController(OrdersServiceClient orders)
    {
        _orders = orders;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromQuery] int page = 0,
        [FromQuery] int pageSize = 50)
    {
        var result = await _orders.GetOrdersAsync<object>(page, pageSize);
        return Ok(result);
    }


    [HttpGet("{outorder}")]
    public async Task<IActionResult> GetOrder(int outorder)
    {
        var result = await _orders.GetOrderAsync(outorder);

        if (result == null)
            return NotFound();

        return Ok(result);
    }


    [HttpGet("{outorder}/rows")]
    public async Task<IActionResult> GetOrderRows(int outorder)
    {
        var result = await _orders.GetOrderRowsAsync(outorder);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}