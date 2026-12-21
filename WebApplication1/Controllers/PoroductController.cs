using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DTOs;
using WebApplication1.Models;
using WebApplication1.Service;
using WebApplication1.Service.Interface;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        public ProductController(IProductService productService)
        {
            _productService = productService;   
        }
        [HttpGet]
        public async Task<IActionResult> AllProducts()
        {
            var products = await _productService.GetAllProducts();
            return Ok(products);
        }

        [HttpGet("ProductById/{id:guid}")]
        public async Task<IActionResult> ProductById(Guid id)
        {
            var product = await _productService.GetProductById(id);

            if (product == null)
                return NotFound("Product not found");

            return Ok(product);
        }
        [HttpPost("insertproduct")]
        public async Task<IActionResult> AddProduct(ProductDTO product)
        {
            if (await _productService.InsertProduct(product)) return Ok("Product Inserted");
            else return BadRequest("Enter Details Properly");
        }
        [HttpPut("updateproduct/{id:guid}")]
        public async Task<IActionResult> UpdateProduct(Guid id, ProductDTO product)
        {
            if (await _productService.UpdateProduct(id, product))
            {
                return Ok("Updated successfully");
            }

            return BadRequest("Error");
        }
        [HttpDelete("deleteproduct/{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            if(await _productService.DeleteProduct(id))
            {
                return Ok("deleted");
            }
            return BadRequest("Something went wrong");
        }
    }

}
