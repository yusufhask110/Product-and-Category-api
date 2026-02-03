using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Repository;
using ProductCategoryAPI.Service_Layer;

namespace ProductCategoryAPI.MasterController
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {

        private readonly IAuthServices _service;
        private readonly IConfiguration _config;
        public AuthController(IAuthServices service, IConfiguration config)
        {
            _service = service;
            _config = config;
        }




        [HttpPost("signup")]
        public async Task<IActionResult> Signup([FromBody] User? user)
        {
            if (user == null)
            {
                user = new User();
            }

           
            if (string.IsNullOrWhiteSpace(user.Role))
            {
                user.Role = "User";  // default role
            }

           

            var success = await _service.Singup(user);

            if (success)
                return Ok(new { Message = "Signup successful" });

            return BadRequest(new { Message = "Signup failed" });
        }






        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            var user = await _service.Login(request.Email, request.Password);

            if (user == null)
            {
                return Unauthorized("Invalid email or password");
            }

            // ✅ Claims banate waqt Role bhi add karo
            var claims = new[]
            {
               
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.Email, user.Email),
        new Claim(ClaimTypes.Role, user.Role) // <-- yaha role aayega
    };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                
                role = user.Role,   
                userName = user.UserName
            });
        }

       





  

      
      






        
       



    }
}




