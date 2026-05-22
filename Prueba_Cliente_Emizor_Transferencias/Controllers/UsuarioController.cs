using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Model.Domain.Entidades;
using Model.Domain.Entidades.Usuario_Info;
using Model.Domain.Helpers;
using Model.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Prueba_Cliente_Emizor_Transferencias.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IRepository<Usuario> _usuarioRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public UsuarioController(
            IRepository<Usuario> usuarioRepository,
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var usuarios = await _usuarioRepository.Query().ToListAsync();
                return StatusCode(200, usuarios);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var usuario = await _usuarioRepository.GetByIdAsync(id);
                if (usuario == null)
                {
                    return NotFound($"Usuario con ID {id} no encontrado.");
                }
                return StatusCode(200, $"Usuario encontrado: {usuario.Email}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        public class UsuarioCreateRequest
        {
            public required string name { get; set; }
            public required string last_name { get; set; }
            public required string Email { get; set; }
            public required string Password { get; set; }
            public Type_Of_Document type_Of_Document { get; set; }
            public required string Document_Number { get; set; }

        }

        public class LoginRequest
        {
            public required string Email { get; set; }
            public required string Password { get; set; }

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create(UsuarioCreateRequest request)
        {
            try
            {
                if (request == null)
                {
                    return BadRequest("El objeto Usuario no puede ser nulo.");
                }

                var usuario = new Usuario
                {
                    Name = request.name,
                    Last_Name = request.last_name,
                    Email = request.Email,
                    Password = PasswordHasher.HashPassword(request.Password),
                    Type_Of_Document = request.type_Of_Document,
                    Document_Number = request.Document_Number
                };


                await _usuarioRepository.AddAsync(usuario);

                await _unitOfWork.SaveChangesAsync();

                return StatusCode(201,$"Usuario Creado correctamente: {usuario.Email}");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }


        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                if (request is null)
                {
                    return BadRequest("El cuerpo de la solicitud es requerido.");
                }

                var existingUser = await _usuarioRepository.FirstOrDefaultAsync(u => u.Email == request.Email);

                if (existingUser == null || !PasswordHasher.VerifyPassword(request.Password, existingUser.Password))
                {
                    return Unauthorized("Credenciales inválidas.");
                }

                var expiresInMinutes = int.TryParse(_configuration["Jwt:ExpirationMinutes"], out var minutes)
                    ? minutes
                    : 60;

                var token = GenerateJwtToken(existingUser, expiresInMinutes);

                return Ok(new
                {
                    AccessToken = token,
                    TokenType = "Bearer",
                    ExpiresInMinutes = expiresInMinutes,
                    Usuario = new
                    {
                        existingUser.ID_Usuario,
                        existingUser.Name,
                        existingUser.Last_Name,
                        existingUser.Email
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private string GenerateJwtToken(Usuario usuario, int expiresInMinutes)
        {
            var jwtKey = _configuration["Jwt:Key"];
            var jwtIssuer = _configuration["Jwt:Issuer"];
            var jwtAudience = _configuration["Jwt:Audience"];

            if (string.IsNullOrWhiteSpace(jwtKey) || string.IsNullOrWhiteSpace(jwtIssuer) || string.IsNullOrWhiteSpace(jwtAudience))
            {
                throw new InvalidOperationException("JWT configuration is missing. Please verify Jwt:Key, Jwt:Issuer and Jwt:Audience.");
            }

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, usuario.ID_Usuario.ToString()),
                new(JwtRegisteredClaimNames.Email, usuario.Email),
                new("name", usuario.Name ?? string.Empty),
                new("last_name", usuario.Last_Name ?? string.Empty),
                new(ClaimTypes.Role, ResolveRoleByEmail(usuario.Email)),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: jwtIssuer,
                audience: jwtAudience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private string ResolveRoleByEmail(string email)
        {
            var adminEmailsRaw = _configuration["Jwt:AdminEmails"];
            if (string.IsNullOrWhiteSpace(adminEmailsRaw))
            {
                return "user";
            }

            var adminEmails = adminEmailsRaw
                .Split(',', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

            return adminEmails.Any(adminEmail =>
                adminEmail.Equals(email, StringComparison.OrdinalIgnoreCase))
                ? "admin"
                : "user";
        }


    }
}
