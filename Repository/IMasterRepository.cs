using ProductCategoryAPI.Model;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Models;

namespace ProductCategoryAPI.Repository
{
    public interface IMasterRepository
    {
        //by linq data
        Task<List<Category>> linqGetAllCategory();



        Task<int> linqwitAddCategory(Category category);

        Task<bool> LinqUpdateCategory(Category category);

        Task<bool> LinqwithCategorydelete(int id);

        //product

        Task<List<Product>> linqwithGetAllProduct();

        Task<int> linqProductInsert(Product products);

        Task LinqwithUpdateProduct(Product product);

        Task<bool> linqwithProductDelete(int id);


        //by Ado.net core
        //Task<List<Category>> GetAllCategory();
        Task<List<Category>> GetallCategorye();


        Task<int> InsertCategory(Category category);
      

        Task<bool> UpdateCategory(Category category);

        
        Task<bool> DeleteCategory(int categoryId);


        //product 



        
        Task<List<Product>> GetAllGateProduct();

        //Task<int> ProductInsert(Product products);

        Task<int> InsertProduct(Product product);

        //Task UpdateProduct(Product prod);

        Task<int> UpdateProduct(Product product);

        //Task<bool> ProductDelete(int id);
        Task<int> DeleteProduct(int productId);



        //linq method

        Task<List<ProductDto>> GetProductDtosByCategoryId(int categoryId);

        //ado.net



        //--------------Users-------------/
        List<User> GetAllUsers();

        //bool CreateUser(User user);

        bool UpdateUser(User user);

        bool DeleteUser(int userId);
        User GetUserById(int userId);


    }
}
