using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ViskAnna.Order.Data;
using ViskAnna.Order.Models;
using ViskAnna.Order.DTOs;

namespace ViskAnna.Order.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrderController : ControllerBase
    {
        private readonly AppDbContext _context;

        public OrderController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult> GetOrders(
            [FromQuery] int page = 0,
            [FromQuery] int pageSize = 50)
        {
            List<OutOrderDto> orders = await _context.OutOrders
                .AsNoTracking()
                .OrderBy(o => o.outorder)
                .Skip(page * pageSize)
                .Take(pageSize)
                .Select(o => new OutOrderDto
                {
                    outorder = o.outorder,
                    cust_id = o.cust_id,
                    del_city = o.del_city,
                    inv_city = o.inv_city,
                    orderdate = o.orderdate,
                    tot_value = o.tot_value,
                    cust_desc1 = o.cust_desc1,
                    cust_desc2 = o.cust_desc2,
                    OutOrderRows = o.OutOrderRows.Select(r => new OutOrderRowDto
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
                    }).ToList()
                })
                .ToListAsync();

            return Ok(orders);
        }


        [HttpGet("{outorder}")]
        public async Task<ActionResult> GetOrder(int outorder)
        {
            var order = await _context.OutOrders
                .Include(o => o.OutOrderRows)
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.outorder == outorder);

            if (order == null) return NotFound();

            OutOrderDto orderDto = new OutOrderDto
            {
                outorder = order.outorder,
                cust_id = order.cust_id,
                del_city = order.del_city,
                del_country_id = order.del_country_id,
                inv_city = order.inv_city,
                inv_country_id = order.inv_country_id,
                orderdate = order.orderdate,
                min_del_date = order.min_del_date,
                camp_id = order.camp_id,
                discount = order.discount,
                tot_value = order.tot_value,
                cust_desc1 = order.cust_desc1,
                cust_desc2 = order.cust_desc2,
                bundle_id = order.bundle_id,
                OutOrderRows = order.OutOrderRows.Select(r => new OutOrderRowDto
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
                }).ToList()
            };

            return Ok(orderDto);
        }

        [HttpGet("{outorder}/rows")]
        public async Task<ActionResult> GetOrderRows(int outorder)
        {
            var rows = await _context.OutOrderRows
                .Where(r => r.outorder == outorder)
                .AsNoTracking()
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
                .ToListAsync();

            if (!rows.Any()) return NotFound();
            return Ok(rows);
        }
    }
}



