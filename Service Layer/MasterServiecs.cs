using ProductCategoryAPI.Model;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Models;
using ProductCategoryAPI.Repository;

namespace ProductCategoryAPI.Service_Layer
{
    public class MasterServices : IMasterServiecs
    {
        private readonly IMasterRepository _repo;

        public MasterServices(IMasterRepository repo)
        {
            _repo = repo;
        }
        //by linq data
        public Task<List<Category>> linqGetAllCategory() => _repo.linqGetAllCategory();

        //insert category
        public async Task<int> linqwitAddCategory(Category category)
        {
          
                return await _repo.linqwitAddCategory(category);
            
        }


        // Update category
        public Task<bool> LinqUpdateCategory(Category category) => _repo.LinqUpdateCategory(category);

               //linq with category Delete

       public Task<bool> LinqwithCategorydelete(int id) => _repo.LinqwithCategorydelete(id);

        //product

        public Task<List<Product>> linqwithGetAllProduct() => _repo.linqwithGetAllProduct();

        public Task<int> linqProductInsert(Product products) => _repo.linqProductInsert(products);

        public Task LinqwithUpdateProduct(Product product) => _repo.LinqwithUpdateProduct(product);

        public Task<bool> linqwithProductDelete(int id) => _repo.linqwithProductDelete(id);




       // //ado.net


        public Task<List<Category>> GetallCategorye() => _repo.GetallCategorye();


       // public async Task<List<Category>> GetAllCategory()
       // {

        //         return await _repo.GetAllCategory();


        //}



        //by linq data 



        //by ado.net core data 
        public Task<int> InsertCategory(Category category) => _repo.InsertCategory(category);

        //public Task Delete(int id) => _repo.Delete(id);

        public Task<bool> DeleteCategory(int categoryId) => _repo.DeleteCategory(categoryId);

       

       

        public Task<bool> UpdateCategory(Category category) => _repo.UpdateCategory(category);

        //Product---





        //Task UpdateProduct(Product prod) => _repo.UpdateProduct(prod);

        public Task<int> UpdateProduct(Product product) => _repo.UpdateProduct(product);

        //public Task<bool> ProductDelete(int id) => _repo.ProductDelete(id);
        public  Task<int> DeleteProduct(int productId) => _repo.DeleteProduct(productId);


        //linq 

        public async Task<List<ProductDto>> GetProductsByCategoryId(int categoryId)
        {
            return await _repo.GetProductDtosByCategoryId(categoryId);
        }
    

        //public  Task<List<Product>> GetAllProduct() =>  _repo.GetAllProduct();
        public Task<List<Product>> GetAllGateProduct() => _repo.GetAllGateProduct();


        //public Task<int> ProductInsert(Product products) => _repo.ProductInsert(products);
        public Task<int> InsertProduct(Product product) => _repo.InsertProduct(product);



        ///------------------USer------------------------//

       public List<User> GetAllUsers()
        {
            return _repo.GetAllUsers();
        }

        public bool UpdateUser(User user)
        {
            return _repo.UpdateUser(user);
        }

      


        //public bool CreateUser(User user)
        //{
        //    return _repo.CreateUser(user);
        //}

       public bool DeleteUser(int userId)
        {
            return _repo.DeleteUser(userId);
        }

       public User GetUserById(int userId)
        {
            return _repo.GetUserById(userId);
        }


    }
}
