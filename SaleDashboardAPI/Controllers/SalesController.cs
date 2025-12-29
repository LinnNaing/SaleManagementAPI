using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaleDashboardApi.Data;
using SaleDashboardApi.Models;

namespace SaleDashboardApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly ILogger<SalesController> _logger;

        public SalesController(AppDbContext db, ILogger<SalesController> logger)
        {
            _db = db;
            _logger = logger;
        }


        [HttpPost("CreateSale")]
        [DefaultValue(false)]
        public ActionResult<Sale> Create([FromForm] SaleViewModel sale)
        {
            if (sale == null)
                return BadRequest("Sale data is required");

            if (sale.Amount <= 0)
                return BadRequest("Amount must be greater than zero");

            var saleModel = new Sale
            {
                Product = sale.Product,
                Category = sale.Category,
                Amount = sale.Amount,
                Region = sale.Region,
                Sale_Date = sale.Sale_Date
            };

            _db.Sales.Add(saleModel);
            _db.SaveChanges();

            return Ok(saleModel);

        }

        [HttpGet]
        public IActionResult GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                if (page <= 0) page = 1;
                if (pageSize <= 0) pageSize = 20;


                var sales = _db.Sales
                  .AsNoTracking()
                  .Where(x => x.IsDeleted == false)
                  .Skip((page - 1) * pageSize)
                  .Take(pageSize)
                  .ToList();


                _logger.LogInformation("Fetched {Count} sales records (page {Page})", sales.Count, page);

                return Ok(sales);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sales records");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("GetSale/{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var sale = _db.Sales
                    .AsNoTracking()
                    .Where(x => x.IsDeleted == false && x.Id == id)
                    .FirstOrDefault();
                if (sale == null)
                {
                    _logger.LogWarning("Sale not found with ID {Id}", id);
                    return NotFound();
                }
                return Ok(sale);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching sale with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpPut("UpdateSale/{id}")]
        public IActionResult Update(int id, [FromBody] Sale sale)
        {
            try
            {
                var existSale = _db.Sales.Find(id);
                if (existSale == null)
                {
                    _logger.LogWarning("Sale not found with ID {Id}", id);
                    return NotFound();
                }

                if (sale == null)
                    return BadRequest("Sale data is required");
                if (string.IsNullOrEmpty(sale.Product))
                    return BadRequest("Product is required");
                if (sale.Amount <= 0)
                    return BadRequest("Amount must be greater than zero");
                if (string.IsNullOrEmpty(sale.Category))
                    return BadRequest("Category is required");
                if (string.IsNullOrEmpty(sale.Region))
                    return BadRequest("Region is required");

                existSale.Product = sale.Product;
                existSale.Category = sale.Category;
                existSale.Amount = sale.Amount;
                existSale.Region = sale.Region;
                existSale.Sale_Date = sale.Sale_Date;
                existSale.Updated_at = DateTime.Now;
                _db.SaveChanges();

                _logger.LogInformation("Updated sale with ID {Id}", id);

                return Ok(sale);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sale with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPatch("PatchSale/{id}")]
        public IActionResult Patch(int id, [FromBody] Sale sale)
        {
            try
            {
                var existSale = _db.Sales.Find(id);
                if (existSale == null)
                {
                    _logger.LogWarning("Sale not found with ID {Id}", id);
                    return NotFound();
                }

                if (sale == null)
                    return BadRequest("Sale data is required");
                if (!string.IsNullOrEmpty(sale.Product))
                    existSale.Product = sale.Product;
                if (sale.Amount > 0)
                    existSale.Amount = sale.Amount;
                if (!string.IsNullOrEmpty(sale.Category))
                    existSale.Category = sale.Category;
                if (!string.IsNullOrEmpty(sale.Region))
                    existSale.Region = sale.Region;
                if (!string.IsNullOrEmpty(sale.Sale_Date.ToString()))
                    existSale.Sale_Date = sale.Sale_Date;
                existSale.Updated_at = DateTime.Now;
                _db.SaveChanges();

                _logger.LogInformation("Updated sale with ID {Id}", id);

                return Ok(existSale);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sale with ID {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }


        [HttpDelete("DeleteSale/{id}")]
        public bool Delete(int id)
        {
            try
            {
                var sale = _db.Sales.FirstOrDefault(s => s.Id == id && !s.IsDeleted);
                if (sale == null)
                {
                    _logger.LogWarning("Sale not found or already deleted with ID {Id}", id);
                    return false;
                }
                sale.IsDeleted = true;
                var result = _db.SaveChanges();
                return result > 0;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sale with ID {Id}", id);
                return false;
            }
        }

        //private SaleViewModel SalesViewModelsMapping(Sale sale)
        //{
        //    return new SaleViewModel()
        //    {
        //        Product = sale.Product,
        //        Category = sale.Category,
        //        Region = sale.Region,
        //        Amount = sale.Amount,
        //        Sale_Date = sale.Sale_Date,

        //    };
        //}
    }
}
