using BCrypt.Net;

namespace RetoSeguridadConsole.Helpers
{
    public static class PasswordHelper
    {
        /// <summary>
        /// Genera un hash seguro de la contraseña usando bcrypt
        /// </summary>
        /// <param name="password">Contraseña en texto plano</param>
        /// <returns>Hash bcrypt de la contraseña</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("La contraseña no puede estar vacía", nameof(password));

            // Genera un hash bcrypt con work factor 12 (balance entre seguridad y rendimiento)
            return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
        }

        /// <summary>
        /// Verifica si una contraseña coincide con su hash bcrypt
        /// </summary>
        /// <param name="password">Contraseña en texto plano a verificar</param>
        /// <param name="hashedPassword">Hash bcrypt almacenado</param>
        /// <returns>True si la contraseña coincide, False en caso contrario</returns>
        public static bool VerifyPassword(string password, string hashedPassword)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(hashedPassword))
                return false;

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                // Si el hash no es válido, retorna false
                return false;
            }
        }

        /// <summary>
        /// Verifica si un hash bcrypt necesita ser actualizado (work factor muy bajo)
        /// </summary>
        /// <param name="hashedPassword">Hash bcrypt a verificar</param>
        /// <returns>True si el hash necesita ser actualizado</returns>
        public static bool NeedsRehash(string hashedPassword)
        {
            if (string.IsNullOrEmpty(hashedPassword))
                return true;

            try
            {
                return BCrypt.Net.BCrypt.PasswordNeedsRehash(hashedPassword, 12);
            }
            catch (BCrypt.Net.SaltParseException)
            {
                return true;
            }
        }
    }
}
