using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using dotnetapp.Models;

namespace dotnetapp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly HttpClient _http;
        private const string BaseUrl = "http://localhost:8080/api/products";

        public ProductController(IHttpClientFactory httpClientFactory)
        {
            _http = httpClientFactory.CreateClient();
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(CancellationToken ct)
        {
            try
            {
                var products = await _http.GetFromJsonAsync<IEnumerable<Product>>(BaseUrl, cancellationToken: ct);
                return Ok(products);
            }
            catch
            {
                return StatusCode(500, "Error fetching products");
            }
        }

        // GET: api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id, CancellationToken ct)
        {
            try
            {
                var product = await _http.GetFromJsonAsync<Product>($"{BaseUrl}/{id}", cancellationToken: ct);
                return Ok(product);
            }
            catch
            {
                return NotFound();
            }
        }
    }
}
