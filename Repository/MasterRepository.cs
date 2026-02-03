using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ProductCategoryAPI.Model;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Models;

namespace ProductCategoryAPI.Repository
{
    public class MasterRepository : IMasterRepository
    {


        private readonly AppDbContext _context;
        
        private readonly string _connectionString;

        public MasterRepository(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _connectionString = configuration.GetConnectionString("DbConnection");
        }
        //with linq data
        public async Task<List<Category>> linqGetAllCategory()
        {
            try
            {
                return await _context.Categories.Include(c => c.Products).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in linqGetAllCategory: {ex.Message}");
                throw;  // yeh throw karna zaroori hai taki controller ko bhi pata chale
            }
        }





        // Insert Category
        public async Task<int> linqwitAddCategory(Category category)
        {
            
                var entity = await _context.Categories.AddAsync(category);
                await _context.SaveChangesAsync();
                return entity.Entity.CategoryId;
            
            
        }

        // Update Category
        public async Task<bool> LinqUpdateCategory(Category category)
        {
            try
            {
                var existing = await _context.Categories.FindAsync(category.CategoryId);
                if (existing == null)
                    return false;

                existing.CategoryName = category.CategoryName;
                existing.Description = category.Description;
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LinqUpdateCategory: {ex.Message}");
                throw;
            }
        }

        // Delete Category
        public async Task<bool> LinqwithCategorydelete(int id)
        {
            try
            {
                var cat = await _context.Categories.FindAsync(id);
                if (cat == null)
                    return false;

                _context.Categories.Remove(cat);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LinqwithCategorydelete: {ex.Message}");
                throw;
            }
        }

        // ------------------ PRODUCT ------------------

        // Get All Products
        public async Task<List<Product>> linqwithGetAllProduct()
        {
            try
            {
                return await _context.Products.Include(c => c.Category).ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in linqwithGetAllProduct: {ex.Message}");
                throw;
            }
        }

        // Insert Product
        public async Task<int> linqProductInsert(Product products)
        {
            try
            {
                var entity = await _context.Products.AddAsync(products);
                await _context.SaveChangesAsync();
                return entity.Entity.ProductId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in linqProductInsert: {ex.Message}");
                throw;
            }
        }

        // Update Product
        public async Task LinqwithUpdateProduct(Product product)
        {
            
                _context.Products.Update(product);
                await _context.SaveChangesAsync();
            
            
        }

        // Delete Product
        public async Task<bool> linqwithProductDelete(int id)
        {
            try
            {
                var product = await _context.Products.FindAsync(id);
                if (product == null)
                    return false;

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in linqwithProductDelete: {ex.Message}");
                throw;
            }
        }

        public async Task<List<Category>> GetallCategorye()
        {
            var list = new List<Category>();
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetAllCategories", con);
                cmd.CommandType = CommandType.StoredProcedure;


                await con.OpenAsync();
                SqlDataReader reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(new Category
                    {
                    
                        CategoryId = Convert.ToInt32(reader["CategoryId"]),
                        CategoryName = reader["CategoryName"].ToString(),
                        Description = reader["Description"].ToString(),
                        
                    });
                }
            }
            return list;
        }

        
        // Insert Category
        public async Task<int> InsertCategory(Category category)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("insertCategory2", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    cmd.Parameters.AddWithValue("@Description", category.Description);
                    await con.OpenAsync();

                    var result = await cmd.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InsertCategory: {ex.Message}");
                throw;
            }
        }



        // Update Category with ado.net
        // Update Category
        public async Task<bool> UpdateCategory(Category category)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("UpdateCategory", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryId", category.CategoryId);
                    cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);
                    cmd.Parameters.AddWithValue("@Description", category.Description);

                    await con.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateCategory: {ex.Message}");
                throw; 
            }
        }


        //ado.net query

        // Delete Category
        public async Task<bool> DeleteCategory(int categoryId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DeleteCategory", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CategoryId", categoryId);

                    await con.OpenAsync();
                    int rowsAffected = await cmd.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteCategory: {ex.Message}");
                throw;
            }
        }


        
        // ado.net get All product
        
        public async Task<List<Product>> GetAllGateProduct()
        {
            var list = new List<Product>();
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("GetAllProducts", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    await con.OpenAsync();
                    SqlDataReader reader = await cmd.ExecuteReaderAsync();
                    while (await reader.ReadAsync())
                    {
                        list.Add(new Product
                        {
                            ProductId = Convert.ToInt32(reader["ProductId"]),
                            CategoryId = Convert.ToInt32(reader["CategoryId"]),
                            ProductName = reader["ProductName"].ToString(),
                            Price = Convert.ToDecimal(reader["Price"])
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllGateProduct: {ex.Message}");
                throw;
            }
            return list;
        }







        //ado.net
        // Insert Product



        public async Task<int> InsertProduct(Product product)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("InsertProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);

                    await con.OpenAsync();
                    var result = await cmd.ExecuteScalarAsync();
                    return Convert.ToInt32(result);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in InsertProduct: {ex.Message}");
                throw;
            }
        }






        //ado.net

        // Update Product
        public async Task<int> UpdateProduct(Product product)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("UpdateProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductId", product.ProductId);
                    cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                    cmd.Parameters.AddWithValue("@Price", product.Price);
                    cmd.Parameters.AddWithValue("@CategoryId", product.CategoryId);

                    await con.OpenAsync();
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in UpdateProduct: {ex.Message}");
                throw;
            }
        }





        //ado.net//
        // Delete Product
        public async Task<int> DeleteProduct(int productId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("DeleteProduct", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ProductId", productId);

                    await con.OpenAsync();
                    return await cmd.ExecuteNonQueryAsync();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in DeleteProduct: {ex.Message}");
                throw;
            }
        }










        // ✅ Only LINQ + EF for filtering (example: Where condition)
        public async Task<List<ProductDto>> GetProductDtosByCategoryId(int categoryId)
        {
            var products = await _context.Products
                                         .Where(p => p.CategoryId == categoryId)
                                         .ToListAsync();

            // Map Product -> ProductDto
            var productDtos = products.Select(p => new ProductDto
            {
                ProductId = p.ProductId,
                CategoryId = p.CategoryId ?? 0,
                ProductName = p.ProductName,
                Price = p.Price,
                // aur jo fields chahiye Angular ko
            }).ToList();

            return productDtos;
        }



        //---------CreateUser----------------------------------// 


        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();

            try
            {
                using (SqlConnection con = new SqlConnection(_connectionString))
                {
                    SqlCommand cmd = new SqlCommand("sp_GetAllUsers", con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    con.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserId = Convert.ToInt32(reader["UserId"]),
                            UserName = reader["Username"].ToString(),
                            Email = reader["Email"].ToString(),
                            Role = reader["Role"].ToString(),
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }

            return users;
        }


        //public bool CreateUser(User user)
        //{
        //    using (SqlConnection con = new SqlConnection(_connectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("sp_CreateUser", con);
        //        cmd.CommandType = CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@Username", user.UserName);
        //        cmd.Parameters.AddWithValue("@Email", user.Email);
        //        cmd.Parameters.AddWithValue("@Password", user.Password);
        //        cmd.Parameters.AddWithValue("@Role", user.Role);

        //        con.Open();
        //        int result = cmd.ExecuteNonQuery();
        //        return result > 0;
        //    }
        //}

        public User GetUserById(int userId)
        {
            User user = null;

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_GetUserById", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    user = new User
                    {
                        UserId = Convert.ToInt32(reader["UserId"]),
                        UserName = reader["UserName"].ToString(),
                        Email = reader["Email"].ToString(),
                        Role = reader["Role"].ToString(),
                       
                    };
                }
            }

            return user;
        }

        


        public bool UpdateUser(User user)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", user.UserId);
                cmd.Parameters.AddWithValue("@Username", user.UserName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Role", user.Role);

                if (!string.IsNullOrEmpty(user.Password))
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                else
                    cmd.Parameters.AddWithValue("@Password", DBNull.Value);

                con.Open();
                int result = cmd.ExecuteNonQuery();
                return result > 0;
            }
        }

        public bool DeleteUser(int userId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("sp_DeleteUser", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UserId", userId);

                con.Open();
                int rows = cmd.ExecuteNonQuery();

                return rows > 0;
            }
        }



    }
}


