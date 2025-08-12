using Microsoft.Extensions.Configuration;

namespace RetoSeguridadConsole.Tests
{
    public static class TestSettings
    {
        private static IConfiguration? _configuration;

        public static IConfiguration Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    _configuration = new ConfigurationBuilder()
                        .AddEnvironmentVariables()
                        .AddInMemoryCollection(new Dictionary<string, string?>
                        {
                            { "ENCRYPTION_KEY", "TestEncryptionKey32CharactersLong123" },
                            { "ENCRYPTION_IV", "TestIV16Chars12" }
                        })
                        .Build();
                }
                return _configuration;
            }
        }

        public static string TestEncryptionKey => Configuration["ENCRYPTION_KEY"] ?? "TestEncryptionKey32CharactersLong123";
        public static string TestEncryptionIV => Configuration["ENCRYPTION_IV"] ?? "TestIV16Chars12";

        public static class TestUsers
        {
            public static readonly string ValidUsername = "testuser";
            public static readonly string ValidPassword = "TestPassword123!";
            public static readonly string InvalidPassword = "WrongPassword456!";
            public static readonly string ComplexPassword = "P@ssw0rd!@#$%^&*()_+-=[]{}|;:,.<>?`~";
            public static readonly string UnicodePassword = "ContraseñaEspañol123!ñáéíóú";
        }

        public static class TestPasswords
        {
            public static readonly string[] ValidPasswords = new[]
            {
                "Short",
                "VeryLongPassword1234567890123456789012345678901234567890",
                "PasswordWithSpecialChars!@#$%^&*()",
                "PasswordWithNumbers123",
                "PASSWORD_WITH_UPPERCASE",
                "password_with_lowercase",
                "PasswordWithMixedCase123"
            };

            public static readonly string[] InvalidPasswords = new[]
            {
                "",
                null!
            };
        }
    }
}
