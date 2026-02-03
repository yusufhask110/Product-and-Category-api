using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCategoryAPI.Model;
using ProductCategoryAPI.Models;
using ProductCategoryAPI.Service_Layer;
using System.Linq;

namespace ProductCategoryAPI.MasterController
{
    [Route("api/[controller]")]
    [ApiController]
    public class Linq_Controller : ControllerBase
    {
        private readonly IMasterServiecs _service;

        public Linq_Controller(IMasterServiecs service)
        {
            _service = service;
        }

        // ------------------ CATEGORY METHODS ------------------

        [HttpGet("GetAllCategories")]
        public async Task<ActionResult<List<Category>>> GetAllCategories()
        {
            try
            {
                var result = await _service.linqGetAllCategory();
                if (result == null || result.Count == 0)
                    return NotFound("No categories found.");
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (GetAllCategories): {ex.Message}");
            }
        }

        [HttpPost("AddCategory")]
        public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
        {
            try
            {
                var category = new Category
                {
                    CategoryName = dto.CategoryName,
                    Description = dto.Description,
                    //CategoryId= dto.CategoryId,

                };

                var id = await _service.linqwitAddCategory(category);
                category.CategoryId = id;

                return Ok(category);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (CreateCategory): {ex.Message}");
            }
        }

        [HttpPut("UpdateCategory/{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CategoryDto dto)
        {
            try
            {
                if (id != dto.CategoryId)
                    return BadRequest(new { message = "ID mismatch" });

                var category = new Category
                {
                    CategoryId = dto.CategoryId,
                    CategoryName = dto.CategoryName,
                    Description = dto.Description
                };

                var result = await _service.LinqUpdateCategory(category);
                if (!result)
                    return NotFound(new { message = "Category not found" });

                return Ok(new { message = "Category updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (UpdateCategory): {ex.Message}");
            }
        }

        [HttpDelete("DeleteCategory/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _service.LinqwithCategorydelete(id);
                return Ok(new { message = "Deleted" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (DeleteCategory): {ex.Message}");
            }
        }

        // ------------------ PRODUCT METHODS ------------------

        [HttpGet("GetAllProducts")]
        public async Task<ActionResult<List<ProductDto>>> GetAllProducts()
        {
            try
            {
                var products = await _service.linqwithGetAllProduct();

                var dtos = products.Select(c => new ProductDto
                {
                    ProductId = c.ProductId,
                    ProductName = c.ProductName,
                    Price = c.Price,
                    CategoryId = c.CategoryId ?? 0
                }).ToList();

                if (dtos.Count == 0)
                    return NotFound("No products found.");

                return Ok(dtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (GetAllProducts): {ex.Message}");
            }
        }

        [HttpPost("ProductInsert")]
        public async Task<IActionResult> ProductInsert([FromBody] ProductDto dto)
        {
            try
            {
                var prod = new Product
                {
                    ProductName = dto.ProductName,
                    CategoryId = dto.CategoryId,
                    Price = dto.Price
                };

                var id = await _service.linqProductInsert(prod);
                prod.ProductId = id;

                return Ok(prod);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (ProductInsert): {ex.Message}");
            }
        }

        [HttpPut("UpdateProduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto dto)
        {
            try
            {
                if (id != dto.ProductId)
                    return BadRequest("ID mismatch");

                var prod = new Product
                {
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    CategoryId = dto.CategoryId,
                    Price = dto.Price,
                };

                await _service.LinqwithUpdateProduct(prod);
                return Ok(new { message = "Product updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (UpdateProduct): {ex.Message}");
            }
        }

        [HttpDelete("DeleteProduct/{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            try
            {
                await _service.linqwithProductDelete(id);
                return Ok(new { message = "Product deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Controller Error (DeleteProduct): {ex.Message}");
            }
        }
    }
}
