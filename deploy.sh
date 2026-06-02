#!/usr/bin/env bash
set -e

# ============================================================
#  SaludMed - Script de Despliegue Automático con Docker
#  Versión: 1.0.0
#  Requisitos: Docker + Docker Compose
#  Uso: chmod +x deploy.sh && ./deploy.sh
# ============================================================

COLOR_RESET="\033[0m"
COLOR_GREEN="\033[32m"
COLOR_YELLOW="\033[33m"
COLOR_CYAN="\033[36m"
COLOR_RED="\033[31m"
COLOR_BOLD="\033[1m"

echo -e "${COLOR_CYAN}${COLOR_BOLD}"
echo "╔═══════════════════════════════════════════════╗"
echo "║           SaludMed - Despliegue               ║"
echo "║     Sistema de Gestión Clínica                ║"
echo "╚═══════════════════════════════════════════════╝"
echo -e "${COLOR_RESET}"

# ---- Verificar prerequisitos ----
echo -e "${COLOR_YELLOW}[1/5] Verificando prerequisitos...${COLOR_RESET}"

if ! command -v docker &> /dev/null; then
    echo -e "${COLOR_RED}ERROR: Docker no está instalado.${COLOR_RESET}"
    echo "Instalación: https://docs.docker.com/engine/install/"
    exit 1
fi
echo "  ✓ Docker: $(docker --version)"

if ! command -v docker-compose &> /dev/null && ! docker compose version &> /dev/null; then
    echo -e "${COLOR_RED}ERROR: Docker Compose no está instalado.${COLOR_RESET}"
    exit 1
fi
echo "  ✓ Docker Compose: $(docker compose version --short 2>/dev/null || docker-compose --version)"

# ---- Configurar variables de entorno ----
echo -e "${COLOR_YELLOW}[2/5] Configurando entorno...${COLOR_RESET}"

DB_PASS="${DB_PASSWORD:-SaludMed2026!}"
APP_PORT="${PORT:-5000}"

export DB_PASSWORD="$DB_PASS"
export PORT="$APP_PORT"

echo "  ✓ Puerto: $APP_PORT"
echo "  ✓ Base de datos: PostgreSQL 16"

# ---- Detener instancias previas ----
echo -e "${COLOR_YELLOW}[3/5] Deteniendo instancias previas (si existen)...${COLOR_RESET}"
docker compose down --remove-orphans 2>/dev/null || true
echo "  ✓ OK"

# ---- Construir e iniciar contenedores ----
echo -e "${COLOR_YELLOW}[4/5] Construyendo e iniciando contenedores...${COLOR_RESET}"
echo "  Esto puede tomar varios minutos la primera vez (descarga SDK + NuGet)"
echo ""

docker compose build --no-cache
docker compose up -d

echo ""
echo -e "  ${COLOR_GREEN}✓ Contenedores iniciados${COLOR_RESET}"

# ---- Esperar a que la app esté lista ----
echo -e "${COLOR_YELLOW}[5/5] Esperando a que la aplicación esté lista...${COLOR_RESET}"

MAX_RETRIES=30
RETRY_COUNT=0
APP_URL="http://localhost:${APP_PORT}"

while [ $RETRY_COUNT -lt $MAX_RETRIES ]; do
    if curl -s -o /dev/null -w "%{http_code}" "$APP_URL" 2>/dev/null | grep -q "200\|302"; then
        echo -e "  ${COLOR_GREEN}✓ Aplicación lista${COLOR_RESET}"
        break
    fi
    RETRY_COUNT=$((RETRY_COUNT + 1))
    printf "  Esperando... (%d/%d)\r" "$RETRY_COUNT" "$MAX_RETRIES"
    sleep 2
done

if [ $RETRY_COUNT -eq $MAX_RETRIES ]; then
    echo -e "\n  ${COLOR_YELLOW}⚠ La app aún puede estar iniciando (seed de BD). Revise los logs:${COLOR_RESET}"
    echo "    docker compose logs -f app"
fi

echo ""
echo -e "${COLOR_GREEN}${COLOR_BOLD}╔══════════════════════════════════════════════════════╗"
echo "║            ¡Despliegue Completado!                     ║"
echo "╠══════════════════════════════════════════════════════╣"
echo "║                                                      ║"
echo "║  ${COLOR_CYAN}App:${COLOR_GREEN}  $APP_URL${COLOR_GREEN}                    ║"
echo "║                                                      ║"
echo "║  ${COLOR_YELLOW}Credenciales por defecto:${COLOR_GREEN}                           ║"
echo "║    Usuario:  ${COLOR_BOLD}admin${COLOR_GREEN}                                   ║"
echo "║    Clave:    ${COLOR_BOLD}SaludMed2026!${COLOR_GREEN}                             ║"
echo "║                                                      ║"
echo "║  ${COLOR_CYAN}Comandos útiles:${COLOR_GREEN}                                    ║"
echo "║    docker compose logs -f app    (ver logs)           ║"
echo "║    docker compose down           (detener)             ║"
echo "║    docker compose restart app    (reiniciar)           ║"
echo "╚══════════════════════════════════════════════════════╝${COLOR_RESET}"
echo ""
