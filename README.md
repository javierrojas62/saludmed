# SaludMed - Sistema de Gestión Clínica

Aplicación web Blazor Server para la gestión de pacientes, triage, diagnósticos y trazabilidad mediante blockchain en un centro de salud.

## Tecnologías

- **.NET 10** (Blazor Server Interactive)
- **PostgreSQL 16**
- **Entity Framework Core**
- **MudBlazor** (UI)
- **BCrypt** (hash de contraseñas)
- **Blockchain** (auditoría inmutable de registros)
- **Docker / Docker Compose**

## Requisitos

- **Opción A (recomendada):** Docker + Docker Compose
- **Opción B:** .NET 10 SDK + PostgreSQL 16

## Cómo ejecutar la app

### Opción A: Con Docker (recomendada)

```bash
cd /home/javier-rojas/Escritorio/Seguridad\ en\ Aplicaciones\ Web/SaludMed

# Construir e iniciar contenedores
docker compose up -d

# Ver logs
docker compose logs -f app

# Detener
docker compose down
```

La app estará disponible en **http://localhost:5000**

### Opción B: Sin Docker (requiere .NET 10 SDK)

```bash
# 1. Iniciar PostgreSQL y crear la base de datos "saludmed"
# 2. Configurar la conexión en appsettings.Development.json

# 3. Ejecutar la aplicación
cd src/SaludMed.Web
dotnet run
```

## Cómo probar la app

### Credenciales por defecto

| Usuario | Contraseña     | Rol   |
|---------|---------------|-------|
| admin   | SaludMed2026! | Admin |

### Funcionalidades principales

1. **Login** - Autenticación con cookies
2. **Dashboard** - Panel principal con resumen de actividad
3. **Pacientes** - ABM (alta, baja, modificación) de pacientes
4. **Triages** - Registro de enfermería con signos vitales
5. **Diagnósticos** - Diagnósticos médicos con plantillas predefinidas
6. **Blockchain** - Visualización de la cadena de bloques con auditoría
7. **Usuarios** - Gestión de usuarios del sistema

### Rutas de la aplicación

| Ruta              | Descripción                    |
|-------------------|--------------------------------|
| `/login`          | Inicio de sesión               |
| `/dashboard`      | Panel principal                |
| `/patients`       | Gestión de pacientes           |
| `/triage`         | Registro de triage             |
| `/diagnosis`      | Diagnósticos médicos           |
| `/blockchain`     | Cadena de bloques (auditoría)  |
| `/users`          | Administración de usuarios     |
| `/logout`         | Cerrar sesión                  |

## Estructura del proyecto

```
SaludMed/
├── docker-compose.yml        # Orquestación de contenedores
├── Dockerfile                # Imagen de la aplicación
├── deploy.sh                 # Script de despliegue automatizado
├── .env                      # Variables de entorno
└── src/
    ├── SaludMed.Domain/      # Entidades, enumeraciones, interfaces
    ├── SaludMed.Infrastructure/  # EF Core, Blockchain, servicios
    └── SaludMed.Web/         # Blazor Server, páginas, componentes
```

## Comandos útiles (Docker)

```bash
# Ver logs de la app
docker compose logs -f app

# Ver logs de la base de datos
docker compose logs -f db

# Reiniciar la app
docker compose restart app

# Detener y limpiar volúmenes
docker compose down -v

# Reconstruir sin caché
docker compose build --no-cache
```

## Licencia

Uso académico - Proyecto de Seguridad en Aplicaciones Web.
