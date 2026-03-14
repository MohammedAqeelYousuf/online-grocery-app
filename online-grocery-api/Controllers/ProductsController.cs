using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using online_grocery_api.Models;
using online_grocery_api.Services;

namespace online_grocery_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProductsController : ControllerBase
    {
        private readonly DbJsonService _dbJsonService;

        public ProductsController(DbJsonService dbJsonService)
        {
            _dbJsonService = dbJsonService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetProducts()
        {
            var products = _dbJsonService.GetProducts();
            return Ok(products);
        }
    }
}