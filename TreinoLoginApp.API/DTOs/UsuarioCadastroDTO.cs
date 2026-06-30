namespace TreinoLoginApp.API.DTOs
{
    public class UsuarioCadastroDTO
    {
        public string Login { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
