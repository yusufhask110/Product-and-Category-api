using ProductCategoryAPI.ModelDTO;

namespace ProductCategoryAPI.Service_Layer
{
    public interface IAuthServices 
    {
        Task<bool> Singup(User user);

        Task<User?> Login(string email, string password);
       



       
    }


}
