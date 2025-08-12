using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using RetoSeguridadConsole.Helpers;

namespace RetoSeguridadConsole.Models
{
    public class User
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Username { get; set; }
        // Contraseña almacenada como hash bcrypt seguro
        public string Password { get; set; }
        public List<string> Roles { get; set; }

        /// <summary>
        /// Establece la contraseña de forma segura usando bcrypt
        /// </summary>
        /// <param name="plainTextPassword">Contraseña en texto plano</param>
        public void SetSecurePassword(string plainTextPassword)
        {
            if (string.IsNullOrEmpty(plainTextPassword))
                throw new ArgumentException("La contraseña no puede estar vacía", nameof(plainTextPassword));

            this.Password = PasswordHelper.HashPassword(plainTextPassword);
        }

        /// <summary>
        /// Verifica si la contraseña proporcionada coincide con la almacenada
        /// </summary>
        /// <param name="plainTextPassword">Contraseña en texto plano a verificar</param>
        /// <returns>True si la contraseña coincide</returns>
        public bool VerifyPassword(string plainTextPassword)
        {
            return PasswordHelper.VerifyPassword(plainTextPassword, this.Password);
        }

        /// <summary>
        /// Verifica si el hash de la contraseña necesita ser actualizado
        /// </summary>
        /// <returns>True si necesita rehash</returns>
        public bool PasswordNeedsRehash()
        {
            return PasswordHelper.NeedsRehash(this.Password);
        }
    }
}
