namespace SaludMed.Domain.Entities;

public class Diagnosis
{
    public int Id { get; set; }
    public int PatientRecordId { get; set; }
    public PatientRecord PatientRecord { get; set; } = null!;
    public string Diagnostico { get; set; } = string.Empty;
    public string Tratamiento { get; set; } = string.Empty;
    public string Observaciones { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
    public int MedicoId { get; set; }
    public User Medico { get; set; } = null!;
}
