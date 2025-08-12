using System;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Collections.Generic;
using DotNetEnv;
using RetoSeguridadConsole.Examples;
using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Helpers;

namespace RetoSeguridadConsole
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("=== RETO SEGURIDAD CONSOLE ===");
            Console.WriteLine("Iniciando aplicación...\n");

            try
            {
                // Cargar variables de entorno desde el archivo .env
                DotNetEnv.Env.Load();
                var mongoConn = Environment.GetEnvironmentVariable("mongoConn");
                var dbName = Environment.GetEnvironmentVariable("dbName");

                if (string.IsNullOrEmpty(mongoConn))
                {
                    Console.WriteLine("Error: Variable de entorno 'mongoConn' no encontrada");
                    return;
                }

                Console.WriteLine("Selecciona una opción:");
                Console.WriteLine("1. Crear usuario con contraseña segura (bcrypt)");
                Console.WriteLine("2. Ejecutar ejemplos de contraseñas seguras");
                Console.WriteLine("3. Modo original (vulnerable)");
                Console.WriteLine("4. Salir");
                Console.Write("\nOpción: ");

                var option = Console.ReadLine();

                switch (option)
                {
                    case "1":
                        await CreateSecureUser(mongoConn);
                        break;
                    case "2":
                        RunSecurePasswordExamples(mongoConn);
                        break;
                    case "3":
                        await RunOriginalMode(mongoConn, dbName);
                        break;
                    case "4":
                        Console.WriteLine("Saliendo...");
                        return;
                    default:
                        Console.WriteLine("Opción no válida");
                        break;
                }

                Console.WriteLine("\nPresiona ENTER para terminar.");
                Console.ReadLine();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine("Presiona ENTER para terminar.");
                Console.ReadLine();
            }
        }

        private static async Task CreateSecureUser(string mongoConn)
        {
            Console.WriteLine("\n=== CREAR USUARIO CON CONTRASEÑA SEGURA ===");
            
            Console.Write("Usuario: ");
            var username = Console.ReadLine();
            Console.Write("Password: ");
            var password = Console.ReadLine();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                Console.WriteLine("Error: Usuario y contraseña no pueden estar vacíos");
                return;
            }

            try
            {
                var user = new User 
                { 
                    Username = username, 
                    Roles = new List<string> { "user" } 
                };

                // Establecer la contraseña de forma segura usando bcrypt
                user.SetSecurePassword(password);

                var client = new MongoClient(mongoConn);
                var db = client.GetDatabase("retodb");
                var users = db.GetCollection<User>("users");

                await users.InsertOneAsync(user);

                Console.WriteLine($"Usuario '{username}' creado exitosamente con contraseña hasheada usando bcrypt");
                Console.WriteLine($"Hash de la contraseña: {user.Password}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear usuario: {ex.Message}");
            }
        }

        private static void RunSecurePasswordExamples(string mongoConn)
        {
            Console.WriteLine("\n=== EJECUTANDO EJEMPLOS DE CONTRASEÑAS SEGURAS ===");
            
            try
            {
                var examples = new SecurePasswordExample(mongoConn);
                examples.RunAllExamples();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al ejecutar ejemplos: {ex.Message}");
            }
        }

        private static async Task RunOriginalMode(string mongoConn, string dbName)
        {
            Console.WriteLine("\n=== MODO ORIGINAL (VULNERABLE) ===");
            Console.WriteLine("⚠️  ADVERTENCIA: Este modo guarda las contraseñas en texto plano");
            
            var client = new MongoClient(mongoConn);
            var db = client.GetDatabase(dbName);
            var users = db.GetCollection<User>("users");

            Console.Write("Usuario: ");
            var u = Console.ReadLine();
            Console.Write("Password: ");
            var p = Console.ReadLine();

            var user = new User { Username = u, Password = p, Roles = new List<string> { "user" } };
            await users.InsertOneAsync(user);

            Console.WriteLine("Usuario creado (contraseña guardada sin cifrar - VULNERABLE).");

            // Iniciar API
            ApiStarter.Start(client);
        }
    }
}
