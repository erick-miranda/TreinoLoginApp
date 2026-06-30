using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TreinoLoginApp.API.Data;
using TreinoLoginApp.API.DTOs;
using TreinoLoginApp.API.Models;

namespace TreinoLoginApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDBContext _Context;
        private readonly IConfiguration _Configuration;

        public AuthController(AppDBContext context, IConfiguration configuration)
        {
            _Context = context;
            _Configuration = configuration;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO request)
        {
            if (string.IsNullOrWhiteSpace(request.Login))
                return BadRequest(new { mensagem = "Usuário não informado." });

            if (string.IsNullOrWhiteSpace(request.Senha))
                return BadRequest(new { mensagem = "Senha não informada." });


            var usuario = await _Context.Usuarios
                .FirstOrDefaultAsync(x => x.Login == request.Login);

            if (usuario == null)
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

            if (!BCrypt.Net.BCrypt.Verify(request.Senha, usuario.Senha))
                return Unauthorized(new { mensagem = "Usuário ou senha inválidos." });

            usuario.Acessos++;
            await _Context.SaveChangesAsync();

            var token = GerarToken(usuario);

            return Ok(new LoginResponseDTO
            {
                Token = token,
                NomeCompleto = usuario.NomeCompleto,
                Email = usuario.Email,
                Acessos = usuario.Acessos
            });
        }

        private string GerarToken(UsuarioModel usuario)
        {
            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, usuario.ID.ToString()),
            new Claim(ClaimTypes.Name, usuario.NomeCompleto),
            new Claim(ClaimTypes.Email, usuario.Email)
        };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_Configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _Configuration["Jwt:Issuer"],
                audience: _Configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
