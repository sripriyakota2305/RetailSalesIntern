using Microsoft.AspNetCore.Mvc;
using RetailSalesEFCore.Models;
using RetailSalesEFCore.Services; 
using RetailSalesAPI.DTOs;

namespace RetailSalesAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductsController(ProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Products
        // Retrieves all products
        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productService.GetAllAsync();

            return Ok(products);
        }

        // GET: api/Products/by-category/Electronics
        // Retrieves products in one category
        [HttpGet("by-category/{category}")]
        public async Task<IActionResult> GetProductsByCategory(string category)
        {
            var products = await _productService.GetByCategoryAsync(category);
            return Ok(products);
        }

        // GET: api/Products/5
        // Retrieves a product by ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _productService.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return Ok(product);
        }

        // POST: api/Products
        // Creates a new product
        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductDto productDto)
        {
            var product = new StgProduct
            {
                ProductId = productDto.ProductId,
                ProductName = productDto.ProductName,
                Category = productDto.Category,
                UnitPrice = productDto.UnitPrice,
                StockQuantity = productDto.StockQuantity
            };

            await _productService.AddAsync(product);

            return CreatedAtAction(
                nameof(GetProductById),
                new { id = product.ProductId },
                product
            );
        }

        // PUT: api/Products/5
        // Updates an existing product
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            int id,
            StgProduct product)
        {
            if (id != product.ProductId)
            {
                return BadRequest();
            }

            var existingProduct = await _productService.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            await _productService.UpdateAsync(product);

            return NoContent();
        }

        // DELETE: api/Products/5
        // Deletes an existing product
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var existingProduct = await _productService.GetByIdAsync(id);

            if (existingProduct == null)
            {
                return NotFound();
            }

            await _productService.DeleteAsync(id);

            return NoContent();
        }

        [HttpGet("test-error")]
        public IActionResult TestError()
        {
            throw new Exception("Testing centralized error handling");
        }
    }
}
