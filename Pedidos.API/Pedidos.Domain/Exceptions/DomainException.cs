

namespace Pedidos.Domain.Exceptions
{
    /// <summary>
    /// Excepción lanzada cuando se viola una regla de negocio del dominio.
    /// Se traduce a HTTP 400 (Bad Request) en la capa de API.
    /// </summary>
    public class DomainException : Exception
    {
        public DomainException(string message) : base(message) { }
    }

    /// <summary>
    /// Excepción lanzada cuando una entidad no se encuentra.
    /// Se traduce a HTTP 404 (Not Found) en la capa de API.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }

        public static NotFoundException Pedido(int id) => new($"No se encontró el pedido con Id {id}.");
    }

    /// <summary>
    /// Excepción lanzada cuando se viola una regla de unicidad (ej: número de pedido duplicado).
    /// Se traduce a HTTP 409 (Conflict) en la capa de API.
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    /// <summary>
    /// Excepción lanzada cuando las credenciales de autenticación son inválidas.
    /// Se traduce a HTTP 401 (Unauthorized) en la capa de API.
    /// </summary>
    public class AuthenticationException : Exception
    {
        public AuthenticationException(string message) : base(message) { }
    }
}
