using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Repositories;
using RetoSeguridadConsole.Helpers;

namespace RetoSeguridadConsole.Examples
{
    public class SecurePasswordExample
    {
        private readonly MongoRepo _repository;

        public SecurePasswordExample(string connectionString)
        {
            _repository = new MongoRepo(connectionString);
        }

        /// <summary>
        /// Ejemplo de cómo crear un usuario con contraseña segura
        /// </summary>
        public void CreateUserWithSecurePassword()
        {
            try
            {
                // Crear un nuevo usuario
                var user = new User
                {
                    Username = "usuario_ejemplo",
                    Roles = new List<string> { "user" }
                };

                // Establecer la contraseña de forma segura (se hashea automáticamente)
                user.SetSecurePassword("MiContraseña123!");

                // Insertar en la base de datos
                _repository.AddUser(user);
                Console.WriteLine($"Usuario '{user.Username}' creado exitosamente con contraseña hasheada");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear usuario: {ex.Message}");
            }
        }

        /// <summary>
        /// Ejemplo de autenticación de usuario
        /// </summary>
        public void AuthenticateUserExample()
        {
            try
            {
                string username = "usuario_ejemplo";
                string password = "MiContraseña123!";

                // Autenticar usuario
                var authenticatedUser = _repository.AuthenticateUser(username, password);

                if (authenticatedUser != null)
                {
                    Console.WriteLine($"Usuario '{username}' autenticado exitosamente");
                    Console.WriteLine($"Roles: {string.Join(", ", authenticatedUser.Roles)}");
                }
                else
                {
                    Console.WriteLine("Autenticación fallida");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error en autenticación: {ex.Message}");
            }
        }

        /// <summary>
        /// Ejemplo de actualización segura de contraseña
        /// </summary>
        public void UpdatePasswordExample()
        {
            try
            {
                string username = "usuario_ejemplo";
                string newPassword = "NuevaContraseña456!";

                // Actualizar contraseña de forma segura
                _repository.UpdatePasswordSecurely(username, newPassword);
                Console.WriteLine($"Contraseña actualizada exitosamente para '{username}'");

                // Verificar que la nueva contraseña funciona
                var authenticatedUser = _repository.AuthenticateUser(username, newPassword);
                if (authenticatedUser != null)
                {
                    Console.WriteLine("Nueva contraseña verificada correctamente");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar contraseña: {ex.Message}");
            }
        }

        /// <summary>
        /// Ejemplo de verificación de hash de contraseña
        /// </summary>
        public void PasswordHashVerificationExample()
        {
            try
            {
                // Obtener todos los usuarios
                var users = _repository.GetAllUsers();

                foreach (var user in users)
                {
                    Console.WriteLine($"Usuario: {user.Username}");
                    Console.WriteLine($"Hash de contraseña: {user.Password}");
                    Console.WriteLine($"¿Necesita rehash?: {user.PasswordNeedsRehash()}");
                    Console.WriteLine("---");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al verificar hashes: {ex.Message}");
            }
        }

        /// <summary>
        /// Ejecuta todos los ejemplos
        /// </summary>
        public void RunAllExamples()
        {
            Console.WriteLine("=== EJEMPLOS DE CONTRASEÑAS SEGURAS CON BCRYPT ===\n");

            Console.WriteLine("1. Creando usuario con contraseña segura...");
            CreateUserWithSecurePassword();
            Console.WriteLine();

            Console.WriteLine("2. Autenticando usuario...");
            AuthenticateUserExample();
            Console.WriteLine();

            Console.WriteLine("3. Actualizando contraseña...");
            UpdatePasswordExample();
            Console.WriteLine();

            Console.WriteLine("4. Verificando hashes de contraseñas...");
            PasswordHashVerificationExample();
            Console.WriteLine();

            Console.WriteLine("=== FIN DE EJEMPLOS ===");
        }
    }
}
