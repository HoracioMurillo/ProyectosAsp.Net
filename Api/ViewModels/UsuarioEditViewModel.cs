using System.ComponentModel.DataAnnotations;

namespace PortafolioNet.ViewModels
{
    public class UsuarioEditViewModel
    {
        public int Id { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Rol { get; set; }

        public bool Activo { get; set; }
    }
}
