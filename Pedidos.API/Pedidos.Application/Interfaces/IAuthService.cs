using Pedidos.Application.DTOs;
using Pedidos.Domain.Entities;

namespace Pedidos.Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default);
    }

    public interface ITokenService
    {
        (string Token, int ExpiresIn) GenerateToken(Usuario usuario);
    }

    /// <summary>
    /// Abstracción sobre el hashing de contraseñas para poder testear el AuthService
    /// sin depender de una implementación concreta (BCrypt, PBKDF2, etc).
    /// </summary>
    public interface IPasswordHasher
    {
        string Hash(string password);
        bool Verify(string password, string passwordHash);
    }
}
