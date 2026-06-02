namespace SaludMed.Domain.Entities;

public class Patient
{
    public int Id { get; set; }
    public string DNI { get; set; } = string.Empty;
    public string NombreApellido { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public bool ObraSocial { get; set; }
    public string? ObraSocialNombre { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public int Edad => FechaNacimiento.Year <= 1900 ? 0 
        : DateTime.Today.Year - FechaNacimiento.Year
        - (DateTime.Today.DayOfYear < FechaNacimiento.DayOfYear ? 1 : 0);
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
    public ICollection<PatientRecord> Records { get; set; } = new List<PatientRecord>();
}
