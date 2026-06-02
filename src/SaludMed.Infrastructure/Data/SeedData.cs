using Microsoft.EntityFrameworkCore;
using SaludMed.Domain.Entities;
using SaludMed.Domain.Enums;

namespace SaludMed.Infrastructure.Data;

public static class SeedData
{
    public static async Task InitializeAsync(AppDbContext db)
    {
        await db.Database.EnsureCreatedAsync();

        if (!await db.Users.AnyAsync())
        {
            var admin = new User
            {
                NombreApellido = "Administrador General",
                DNI = "00000000",
                Categoria = "Administrativo",
                Sexo = "N/E",
                Usuario = "admin",
                Clave = BCrypt.Net.BCrypt.HashPassword("SaludMed2026!"),
                Rol = UserRole.Admin,
                PuedeCambiarClave = true,
                FechaCreacion = DateTime.UtcNow
            };
            db.Users.Add(admin);
        }

        if (!await db.DiagnosisTemplates.AnyAsync())
        {
            var templates = new List<DiagnosisTemplate>
            {
                new() { Nombre = "Hipertensión arterial", Descripcion = "Presión arterial elevada crónica" },
                new() { Nombre = "Diabetes mellitus tipo 2", Descripcion = "Trastorno metabólico" },
                new() { Nombre = "Infección respiratoria aguda", Descripcion = "Infección de vías respiratorias" },
                new() { Nombre = "Gastroenteritis", Descripcion = "Infección gastrointestinal" },
                new() { Nombre = "Lumbalgia", Descripcion = "Dolor lumbar inespecífico" },
                new() { Nombre = "Cefalea tensional", Descripcion = "Dolor de cabeza por tensión" },
                new() { Nombre = "Faringitis aguda", Descripcion = "Inflamación de la faringe" },
                new() { Nombre = "Otitis media", Descripcion = "Infección del oído medio" },
                new() { Nombre = "Conjuntivitis", Descripcion = "Inflamación de la conjuntiva" },
                new() { Nombre = "Dermatitis", Descripcion = "Inflamación de la piel" },
                new() { Nombre = "Fractura", Descripcion = "Fractura ósea traumática" },
                new() { Nombre = "Intoxicación alimentaria", Descripcion = "Infección por alimentos contaminados" },
                new() { Nombre = "Crisis asmática", Descripcion = "Ataque de asma agudo" },
                new() { Nombre = "Infección urinaria", Descripcion = "Infección del tracto urinario" },
                new() { Nombre = "Ansiedad generalizada", Descripcion = "Trastorno de ansiedad" },
            };
            db.DiagnosisTemplates.AddRange(templates);
        }

        await db.SaveChangesAsync();
    }
}
