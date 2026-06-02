using SaludMed.Domain.Enums;

namespace SaludMed.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string NombreApellido { get; set; } = string.Empty;
    public string DNI { get; set; } = string.Empty;
    public string Categoria { get; set; } = string.Empty;
    public string Sexo { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string? Observaciones { get; set; }
    public UserRole Rol { get; set; }
    public bool PuedeCambiarClave { get; set; } = true;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
}
