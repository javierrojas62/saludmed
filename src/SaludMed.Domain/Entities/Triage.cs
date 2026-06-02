using SaludMed.Domain.Enums;

namespace SaludMed.Domain.Entities;

public class Triage
{
    public int Id { get; set; }
    public int PatientRecordId { get; set; }
    public PatientRecord PatientRecord { get; set; } = null!;
    public string MotivoConsulta { get; set; } = string.Empty;
    public TriageCategory Clasificacion { get; set; }
    public string Color => Clasificacion switch
    {
        TriageCategory.Emergencia    => "#DC2626",
        TriageCategory.UrgenciaMenor => "#D97706",
        TriageCategory.SinUrgencia   => "#059669",
        _ => "#64748B"
    };
    public int FrecuenciaCardiaca { get; set; }
    public string SaturacionOxigeno { get; set; } = string.Empty;
    public string PresionArterial { get; set; } = string.Empty;
    public string HGT { get; set; } = string.Empty;
    public DateTime FechaHora { get; set; } = DateTime.UtcNow;
    public int EnfermeroId { get; set; }
    public User Enfermero { get; set; } = null!;
}
