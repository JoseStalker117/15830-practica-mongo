# Docker - RetoSeguridadConsole

## Descripción

Este proyecto incluye configuración completa de Docker para ejecutar RetoSeguridadConsole con MongoDB en contenedores. La configuración incluye entornos de producción y desarrollo.

## Estructura de Archivos

```
├── Dockerfile                    # Imagen principal de la aplicación
├── docker-compose.yml           # Orquestación de producción
├── docker-compose.dev.yml       # Orquestación de desarrollo
├── .dockerignore                # Archivos excluidos del build
├── mongo-init/                  # Scripts de inicialización de MongoDB
│   └── init.js                  # Script de inicialización
└── DOCKER_README.md             # Este archivo
```

## Requisitos Previos

- Docker Desktop 20.10+
- Docker Compose 2.0+
- Al menos 4GB de RAM disponible
- Puertos disponibles: 27017, 5000, 8081

## Configuración Rápida

### 1. Clonar y Navegar al Proyecto

```bash
git clone <repository-url>
cd reto_consola_mongo
```

### 2. Ejecutar en Producción

```bash
# Construir y ejecutar todos los servicios
docker-compose up -d

# Ver logs
docker-compose logs -f

# Verificar estado
docker-compose ps
```

### 3. Ejecutar en Desarrollo

```bash
# Construir y ejecutar en modo desarrollo
docker-compose -f docker-compose.dev.yml up -d

# Ver logs de desarrollo
docker-compose -f docker-compose.dev.yml logs -f reto-app
```

## Servicios Incluidos

### 🚀 RetoSeguridadConsole App
- **Puerto**: 5000 (HTTP), 5001 (HTTPS en desarrollo)
- **Imagen**: Construida desde Dockerfile
- **Características**: 
  - API REST con contraseñas seguras BCrypt
  - Autenticación de usuarios
  - Gestión de roles y permisos

### 🗄️ MongoDB
- **Puerto**: 27017
- **Imagen**: mongo:6.0
- **Características**:
  - Base de datos principal
  - Autenticación habilitada
  - Inicialización automática con usuarios de prueba
  - Persistencia de datos

### 🌐 MongoDB Express
- **Puerto**: 8081
- **Imagen**: mongo-express:latest
- **Características**:
  - Interfaz web para administrar MongoDB
  - Credenciales: admin/admin123
  - Acceso: http://localhost:8081

### 🔴 Redis (Solo Desarrollo)
- **Puerto**: 6379
- **Imagen**: redis:7-alpine
- **Características**:
  - Caché en memoria
  - Persistencia habilitada

## Variables de Entorno

### Producción (docker-compose.yml)
```yaml
environment:
  mongoConn: mongodb://admin:admin123@mongodb:27017
  dbName: retodb
  ENCRYPTION_KEY: ProductionKey32CharactersLong123456
  ENCRYPTION_IV: ProductionIV16Chars
  ASPNETCORE_ENVIRONMENT: Production
  ASPNETCORE_URLS: http://+:5000
```

### Desarrollo (docker-compose.dev.yml)
```yaml
environment:
  mongoConn: mongodb://admin:admin123@mongodb:27017
  dbName: retodb
  ENCRYPTION_KEY: DevKey32CharactersLong123456789
  ENCRYPTION_IV: DevIV16Chars123
  ASPNETCORE_ENVIRONMENT: Development
  ASPNETCORE_URLS: http://+:5000;https://+:5001
```

## Comandos Útiles

### Gestión de Contenedores

```bash
# Iniciar servicios
docker-compose up -d

# Detener servicios
docker-compose down

# Reiniciar servicios
docker-compose restart

# Ver logs de un servicio específico
docker-compose logs -f reto-app

# Ejecutar comando en contenedor
docker-compose exec reto-app dotnet --version
```

### Desarrollo

```bash
# Modo desarrollo con hot reload
docker-compose -f docker-compose.dev.yml up -d

# Ver logs de desarrollo
docker-compose -f docker-compose.dev.yml logs -f reto-app

# Ejecutar pruebas en contenedor
docker-compose -f docker-compose.dev.yml exec reto-app dotnet test
```

### Base de Datos

```bash
# Conectar a MongoDB
docker-compose exec mongodb mongosh -u admin -p admin123

# Ver logs de MongoDB
docker-compose logs -f mongodb

# Backup de la base de datos
docker-compose exec mongodb mongodump --out /backup
```

### Limpieza

```bash
# Eliminar contenedores y redes
docker-compose down

# Eliminar contenedores, redes y volúmenes
docker-compose down -v

# Eliminar imágenes
docker-compose down --rmi all

# Limpiar todo (¡CUIDADO!)
docker system prune -a --volumes
```

## Estructura de Redes

### Producción
- **Subnet**: 172.20.0.0/16
- **Servicios**: reto-app, mongodb, mongo-express

### Desarrollo
- **Subnet**: 172.21.0.0/16
- **Servicios**: reto-app, mongodb, mongo-express, redis

## Volúmenes

### MongoDB
- **Nombre**: mongodb_data (producción) / mongodb_data_dev (desarrollo)
- **Propósito**: Persistencia de datos de MongoDB
- **Ubicación**: /data/db

### Redis (Desarrollo)
- **Nombre**: redis_data_dev
- **Propósito**: Persistencia de datos de Redis
- **Ubicación**: /data

## Health Checks

### MongoDB
```yaml
healthcheck:
  test: ["CMD", "mongosh", "--eval", "db.adminCommand('ping')"]
  interval: 30s
  timeout: 10s
  retries: 3
```

### RetoSeguridadConsole
```yaml
healthcheck:
  test: ["CMD", "curl", "-f", "http://localhost:5000/health"]
  interval: 30s
  timeout: 10s
  retries: 3
  start_period: 40s
```

## Inicialización de MongoDB

El script `mongo-init/init.js` se ejecuta automáticamente al iniciar MongoDB por primera vez:

- Crea la base de datos `retodb`
- Crea la colección `users` con validación
- Crea índices para optimizar consultas
- Inserta usuarios de prueba:
  - **admin** (admin123) - roles: admin, user
  - **testuser** (test123) - roles: user

## Solución de Problemas

### Contenedor No Inicia
```bash
# Ver logs detallados
docker-compose logs -f

# Verificar estado de salud
docker-compose ps

# Verificar recursos del sistema
docker stats
```

### Problemas de Conexión a MongoDB
```bash
# Verificar que MongoDB esté ejecutándose
docker-compose exec mongodb mongosh --eval "db.adminCommand('ping')"

# Verificar credenciales
docker-compose exec mongodb mongosh -u admin -p admin123
```

### Problemas de Puertos
```bash
# Verificar puertos en uso
netstat -tulpn | grep :5000
netstat -tulpn | grep :27017

# Cambiar puertos en docker-compose.yml si es necesario
```

### Problemas de Memoria
```bash
# Verificar uso de memoria
docker stats

# Ajustar límites en docker-compose.yml
services:
  reto-app:
    deploy:
      resources:
        limits:
          memory: 1G
        reservations:
          memory: 512M
```

## Seguridad

### 🔐 Cambiar Credenciales por Defecto

**IMPORTANTE**: Cambiar las credenciales por defecto en producción:

```yaml
environment:
  MONGO_INITDB_ROOT_USERNAME: tu_usuario_seguro
  MONCO_INITDB_ROOT_PASSWORD: tu_contraseña_segura
  ENCRYPTION_KEY: TuClaveDeEncriptacion32Caracteres
  ENCRYPTION_IV: TuIV16Caracteres
```

### 🛡️ Configuraciones de Seguridad

```yaml
# En producción, considerar:
services:
  mongodb:
    security_opt:
      - no-new-privileges:true
    read_only: false
    tmpfs:
      - /tmp
      - /var/run
      - /var/lock
      - /var/run/lock
      - /var/lib/apt
      - /var/lib/dpkg
```

## Monitoreo

### Logs Centralizados
```bash
# Ver todos los logs
docker-compose logs -f

# Filtrar por servicio
docker-compose logs -f reto-app | grep ERROR

# Exportar logs
docker-compose logs > logs.txt
```

### Métricas del Sistema
```bash
# Estadísticas en tiempo real
docker stats

# Uso de recursos
docker system df
```

## Escalabilidad

### Escalar Servicios
```bash
# Escalar la aplicación
docker-compose up -d --scale reto-app=3

# Escalar MongoDB (requiere configuración adicional)
docker-compose up -d --scale mongodb=3
```

### Load Balancer
Para producción, considerar agregar un load balancer (nginx, haproxy) delante de múltiples instancias de la aplicación.

## Backup y Restauración

### Backup de MongoDB
```bash
# Crear backup
docker-compose exec mongodb mongodump --out /backup/$(date +%Y%m%d_%H%M%S)

# Restaurar backup
docker-compose exec mongodb mongorestore /backup/20241201_143022/
```

### Backup de Volúmenes
```bash
# Backup de volumen MongoDB
docker run --rm -v reto_consola_mongo_mongodb_data:/data -v $(pwd):/backup alpine tar czf /backup/mongodb_backup.tar.gz -C /data .

# Restaurar volumen
docker run --rm -v reto_consola_mongo_mongodb_data:/data -v $(pwd):/backup alpine tar xzf /backup/mongodb_backup.tar.gz -C /data
```

## Integración Continua

### GitHub Actions
```yaml
name: Build and Test
on: [push, pull_request]
jobs:
  test:
    runs-on: ubuntu-latest
    steps:
      - uses: actions/checkout@v3
      - name: Build and Test
        run: |
          docker-compose -f docker-compose.dev.yml up -d
          docker-compose -f docker-compose.dev.yml exec reto-app dotnet test
```

## Conclusión

Esta configuración de Docker proporciona un entorno completo y profesional para ejecutar RetoSeguridadConsole. Incluye:

- ✅ Entornos separados para producción y desarrollo
- ✅ Base de datos MongoDB con persistencia
- ✅ Interfaz web para administrar MongoDB
- ✅ Health checks y monitoreo
- ✅ Configuración de seguridad
- ✅ Escalabilidad y backup
- ✅ Documentación completa

Para comenzar, simplemente ejecuta `docker-compose up -d` y accede a la aplicación en http://localhost:5000.
