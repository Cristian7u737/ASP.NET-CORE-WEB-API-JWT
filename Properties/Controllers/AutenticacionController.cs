using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ASP.NET_6_CORE_WEB_API_REST.Models;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace ASP.NET_6_CORE_WEB_API_REST.Properties.Controllers
{
    // Especifica la ruta base para todas las acciones dentro de este controlador.
    [Route("api/[controller]")]
    // Este controlador es un controlador de API y debe aplicar comportamientos específicos de API.
    [ApiController]
    public class AutenticacionController : ControllerBase
    {
        // Obtener el Secret Key de appsettings.json
        private readonly string secretKey;

        // Constructor del controlador, recibe la configuración.
        public AutenticacionController(IConfiguration config)
        {
            // Obtener la llave de la configuración
            secretKey = config.GetSection("API_Settings").GetSection("secretKey").ToString();
        }

        // Método HTTP POST para validar la autenticación de un usuario.
        [HttpPost]
        [Route("Validar")]
        public IActionResult Validar([FromBody] UsuarioModel request)
        {
            // Validar que el usuario que se está autenticando tiene credenciales correctas.
            if (request.usuario == "cristian" && request.clave == "1234")
            {
                // Implementación de JWT

                // Convertir la secretKey en Bytes
                var keyBytes = Encoding.ASCII.GetBytes(secretKey);

                // Claims son solicitudes, se crea un nuevo objeto
                var claims = new ClaimsIdentity();

                // Agregar una solicitud de permisos al usuario autenticado.
                claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, request.usuario));

                // Configurar el descriptor de token con sus propiedades.
                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = claims, 

                    // Establecer la expiración del token a 5 minutos desde el tiempo actual.
                    Expires = DateTime.UtcNow.AddMinutes(5),

                    // Establecer las credenciales de firma utilizando la clave secreta y el algoritmo de firma.
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256Signature),
                };

                // Objeto para la manipulación de tokens
                var tokenHandler = new JwtSecurityTokenHandler();

                // Crear el token a partir del tokenDescriptor
                var tokenConfig = tokenHandler.CreateToken(tokenDescriptor);

                // Obtener el token creado
                string tokenCreado = tokenHandler.WriteToken(tokenConfig);

                // Retornar el token creado con un código de estado 200 OK
                return StatusCode(StatusCodes.Status200OK, new { token = tokenCreado });
            }
            else // Si el usuario no está autenticado 
            {
                // Retornar un código de estado 401 Unauthorized sin un token porque el usuario no está autenticado.
                return StatusCode(StatusCodes.Status401Unauthorized, new { token = "" });
            }
        }
    }
}
