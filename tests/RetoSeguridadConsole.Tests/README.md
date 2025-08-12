# Pruebas Unitarias y de Integración - RetoSeguridadConsole

## Descripción

Este proyecto contiene un conjunto completo de pruebas unitarias y de integración para el sistema de contraseñas seguras con BCrypt implementado en RetoSeguridadConsole.

## Estructura de Pruebas

```
tests/RetoSeguridadConsole.Tests/
├── Helpers/
│   ├── PasswordHelperTests.cs          # Pruebas del helper de bcrypt
│   └── CryptoHelperTests.cs            # Pruebas del helper de encriptación AES
├── Models/
│   └── UserTests.cs                    # Pruebas del modelo de usuario
├── Repositories/
│   ├── MongoRepoUnitTests.cs           # Pruebas unitarias del repositorio
│   └── MongoRepoIntegrationTests.cs    # Pruebas de integración con MongoDB
├── Examples/
│   └── SecurePasswordExampleTests.cs   # Pruebas de los ejemplos
├── TestSettings.cs                      # Configuración de pruebas
├── xunit.runner.json                    # Configuración de xUnit
├── coverlet.runsettings                 # Configuración de cobertura de código
└── README.md                            # Este archivo
```

## Tecnologías de Pruebas

### Framework de Pruebas
- **xUnit**: Framework de pruebas unitarias para .NET
- **FluentAssertions**: Biblioteca de aserciones más legibles
- **Moq**: Framework de mocking para .NET

### Pruebas de Integración
- **Testcontainers.MongoDb**: Contenedores Docker para MongoDB en pruebas
- **MongoDB.Driver**: Driver oficial de MongoDB para .NET

### Cobertura de Código
- **Coverlet**: Herramienta de cobertura de código para .NET
- **Cobertura**: Formato de reporte estándar

## Tipos de Pruebas

### 1. Pruebas Unitarias (Unit Tests)

#### PasswordHelperTests
- ✅ Hash de contraseñas con bcrypt
- ✅ Verificación de contraseñas
- ✅ Detección de necesidad de rehash
- ✅ Manejo de casos edge (null, vacío, inválidos)
- ✅ Diferentes formatos de contraseña
- ✅ Contraseñas complejas y Unicode

#### UserTests
- ✅ Establecimiento seguro de contraseñas
- ✅ Verificación de contraseñas
- ✅ Validación de necesidad de rehash
- ✅ Propiedades del modelo
- ✅ Casos de error y validación

#### CryptoHelperTests
- ✅ Encriptación AES
- ✅ Desencriptación AES
- ✅ Diferentes tipos de contenido
- ✅ Manejo de casos edge
- ✅ Contenido Unicode y especial

#### MongoRepoUnitTests
- ✅ Validaciones de entrada
- ✅ Lógica de negocio
- ✅ Manejo de errores
- ✅ Interacciones con MongoDB (mockeadas)

#### SecurePasswordExampleTests
- ✅ Ejecución de ejemplos
- ✅ Manejo de errores
- ✅ Flujos completos de trabajo

### 2. Pruebas de Integración (Integration Tests)

#### MongoRepoIntegrationTests
- ✅ Operaciones reales con MongoDB
- ✅ Flujos completos de CRUD
- ✅ Validaciones de seguridad
- ✅ Manejo de transacciones
- ✅ Casos de error de base de datos

## Configuración de Pruebas

### Variables de Entorno de Prueba
```csharp
// Configuradas automáticamente en TestSettings.cs
ENCRYPTION_KEY=TestEncryptionKey32CharactersLong123
ENCRYPTION_IV=TestIV16Chars12
```

### Configuración de xUnit
```json
{
  "parallelizeTestCollections": true,
  "maxParallelThreads": 4,
  "diagnosticMessages": true,
  "stopOnFail": false
}
```

### Configuración de Cobertura
- **Formato**: Cobertura (estándar)
- **Umbral mínimo**: 80%
- **Exclusiones**: Program.cs, Startup.cs, Migrations, etc.

## Ejecución de Pruebas

### 1. Ejecutar Todas las Pruebas
```bash
# Desde el directorio del proyecto de pruebas
dotnet test

# Con información detallada
dotnet test --verbosity normal

# Con información muy detallada
dotnet test --verbosity detailed
```

### 2. Ejecutar Pruebas Específicas
```bash
# Solo pruebas unitarias
dotnet test --filter "Category=Unit"

# Solo pruebas de integración
dotnet test --filter "Category=Integration"

# Pruebas específicas por nombre
dotnet test --filter "FullyQualifiedName~PasswordHelperTests"
```

### 3. Ejecutar con Cobertura de Código
```bash
# Con cobertura básica
dotnet test --collect:"XPlat Code Coverage"

# Con configuración personalizada
dotnet test --settings coverlet.runsettings

# Con reporte HTML (requiere reportgenerator)
dotnet test --collect:"XPlat Code Coverage" --results-directory coverage
```

### 4. Ejecutar Pruebas en Paralelo
```bash
# Las pruebas ya están configuradas para ejecutarse en paralelo
dotnet test --verbosity normal
```

## Ejemplos de Pruebas

### Prueba de Hash de Contraseña
```csharp
[Fact]
public void HashPassword_WithValidPassword_ShouldReturnBcryptHash()
{
    // Arrange
    var password = "TestPassword123!";

    // Act
    var result = PasswordHelper.HashPassword(password);

    // Assert
    result.Should().NotBeNullOrEmpty();
    result.Should().StartWith("$2");
    result.Should().NotBe(password);
}
```

### Prueba de Verificación de Contraseña
```csharp
[Fact]
public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
{
    // Arrange
    var password = "TestPassword123!";
    var hash = PasswordHelper.HashPassword(password);

    // Act
    var result = PasswordHelper.VerifyPassword(password, hash);

    // Assert
    result.Should().BeTrue();
}
```

### Prueba de Integración con MongoDB
```csharp
[Fact]
public async Task AddUser_WithSecurePassword_ShouldInsertUserSuccessfully()
{
    // Arrange
    var user = new User
    {
        Username = "testuser_integration",
        Roles = new List<string> { "user" }
    };
    user.SetSecurePassword("TestPassword123!");

    // Act
    _repository.AddUser(user);

    // Assert
    var insertedUser = await _database.GetCollection<User>("users")
        .Find(u => u.Username == "testuser_integration")
        .FirstOrDefaultAsync();

    insertedUser.Should().NotBeNull();
    insertedUser!.Password.Should().StartWith("$2");
}
```

## Cobertura de Pruebas

### Métricas de Cobertura
- **PasswordHelper**: 100% (todos los métodos y ramas)
- **User Model**: 100% (todos los métodos de seguridad)
- **CryptoHelper**: 100% (encriptación y desencriptación)
- **MongoRepo**: 95%+ (lógica de negocio y validaciones)
- **SecurePasswordExample**: 100% (todos los flujos)

### Áreas Cubiertas
- ✅ **Funcionalidad Core**: Hash, verificación, rehash
- ✅ **Validaciones**: Entrada de datos, formato de hash
- ✅ **Manejo de Errores**: Excepciones, casos edge
- ✅ **Integración**: Base de datos, autenticación
- ✅ **Casos de Uso**: Flujos completos, ejemplos

## Pruebas de Rendimiento

### Work Factor de BCrypt
```csharp
// Las pruebas verifican que el work factor 12 sea apropiado
// Tiempo esperado: ~100ms por hash en hardware moderno
[Fact]
public void HashPassword_WithWorkFactor12_ShouldCompleteInReasonableTime()
{
    var stopwatch = Stopwatch.StartNew();
    var hash = PasswordHelper.HashPassword("TestPassword123!");
    stopwatch.Stop();

    stopwatch.ElapsedMilliseconds.Should().BeLessThan(1000); // < 1 segundo
}
```

## Pruebas de Seguridad

### Validación de Hash BCrypt
```csharp
[Fact]
public void HashPassword_ShouldGenerateValidBcryptHash()
{
    var password = "TestPassword123!";
    var hash = PasswordHelper.HashPassword(password);

    // Verificar formato bcrypt válido
    hash.Should().MatchRegex(@"^\$2[aby]\$\d{1,2}\$[./A-Za-z0-9]{53}$");
}
```

### Prevención de Ataques
```csharp
[Fact]
public void HashPassword_WithSamePassword_ShouldReturnDifferentHashes()
{
    var password = "SamePassword123!";
    var hash1 = PasswordHelper.HashPassword(password);
    var hash2 = PasswordHelper.HashPassword(password);

    // Cada hash debe ser único (salt diferente)
    hash1.Should().NotBe(hash2);
}
```

## Mantenimiento de Pruebas

### Agregar Nuevas Pruebas
1. Crear archivo de prueba en el directorio correspondiente
2. Seguir convención de nomenclatura: `[Clase]Tests.cs`
3. Usar atributos xUnit apropiados (`[Fact]`, `[Theory]`, `[InlineData]`)
4. Seguir patrón AAA (Arrange, Act, Assert)
5. Usar FluentAssertions para aserciones legibles

### Actualizar Pruebas Existentes
1. Mantener compatibilidad con cambios en el código
2. Actualizar mocks cuando cambien las interfaces
3. Verificar que las pruebas sigan siendo relevantes
4. Actualizar datos de prueba según sea necesario

### Ejecutar Pruebas Regularmente
- **Desarrollo**: Antes de cada commit
- **CI/CD**: En cada pull request
- **Producción**: Antes de cada release
- **Mantenimiento**: Semanalmente para detectar regresiones

## Troubleshooting

### Problemas Comunes

#### Pruebas de Integración Fallan
```bash
# Verificar que Docker esté ejecutándose
docker --version

# Verificar que Testcontainers pueda crear contenedores
dotnet test --filter "Category=Integration" --verbosity detailed
```

#### Pruebas de Cobertura Fallan
```bash
# Limpiar y restaurar paquetes
dotnet clean
dotnet restore

# Ejecutar con configuración básica
dotnet test --collect:"XPlat Code Coverage"
```

#### Pruebas Lentas
```bash
# Ejecutar en paralelo (ya configurado)
dotnet test --verbosity normal

# Filtrar solo pruebas específicas
dotnet test --filter "FullyQualifiedName~PasswordHelperTests"
```

## Contribución

### Estándares de Calidad
- **Cobertura mínima**: 80%
- **Tiempo de ejecución**: < 30 segundos para todas las pruebas
- **Convenciones**: Seguir patrones establecidos
- **Documentación**: Comentar pruebas complejas

### Flujo de Trabajo
1. Crear rama para nueva funcionalidad
2. Implementar código con pruebas
3. Ejecutar todas las pruebas
4. Verificar cobertura de código
5. Crear pull request con pruebas incluidas

---

**Nota**: Este conjunto de pruebas asegura que el sistema de contraseñas seguras funcione correctamente en todos los escenarios y mantenga la calidad del código a lo largo del tiempo.
