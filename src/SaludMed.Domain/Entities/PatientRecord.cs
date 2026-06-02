using SaludMed.Domain.Enums;

namespace SaludMed.Domain.Entities;

public class PatientRecord
{
    public int Id { get; set; }
    public int PatientId { get; set; }
    public Patient Patient { get; set; } = null!;
    public DateTime FechaLlegada { get; set; } = DateTime.UtcNow;
    public DateTime? FechaAtencion { get; set; }
    public PatientStatus Estado { get; set; } = PatientStatus.EnEspera;
    public int? RecepcionistaId { get; set; }
    public User? Recepcionista { get; set; }
    public Triage? Triage { get; set; }
    public Diagnosis? Diagnosis { get; set; }
}
