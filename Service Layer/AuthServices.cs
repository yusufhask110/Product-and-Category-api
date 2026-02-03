using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Repository;

namespace ProductCategoryAPI.Service_Layer
{
    public class AuthServices : IAuthServices
    {

        private readonly IAuthRepository _repo;

        public AuthServices(IAuthRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Singup(User user)
        {
            var result = await _repo.Singup(user);
            return result > 0;
        }

        public async Task<User?> Login(string email, string password)

        {
            return await _repo.Login(email, password);
        }

       
    }
}
