using Microsoft.AspNetCore.Mvc;
using SafeVaultFinal.Data;
using SafeVaultFinal.Models;
using SafeVaultFinal.Utils;
using SafeVaultFinal.Services;
using Microsoft.AspNetCore.Authentication;
using System.Data;
using AuthenticationService = SafeVaultFinal.Services.AuthenticationService;

namespace SafeVaultFinal.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SubmitController : ControllerBase
    {
        private readonly UserRepository _repo;
        private readonly AuthenticationService _auth;

        public SubmitController(UserRepository repo, AuthenticationService auth)
        {
            _repo = repo;
            _auth = auth;
        }

        [HttpPost("register")]
        public IActionResult Register([FromForm] UserModel model, [FromForm] string password)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            string username = InputSanitizer.Sanitize(model.Username);
            string email = InputSanitizer.Sanitize(model.Email);

            string passwordHash = _auth.HashPassword(password);

            var user = new AuthUser
            {
                Username = username,
                Email = email,
                PasswordHash = passwordHash,
                Role = Role.User
            };

            _repo.InsertUser(user);

            return Ok("User registered successfully.");
        }

        [HttpPost("login")]
        public IActionResult Login([FromForm] string username, [FromForm] string password)
        {
            username = InputSanitizer.Sanitize(username);

            var user = _repo.GetUser(username);
            if (user == null)
                return Unauthorized("Invalid username or password");

            bool valid = _auth.VerifyPassword(password, user.PasswordHash);
            if (!valid)
                return Unauthorized("Invalid username or password");

            return Ok($"Welcome {InputSanitizer.EncodeForHtml(username)}");
        }
    }
}
