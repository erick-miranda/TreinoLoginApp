using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TreinoLoginApp.API.Data;
using TreinoLoginApp.API.DTOs;
using TreinoLoginApp.API.Models;

namespace TreinoLoginApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDBContext _context;

        public UsuariosController(AppDBContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var usuarios = await _context.Usuarios.ToListAsync();

            List<UsuarioDTO> usuariosDTO = usuarios.Select(i => new UsuarioDTO(i)).ToList();

            if (usuariosDTO.Count == 0)
            {
                usuariosDTO.Add(new UsuarioDTO() { NomeCompleto = "Nenhum Usuário cadastrado.", Acessos = 0 });
            }

            return Ok(usuariosDTO);
        }

        [HttpPost]
        public async Task<IActionResult> Cadastrar(UsuarioCadastroDTO usuarioCadastro)
        {
            if (string.IsNullOrWhiteSpace(usuarioCadastro.Login)
               || string.IsNullOrWhiteSpace(usuarioCadastro.Senha)
               || string.IsNullOrWhiteSpace(usuarioCadastro.NomeCompleto)
               || string.IsNullOrWhiteSpace(usuarioCadastro.Email)
               )
                return BadRequest(new { mensagem = "Para efetuar o cadastrado todos os campos devem estar preenchidos." });

            var loginExiste = await _context.Usuarios
                .AnyAsync(x => x.Login == usuarioCadastro.Login);

            if (loginExiste)
                return BadRequest(new { mensagem = "Login já cadastrado." });

            UsuarioModel usuarioModel = new UsuarioModel();

            usuarioModel.Login = usuarioCadastro.Login;
            usuarioModel.Senha = BCrypt.Net.BCrypt.HashPassword(usuarioCadastro.Senha);     // Encriptando a senha
            usuarioModel.NomeCompleto = usuarioCadastro.NomeCompleto;
            usuarioModel.Email = usuarioCadastro.Email;
            usuarioModel.Acessos = 0;

            _context.Usuarios.Add(usuarioModel);
            await _context.SaveChangesAsync();

            return Ok(new { mensagem = "Usuário cadastrado com sucesso." });
        }
    }
}
