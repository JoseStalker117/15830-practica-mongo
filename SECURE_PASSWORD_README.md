# Implementación de Contraseñas Seguras con BCrypt

## Descripción

Este proyecto implementa hashing seguro de contraseñas usando **BCrypt** para el almacenamiento seguro de credenciales de usuario en MongoDB. La implementación reemplaza el almacenamiento inseguro de contraseñas en texto plano.

## Características de Seguridad

### 🔐 BCrypt Hashing
- **Work Factor 12**: Balance óptimo entre seguridad y rendimiento
- **Salt Automático**: Cada hash incluye un salt único y aleatorio
- **Resistente a Ataques**: Protección contra ataques de fuerza bruta y rainbow tables

### 🛡️ Validaciones de Seguridad
- Verificación de contraseñas vacías
- Validación de formato de hash antes de inserción
- Prevención de usuarios duplicados
- Manejo seguro de errores

### 🔄 Rehash Automático
- Detección automática de hashes obsoletos
- Actualización transparente de work factors
- Migración gradual de seguridad

## Estructura del Proyecto

```
src/RetoSeguridadConsole/
├── Helpers/
│   ├── PasswordHelper.cs          # Clase principal de bcrypt
│   └── CryptoHelper.cs            # Encriptación AES para otros datos
├── Models/
│   └── User.cs                    # Modelo de usuario con métodos seguros
├── Repositories/
│   └── MongoRepo.cs               # Repositorio con validaciones de seguridad
├── Examples/
│   └── SecurePasswordExample.cs   # Ejemplos de uso
└── Program.cs                      # Programa principal con menú
```

## Instalación

### 1. Restaurar Paquetes NuGet
```bash
dotnet restore
```

### 2. Configurar Variables de Entorno
Crear archivo `.env` en la raíz del proyecto:
```env
mongoConn=mongodb://admin:admin123@localhost:27017
dbName=retodb
ENCRYPTION_KEY=TuClaveDeEncriptacion32Caracteres
ENCRYPTION_IV=TuIV16Caracteres
```

### 3. Compilar el Proyecto
```bash
dotnet build
```

## Uso

### Ejecutar la Aplicación
```bash
dotnet run
```

### Menú de Opciones
1. **Crear usuario con contraseña segura**: Inserta usuarios con contraseñas hasheadas
2. **Ejecutar ejemplos**: Demuestra todas las funcionalidades de seguridad
3. **Modo original**: Mantiene compatibilidad (vulnerable)
4. **Salir**: Termina la aplicación

## API de Seguridad

### PasswordHelper Class

#### Hash de Contraseña
```csharp
string hashedPassword = PasswordHelper.HashPassword("MiContraseña123!");
```

#### Verificación de Contraseña
```csharp
bool isValid = PasswordHelper.VerifyPassword("MiContraseña123!", hashedPassword);
```

#### Verificación de Rehash
```csharp
bool needsUpdate = PasswordHelper.NeedsRehash(hashedPassword);
```

### User Model

#### Establecer Contraseña Segura
```csharp
var user = new User { Username = "usuario" };
user.SetSecurePassword("contraseña123");
```

#### Verificar Contraseña
```csharp
bool isValid = user.VerifyPassword("contraseña123");
```

#### Verificar Necesidad de Rehash
```csharp
bool needsUpdate = user.PasswordNeedsRehash();
```

### MongoRepo Class

#### Insertar Usuario Seguro
```csharp
var user = new User { Username = "usuario" };
user.SetSecurePassword("contraseña123");
repository.AddUser(user); // Valida hash antes de insertar
```

#### Autenticación Segura
```csharp
var user = repository.AuthenticateUser("usuario", "contraseña123");
if (user != null)
{
    // Usuario autenticado correctamente
    // Hash actualizado automáticamente si es necesario
}
```

#### Actualización Segura de Contraseña
```csharp
repository.UpdatePasswordSecurely("usuario", "nuevaContraseña456");
```

## Ejemplos de Uso

### Crear Usuario con Contraseña Segura
```csharp
var examples = new SecurePasswordExample(connectionString);

// Crear usuario
examples.CreateUserWithSecurePassword();

// Autenticar usuario
examples.AuthenticateUserExample();

// Actualizar contraseña
examples.UpdatePasswordExample();

// Verificar hashes
examples.PasswordHashVerificationExample();
```

## Migración de Contraseñas Existentes

Para migrar usuarios existentes con contraseñas en texto plano:

```csharp
public async Task MigrateExistingPasswords()
{
    var users = repository.GetAllUsers();
    
    foreach (var user in users)
    {
        // Si la contraseña no está hasheada (no empieza con $2)
        if (!user.Password.StartsWith("$2"))
        {
            // Hashear la contraseña existente
            user.SetSecurePassword(user.Password);
            
            // Actualizar en la base de datos
            await UpdateUserPassword(user.Id, user.Password);
        }
    }
}
```

## Configuración de Seguridad

### Work Factor de BCrypt
El work factor determina la cantidad de iteraciones del algoritmo:

```csharp
// En PasswordHelper.cs
return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
```

**Recomendaciones:**
- **10-12**: Desarrollo y testing
- **12-14**: Producción estándar
- **14+**: Alta seguridad (mayor tiempo de procesamiento)

### Variables de Entorno
```env
# Clave de encriptación AES (32 caracteres)
ENCRYPTION_KEY=TuClaveDeEncriptacion32Caracteres

# Vector de inicialización AES (16 caracteres)
ENCRYPTION_IV=TuIV16Caracteres
```

## Beneficios de Seguridad

### ✅ Ventajas
- **Hashing Irreversible**: Las contraseñas no se pueden recuperar
- **Salt Único**: Previene ataques de rainbow tables
- **Work Factor Ajustable**: Resistencia configurable a ataques
- **Rehash Automático**: Migración transparente de seguridad
- **Validaciones**: Prevención de datos malformados

### ❌ Desventajas del Sistema Anterior
- Contraseñas en texto plano
- Vulnerable a ataques de fuerza bruta
- Sin protección contra rainbow tables
- Fácil acceso a credenciales

## Monitoreo y Auditoría

### Logs de Seguridad
```csharp
// En producción, agregar logging
_logger.LogInformation("Usuario {Username} autenticado exitosamente");
_logger.LogWarning("Intento de autenticación fallido para {Username}");
_logger.LogInformation("Hash de contraseña actualizado para {Username}");
```

### Métricas de Seguridad
- Tiempo promedio de autenticación
- Tasa de éxito/fallo de autenticación
- Frecuencia de rehash de contraseñas
- Intentos de inserción de contraseñas no hasheadas

## Pruebas de Seguridad

### Verificar Implementación
```bash
# Ejecutar ejemplos de seguridad
dotnet run
# Seleccionar opción 2: "Ejecutar ejemplos de contraseñas seguras"
```

### Validar Hash BCrypt
```csharp
// El hash debe empezar con "$2" (versión de bcrypt)
// Formato: $2a$12$[salt][hash]
string hash = user.Password;
bool isValidBcrypt = hash.StartsWith("$2");
```

## Consideraciones de Producción

### Performance
- **Work Factor 12**: ~100ms por hash en hardware moderno
- **Work Factor 14**: ~400ms por hash
- **Work Factor 16**: ~1.6s por hash

### Escalabilidad
- Implementar rate limiting para autenticación
- Usar caché para usuarios frecuentes
- Considerar hashing asíncrono para alta concurrencia

### Backup y Recuperación
- **NO** hacer backup de hashes de contraseñas
- Implementar reset de contraseñas por email/SMS
- Mantener logs de auditoría de cambios

## Conclusión

Esta implementación proporciona un sistema robusto y seguro para el manejo de contraseñas de usuario, reemplazando completamente el almacenamiento inseguro en texto plano. El uso de BCrypt con work factor configurable asegura que las contraseñas estén protegidas contra ataques modernos mientras mantiene un rendimiento aceptable.

---

**⚠️ Importante**: Nunca almacenes contraseñas en texto plano en producción. Esta implementación debe ser el estándar mínimo para cualquier sistema que maneje credenciales de usuario.
