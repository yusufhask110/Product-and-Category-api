using ProductCategoryAPI.ModelDTO;

namespace ProductCategoryAPI.Repository
{
    public interface IAuthRepository
    {

        Task<int> Singup(User user);



        Task<User?> Login(string email, string password);

       

    }
}
