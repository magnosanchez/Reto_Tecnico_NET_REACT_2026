
using System.ComponentModel.DataAnnotations;


namespace Pedidos.Application.DTOs
{
    public class LoginRequest
    {
        [Required(ErrorMessage = "El email es requerido.")]
        [EmailAddress(ErrorMessage = "El email no tiene un formato válido.")]
        public string Email { get; set; } = default!;

        [Required(ErrorMessage = "La contraseña es requerida.")]
        public string Password { get; set; } = default!;
    }

    public record LoginResponse(
        string Token,
        int ExpiresIn,
        string Email,
        string Nombre,
        string Rol
    );
}
