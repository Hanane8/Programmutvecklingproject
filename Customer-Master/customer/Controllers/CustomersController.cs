using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Viskanna.Customer.Data;
using Viskanna.Customer.Models;
using System.Linq.Expressions;
using CustomerModel = Viskanna.Customer.Models.Customer;

namespace Viskanna.Customer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CustomersController(AppDbContext context)
        {
            _context = context;
        }

       [HttpGet("searchAndChunk")]
        public async Task<ActionResult<IEnumerable<CustomerModel>>> SearchAndChunk(
            [FromQuery] string attribute = "custid", 
            [FromQuery] string searchText = "",
            [FromQuery] int page = 0)             // Defaults to page 0 (the first page)
        {
            // ... (Step 1: Pagination Validation and Offset Calculation)
            const int limit = 50; 
            if (page < 0)
            {
                return BadRequest(new { message = "Page number cannot be negative." });
            }
    
            int offset = page * limit;

            //  Initial Querys
            IQueryable<CustomerModel> query = _context.Customers.AsQueryable();
            IOrderedQueryable<CustomerModel> orderedQuery; 

            // Apply Search Filter
            string normalizedAttribute = attribute.Trim().ToLowerInvariant();
            bool isSearching = !string.IsNullOrWhiteSpace(attribute) && !string.IsNullOrWhiteSpace(searchText);

            if (isSearching)
            {
                string normalizedSearchText = searchText.Trim().ToLowerInvariant();

                switch (normalizedAttribute)
                {
                    // ID 
                    case "custid":
                        if (int.TryParse(normalizedSearchText, out int id))
                        {
                            query = query.Where(c => c.CustId == id);
                        }
                        else
                        {
                            return BadRequest(new { message = "Invalid ID format. CustId must be a number." });
                        }
                        break;

                    // Description Fields 
                    case "cust_desc1": 
                        query = query.Where(c => c.CustDesc1 != null && c.CustDesc1.ToLower().Contains(normalizedSearchText));
                        break;
                
                    case "cust_desc2": 
                        query = query.Where(c => c.CustDesc2 != null && c.CustDesc2.ToLower().Contains(normalizedSearchText));
                        break;

                    // Address Fields )
                    case "inv_adress":
                        query = query.Where(c => c.InvAdress != null && c.InvAdress.ToLower().Contains(normalizedSearchText));
                        break;
            
                    case "inv_zipcode":
                        query = query.Where(c => c.InvZipcode != null && c.InvZipcode.ToLower().Contains(normalizedSearchText));
                        break;
                
                    case "inv_city":
                        query = query.Where(c => c.InvCity != null && c.InvCity.ToLower().Contains(normalizedSearchText));
                        break;
                
                    default:
                        return BadRequest(new { message = $"Unsupported search attribute: '{attribute}'. Supported attributes: CustId, inv_city, etc." });
                }
            }
            // Apply Dynamic Ordering and Pagination
            try
            {
                // Apply ORDER BY based on the search attribute
                    switch (normalizedAttribute)
                    {
                        case "custid":
                            orderedQuery = query.OrderBy(c => c.CustId);
                            break;
                        case "cust_desc1": 
                            orderedQuery = query.OrderBy(c => c.CustDesc1).ThenBy(c => c.CustId);
                            break;
                        case "cust_desc2": 
                            orderedQuery = query.OrderBy(c => c.CustDesc2).ThenBy(c => c.CustId);
                            break;
                        case "inv_adress":
                            orderedQuery = query.OrderBy(c => c.InvAdress).ThenBy(c => c.CustId);
                            break;
                        case "inv_zipcode":
                            orderedQuery = query.OrderBy(c => c.InvZipcode).ThenBy(c => c.CustId);
                            break;
                        case "inv_city":
                            orderedQuery = query.OrderBy(c => c.InvCity).ThenBy(c => c.CustId);
                            break;
                        default:
                            // Shouldnt  be reachable due to the rest of the switches, but serves as fallback
                            orderedQuery = query.OrderBy(c => c.CustId); 
                            break;
                    }
                // 4b. Apply Skip and Take (Pagination)
                var customerChunk = await orderedQuery
                   .Skip(offset)           
                    .Take(limit+1)            
                    .ToListAsync();

                if (!customerChunk.Any() && page > 0)
                {
                    return NotFound("No customers found for the specified page/offset, potentially due to end of results.");
                }

                return Ok(customerChunk);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error executing paged search query.", error = ex.Message });
            }
        }
        // GET: api/Customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerModel>>> GetAll()
        {
            try
            {
                var data = await _context.Customers.ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving data", error = ex.Message });
            }
        }

        // GET: api/Customers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerModel>> GetById(int id)
        {
            try
            {
                var item = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == id);

                if (item == null)
                {
                    return NotFound(new { message = $"Item with ID {id} not found" });
                }

                return Ok(item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error retrieving data", error = ex.Message });
            }
        }
        // POST: api/Customers
        [HttpPost]
        public async Task<ActionResult<CustomerModel>> Create([FromBody] CustomerModel item)
        {
            try
            {
                _context.Customers.Add(item);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetById), new { id = item.CustId }, item);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error creating data", error = ex.Message });
            }
        }

        // PUT: api/Customers/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CustomerModel item)
        {
            if (id != item.CustId)
            {
                return BadRequest(new { message = "ID mismatch" });
            }

            try
            {
                _context.Entry(item).State = EntityState.Modified;
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!await ItemExists(id))
                {
                    return NotFound(new { message = $"Item with ID {id} not found" });
                }
                throw;
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error updating data", error = ex.Message });
            }
        }

        // DELETE: api/Customers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var item = await _context.Customers.FirstOrDefaultAsync(c => c.CustId == id);
                if (item == null)
                {
                    return NotFound(new { message = $"Item with ID {id} not found" });
                }

                _context.Customers.Remove(item);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error deleting data", error = ex.Message });
            }
        }

        private async Task<bool> ItemExists(int id)
        {
            return await _context.Customers.AnyAsync(e => e.CustId == id);
        }
    }
}