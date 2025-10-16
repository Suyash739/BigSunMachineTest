using System.IdentityModel.Tokens.Jwt;
using System.Net.Mail;
using System.Net;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using BigSunWorldMachineTest.Models;
using BigSunWorldMachineTest.DTO;

namespace BigSunWorldMachineTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly BigSunBooksDbContext db;
        private readonly IConfiguration _config;

        public AuthController(BigSunBooksDbContext db, IConfiguration _config) { this.db = db; this._config = _config; }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.Role, user.Role),                           
            new Claim(ClaimTypes.Email, user.Email),             
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) 
        };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpireMinutes"])),
                signingCredentials: creds
            );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        [HttpPost]
        [Route("Register")]
        public IActionResult Register(DtoLogin login)
        {
            if (!ModelState.IsValid) return BadRequest();
            
            if (db.Users.Any(x => x.Email == login.Email && x.Password == login.Password))
            {
                return Ok("Email already exist");
            }
            var userdata = new User() { Email = login.Email, Password = login.Password, Role = login.Role };

            db.Users.Add(userdata);
            db.SaveChanges();
            return Ok("user added");
        }

        [HttpPost("JWTlogin")]
        public async Task<IActionResult> Login(DtoLoginNew login)
        {
            if (!ModelState.IsValid) return BadRequest();

            var user = await db.Users
                .FirstOrDefaultAsync(u => u.Email == login.Email && u.Password == login.Password);

            if (user == null)
                return Unauthorized();

            var token = GenerateJwtToken(user);
            return Ok(new { token });
        }
    }
}
