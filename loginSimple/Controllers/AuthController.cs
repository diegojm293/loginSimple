
using loginSimple.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace loginSimple.Controllers

{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        [HttpPost("login")]
        public IActionResult Login([FromBody] UserLoginDto user)
        {
            // 1. Validación simulada (En producción iría a Base de Datos)
            if (user.Username == "admin" && user.Password == "1234")
            {
                // 2. Crear el Token
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.ASCII.GetBytes("ESTA_ES_UNA_CLAVE_MUY_SECRETA_Y_LARGA_PARA_SEGURIDAD");

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new Claim[]
                    {
                        new Claim(ClaimTypes.Name, user.Username)
                    }),
                    Expires = DateTime.UtcNow.AddHours(1), // El token expira en 1 hora
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                // 3. Retornar Token y Usuario
                return Ok(new { Token = tokenString, Username = user.Username });
            }

            return Unauthorized(new { message = "Usuario o contraseña incorrectos" });
        }
    }
}
