using _Services.Contracts;
using _Services.Models.User;
using Microsoft.AspNetCore.Mvc;

namespace API_Project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }


        // Get user by ID
        [HttpGet("{id:int}")]
        public IActionResult GetUserById(int id)
        {
            try
            {
                var user = _userService.GetUserById(id);
                return Ok(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found.");
            }
            catch (ApplicationException ex) when (ex.InnerException is KeyNotFoundException)
            {
                return NotFound("User not found.");
            }
            catch (ApplicationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetUserByEmail")]
        public IActionResult GetUserByEmail(string email)
        {
            try
            {
                var user = _userService.GetUserByEmail(email);
                return Ok(user);
            }
            catch (KeyNotFoundException)
            {
                return NotFound("User not found.");
            }
            catch (ApplicationException ex) when (ex.InnerException is KeyNotFoundException)
            {
                return NotFound("User not found.");
            }
            catch (ApplicationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // Create a new user
        [HttpPost]
        public IActionResult CreateUser([FromBody] User_Create _user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userService.CreateUser(_user);
            return Ok("User created successfully.");
        }

        // Update an existing user
        [HttpPut("UpdateById/{id}")]
        public IActionResult UpdateById(int id, [FromBody] User_Update _user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userService.UpdateUser(id, _user);
            return Ok("User updated successfully.");
        }

        [HttpPut("UpdateByEmail/{email}")]
        public IActionResult UpdateByEmail(string email, [FromBody] User_Update _user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _userService.UpdateUser(email, _user);
            return Ok("User updated successfully.");
        }

        // Delete a user by ID
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            _userService.DeleteUser(id);
            return Ok("User deleted successfully.");
        }

        [HttpDelete("email/{email}")]
        public IActionResult DeleteUser(string email)
        {
            _userService.DeleteUser(email);
            return Ok("User deleted successfully.");
        }

        // Authenticate user by email and password
        [HttpPost("authenticate")]
        public IActionResult AuthenticateUser([FromQuery] string email, [FromQuery] string password)
        {
            try
            {
                var user = _userService.AuthenticateUser(email, password);
                return Ok(user);
            }
            catch (UnauthorizedAccessException)
            {
                return Unauthorized("Invalid email or password.");
            }
            catch (ApplicationException ex) when (ex.InnerException is UnauthorizedAccessException)
            {
                return Unauthorized("Invalid email or password.");
            }
            catch (ApplicationException ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        // Update user's password
        [HttpPut("{userId}/password")]
        public IActionResult UpdateUserPassword(int userId, [FromBody] string newPassword)
        {
            _userService.UpdateUserPassword(userId, newPassword);
            return Ok("Password updated successfully.");
        }

        // Get user's properties
        [HttpGet("{userId}/properties")]
        public IActionResult GetUserProperties(int userId)
        {
            var properties = _userService.GetUserProperties(userId);
            return Ok(properties);
        }

        // Get user's favorites
        [HttpGet("{userId}/favorites")]
        public IActionResult GetUserFavorites(int userId)
        {
            var favorites = _userService.GetUserFavoritesProperty(userId);
            return Ok(favorites);
        }
    }
}
