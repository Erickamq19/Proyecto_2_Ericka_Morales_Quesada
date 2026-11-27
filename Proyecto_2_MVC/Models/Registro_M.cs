using System.ComponentModel.DataAnnotations;

namespace Proyecto_2_MVC.Models
{
    public class Registro_M
    {
        [Required(ErrorMessage ="Ingrese su nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su correo eletrónico")]
        [EmailAddress(ErrorMessage = "Ingrese el correo electrónico correctamente")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la contraseña")]
        [MinLength(8, ErrorMessage = "La contraseña debe tener un minímo de 8 caracteres")]
        public string Contrasena { get; set; } = string.Empty;
        [Required(ErrorMessage = "Debe seleccionar un rol")]
        public int IdRol { get; set; }
    }
}
