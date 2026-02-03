using ProductCategoryAPI.Model;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Models;

namespace ProductCategoryAPI.Service_Layer
{
    public interface IMasterServiecs
    {
        // with linq data 
        Task<List<Category>> linqGetAllCategory();

        //insert category 
        Task<int> linqwitAddCategory(Category category);

        //update category
        Task<bool> LinqUpdateCategory(Category category);

        //linq with delete category
        Task<bool> LinqwithCategorydelete(int id);

        //product
        Task<List<Product>> linqwithGetAllProduct();

        Task<int> linqProductInsert(Product products);

        Task LinqwithUpdateProduct(Product product);

        Task<bool> linqwithProductDelete(int id);


        //with ado.net core
        //Task<List<Category>> GetAllCategory();

        Task<List<Category>> GetallCategorye();



        Task<int> InsertCategory(Category category);

      

        Task<bool> UpdateCategory(Category category);

        //Task Delete(int id);

        Task<bool> DeleteCategory(int categoryId);

        ///Product--

        //Task<List<Product>> GetAllProduct();

        //Task<int> ProductInsert(Product products);

        //Task UpdateProduct(Product prod);


        Task<int> UpdateProduct(Product product);

        //Task<bool> ProductDelete(int id);
        Task<int> DeleteProduct(int productId);

        //linq maping

        Task<List<ProductDto>> GetProductsByCategoryId(int categoryId);
        //ado.net
        

        Task<List<Product>> GetAllGateProduct();
        Task<int> InsertProduct(Product product);

        //-----------------------User----------------//

        //bool CreateUser(User user);

        bool UpdateUser(User user);

        List<User> GetAllUsers();

        bool DeleteUser(int userId);

        User GetUserById(int userId);
    }
}
