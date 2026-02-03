using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductCategoryAPI.ModelDTO;
using ProductCategoryAPI.Service_Layer;

namespace ProductCategoryAPI.MasterController
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {

        private readonly IMasterServiecs _service;

        public UserController(IMasterServiecs service)
        {
            _service = service;
        }
    


    //-------- user---//

    [HttpGet("GetAllUsers")]
        [Authorize(Roles = "SuperAdmin,Admin")]

        public IActionResult GetAllUsers()
        {
            var users = _service.GetAllUsers();
            return Ok(users);
        }



        //
        //[HttpPost("CreateUser")]
        //[Authorize]
        //public IActionResult CreateUser([FromBody] User user)
        //{
        //    bool created = _service.CreateUser(user);
        //    if (created) return Ok(new { message = "User created successfully" });
        //    return BadRequest(new { message = "User creation failed" });
        //}


        [HttpPut("UpdateUser/{id}")]
        [Authorize]  // ✅ User must be logged in
        public IActionResult UpdateUser(int id, [FromBody] UserDto dto)
        {
            // ✅ Current logged-in user role nikaalo
            var currentUserRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

            if (currentUserRole == null)
                return Unauthorized(new { message = "Role not found" });

            // ✅ Role-based validation
            if (currentUserRole == "Admin" && dto.Role != "User")
            {
                return Forbid("Admin can only assign User role");
            }

            // SuperAdmin koi restriction nahi (User + Admin dono assign kar sakta hai)
            // Map DTO -> User (backend full model)
            User user = new User
            {
                UserId = id,
                UserName = dto.UserName,
                Email = dto.Email,
                Role = dto.Role
            };

            bool updated = _service.UpdateUser(user);
            if (updated)
                return Ok(new { message = "User updated successfully" });

            return NotFound(new { message = "User not found" });
        }



        [HttpDelete("DeleteUser/{id}")]
        [Authorize(Roles = "SuperAdmin,Admin")]
        public IActionResult DeleteUser(int id)
        {
            bool deleted = _service.DeleteUser(id);

            if (deleted)
                return Ok(new { message = "User deleted successfully" });
            else
                return NotFound(new { message = "User not found" });
        }


        [HttpGet("GetUserById/{id}")]
        [Authorize]
        public IActionResult GetUserById(int id)
        {
            var user = _service.GetUserById(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }
    }
}
