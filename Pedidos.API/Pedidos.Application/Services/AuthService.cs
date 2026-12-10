using Microsoft.Extensions.Logging;
using Pedidos.Application.DTOs;
using Pedidos.Application.Interfaces;
using Pedidos.Domain.Exceptions;
using Pedidos.Domain.Interfaces;

namespace Pedidos.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenService _tokenService;
        private readonly ILogger<AuthService> _logger;

        public AuthService(
            IUsuarioRepository usuarioRepository,
            IPasswordHasher passwordHasher,
            ITokenService tokenService,
            ILogger<AuthService> logger)
        {
            _usuarioRepository = usuarioRepository;
            _passwordHasher = passwordHasher;
            _tokenService = tokenService;
            _logger = logger;
        }

        public async Task<LoginResponse> LoginAsync(LoginRequest request, CancellationToken ct = default)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(request.Email, ct);

            // Mensaje genérico intencional: no revelar si el email existe o no (previene user enumeration)
            if (usuario is null || !_passwordHasher.Verify(request.Password, usuario.PasswordHash))
            {
                _logger.LogWarning("Intento de login fallido para {Email}", request.Email);
                throw new AuthenticationException("Credenciales inválidas.");
            }

            var (token, expiresIn) = _tokenService.GenerateToken(usuario);

            _logger.LogInformation("Login exitoso para {Email}", request.Email);

            return new LoginResponse(token, expiresIn, usuario.Email, usuario.Nombre, usuario.Rol);
        }
    }

}
