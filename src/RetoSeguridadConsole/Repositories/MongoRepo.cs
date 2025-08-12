using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System;
using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Helpers;

namespace RetoSeguridadConsole.Repositories
{
    public class MongoRepo
    {
        private readonly IMongoDatabase _db;

        public MongoRepo(string conn)
        {
            if (string.IsNullOrEmpty(conn))
                throw new ArgumentException("La cadena de conexión no puede estar vacía", nameof(conn));

            var client = new MongoClient(conn);
            _db = client.GetDatabase("retodb");
        }

        public List<User> GetAllUsers()
        {
            try
            {
                return _db.GetCollection<User>("users").Find(FilterDefinition<User>.Empty).ToList();
            }
            catch (Exception ex)
            {
                // Log the exception in production
                throw new InvalidOperationException("Error al obtener usuarios de la base de datos", ex);
            }
        }

        public void AddUser(User user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            if (string.IsNullOrEmpty(user.Username))
                throw new ArgumentException("El nombre de usuario no puede estar vacío");

            // Verificar que la contraseña ya esté hasheada
            if (string.IsNullOrEmpty(user.Password) || !user.Password.StartsWith("$2"))
            {
                throw new InvalidOperationException("La contraseña debe ser hasheada antes de insertar el usuario");
            }

            try
            {
                // Verificar si el usuario ya existe
                var existingUser = _db.GetCollection<User>("users")
                    .Find(u => u.Username == user.Username)
                    .FirstOrDefault();

                if (existingUser != null)
                {
                    throw new InvalidOperationException($"El usuario '{user.Username}' ya existe");
                }

                _db.GetCollection<User>("users").InsertOne(user);
            }
            catch (Exception ex)
            {
                // Log the exception in production
                throw new InvalidOperationException("Error al insertar usuario en la base de datos", ex);
            }
        }

        /// <summary>
        /// Método seguro para actualizar contraseñas usando bcrypt
        /// </summary>
        /// <param name="username">Nombre de usuario</param>
        /// <param name="newPlainTextPassword">Nueva contraseña en texto plano</param>
        public void UpdatePasswordSecurely(string username, string newPlainTextPassword)
        {
            if (string.IsNullOrEmpty(username))
                throw new ArgumentException("El nombre de usuario no puede estar vacío", nameof(username));

            if (string.IsNullOrEmpty(newPlainTextPassword))
                throw new ArgumentException("La nueva contraseña no puede estar vacía", nameof(newPlainTextPassword));

            try
            {
                var col = _db.GetCollection<User>("users");
                var filter = Builders<User>.Filter.Eq(x => x.Username, username);
                var user = col.Find(filter).FirstOrDefault();

                if (user == null)
                {
                    throw new InvalidOperationException($"Usuario '{username}' no encontrado");
                }

                // Hash de la nueva contraseña
                var hashedPassword = PasswordHelper.HashPassword(newPlainTextPassword);
                
                var update = Builders<User>.Update.Set(x => x.Password, hashedPassword);
                var result = col.UpdateOne(filter, update);

                if (result.ModifiedCount == 0)
                {
                    throw new InvalidOperationException("No se pudo actualizar la contraseña");
                }
            }
            catch (Exception ex)
            {
                // Log the exception in production
                throw new InvalidOperationException("Error al actualizar la contraseña", ex);
            }
        }

        /// <summary>
        /// Método para verificar credenciales de usuario
        /// </summary>
        /// <param name="username">Nombre de usuario</param>
        /// <param name="plainTextPassword">Contraseña en texto plano</param>
        /// <returns>Usuario si las credenciales son válidas, null en caso contrario</returns>
        public User AuthenticateUser(string username, string plainTextPassword)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(plainTextPassword))
                return null;

            try
            {
                var col = _db.GetCollection<User>("users");
                var filter = Builders<User>.Filter.Eq(x => x.Username, username);
                var user = col.Find(filter).FirstOrDefault();

                if (user != null && user.VerifyPassword(plainTextPassword))
                {
                    // Verificar si el hash necesita ser actualizado
                    if (user.PasswordNeedsRehash())
                    {
                        // Actualizar el hash con un work factor más alto
                        var newHash = PasswordHelper.HashPassword(plainTextPassword);
                        var update = Builders<User>.Update.Set(x => x.Password, newHash);
                        col.UpdateOne(filter, update);
                    }
                    return user;
                }

                return null;
            }
            catch (Exception ex)
            {
                // Log the exception in production
                throw new InvalidOperationException("Error al autenticar usuario", ex);
            }
        }

        // Método con bug lógico: intenta actualizar pero usa filtro mal formado.
        // Este método se mantiene por compatibilidad pero se marca como obsoleto
        [Obsolete("Usar UpdatePasswordSecurely en su lugar. Este método tiene bugs de seguridad.")]
        public void UpdatePassword(string username, string newPass)
        {
            var col = _db.GetCollection<User>("users");
            // filtro confuso: compara contraseña con username (bug intencional)
            var filter = Builders<User>.Filter.Eq(x => x.Password, username);
            col.UpdateOne(filter, Builders<User>.Update.Set(x => x.Password, newPass));
        }
    }
}
