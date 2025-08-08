using Microsoft.AspNetCore.Mvc;
using ProductApi.DTOs;
using ProductApi.Models;
using ProductApi.Services;
using System.Collections.Generic;

namespace ProductApi.Controllers
{
    [ApiController]
    [Route("produto")]
    public class ProductController : ControllerBase
    {
        private readonly ProductService _productService;

        public ProductController(ProductService productService)
        {
            _productService = productService;
        }

        [HttpPost]
        public ActionResult<ProductDto> CreateProduct([FromBody] ProductDto productDto)
        {
            var product = _productService.AddProduct(productDto);
            return CreatedAtAction(nameof(GetProducts), new { id = product.Id }, product);
        }

        [HttpGet]
        public ActionResult<IEnumerable<ProductDto>> GetProducts()
        {
            var products = _productService.GetAllProducts();
            return Ok(products);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var result = _productService.DeleteProduct(id);
            if (result)
            {
                return NoContent();
            }
            return NotFound();
        }
    }
}