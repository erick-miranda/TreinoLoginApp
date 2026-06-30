using TreinoLoginApp.API.Models;

namespace TreinoLoginApp.API.DTOs
{
    public class UsuarioDTO
    {
        public int ID { get; set; } = 0;
        public string Login { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Acessos { get; set; } = 0;

        public UsuarioDTO()
        {

        }

        public UsuarioDTO(UsuarioModel usuarioModel)
        {
            ID = usuarioModel.ID;
            Login = usuarioModel.Login;
            Senha = usuarioModel.Senha;
            NomeCompleto = usuarioModel.NomeCompleto;
            Email = usuarioModel.Email;
            Acessos = usuarioModel.Acessos;
        }
    }
}
