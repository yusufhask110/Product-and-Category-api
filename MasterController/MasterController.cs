using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using ProductCategoryAPI.Model;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Models;
using ProductCategoryAPI.Service_Layer;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly IMasterServiecs _service;

    public CategoryController(IMasterServiecs service)
    {
        _service = service;
    }
    // category 

    //Ado.net core


    
    [HttpGet("GetAllCategories")]
    [Authorize]
    public async Task<IActionResult> GetAllCategories()
    {
        var categories = await _service.GetallCategorye();

        var categoryDtos = categories.Select(c => new CategoryDto
        {
            CategoryId = c.CategoryId,
            CategoryName = c.CategoryName,
            Description = c.Description
        }).ToList();

        return Ok(categoryDtos);
    }



    [HttpPost("InsertCategory")]
    [Authorize (Roles = "SuperAdmin")]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryDto dto)
    {
        try
        {
            var category = new Category
            {
                CategoryName = dto.CategoryName,
                Description = dto.Description
            };

            var id = await _service.InsertCategory(category);
            category.CategoryId = id;

            return Ok(category);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in CreateCategory: {ex.Message}");
            return StatusCode(500, new { message = "Something went wrong while creating category." });
        }
    }








    //ado.net
    // ✅ Put - Update
    // ✅ Update Category
    [HttpPut("UpdateCategory/{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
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

            var result = await _service.UpdateCategory(category);

            if (!result)
                return NotFound(new { message = "Category not found" });

            return Ok(new { message = "Category updated successfully" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in UpdateCategory: {ex.Message}");
            return StatusCode(500, new { message = "Error while updating category." });
        }
    }



    //ado.net
    // ✅ Delete Category
    [HttpDelete("DeleteCategory/{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var result = await _service.DeleteCategory(id);
            if (!result)
                return NotFound(new { message = "Category not found" });

            return Ok(new { message = "Category deleted successfully" });
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in DeleteCategory: {ex.Message}");
            return StatusCode(500, new { message = "Error while deleting category." });
        }
    }

    //ado.net

    //product

    [HttpPost("ProductInsert")]
    [Authorize(Roles = "SuperAdmin")]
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

            var id = await _service.InsertProduct(prod);
            prod.ProductId = id;

            return Ok(prod); // simple return, koi extra parsing nahi
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in ProductInsert: {ex.Message}");
            return StatusCode(500, new { message = "Error while inserting product." });
        }
    }






    //ado.net

    [HttpGet("producrGetall")]
    [Authorize]
    public async Task<ActionResult<List<ProductDto>>> getAllProduct()
    {
        try
        {
            var products = await _service.GetAllGateProduct();

            var dtos = products.Select(c => new ProductDto
            {
                ProductId = c.ProductId,
                ProductName = c.ProductName,
                Price = c.Price,
                CategoryId = c.CategoryId ?? 0
            }).ToList();

            return Ok(dtos);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in getAllProduct: {ex.Message}");
            return StatusCode(500, new { message = "Error while fetching products." });
        }
    }





    //ado.net
    // ✅ Put - Update
    [HttpPut("UpdateProdu/{id}")]
    [Authorize(Roles = "Admin,SuperAdmin")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductDto dto)
    {
        // ProductId se compare karo, CategoryId se nahi
        if (id != dto.ProductId)
            return BadRequest("ID mismatch");

        var prod = new Product
        {
            ProductId = dto.ProductId,
            ProductName = dto.ProductName,
            CategoryId = dto.CategoryId,
            Price = dto.Price,
        };

        await _service.UpdateProduct(prod);
        return Ok(new { message = "Updated" });
    }

    //ado.net

    [HttpDelete("DeleteProduct/{id}")]
    [Authorize(Roles = "SuperAdmin")]
    public async Task<ActionResult> DeleteProduct(int id)
    {
        await _service.DeleteProduct(id);
        return Ok(new { message = "Product Deleted Successfully" });

    }


    //linq

    [HttpGet("products/category/{categoryId}")]

    public async Task<IActionResult> GetProductsByCategoryId(int categoryId)
    {
        var products = await _service.GetProductsByCategoryId(categoryId);
        return Ok(products);
    }

    

}