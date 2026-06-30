namespace TreinoLoginApp.API.Models
{
    public class UsuarioModel
    {
        public int ID { get; set; }
        public string Login { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
        public string NomeCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Acessos { get; set; }
    }
}
