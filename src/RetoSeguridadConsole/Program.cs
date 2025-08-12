using System;
using System.Threading.Tasks;
using MongoDB.Driver;
using System.Collections.Generic;
using DotNetEnv;


namespace RetoSeguridadConsole
{
    class Program
    {
        
        
        // Conexión hardcodeada (vulnerabilidad intencional).
        // static string mongoConn = "mongodb://admin:admin123@localhost:27017";
        // static string dbName = "retodb";

        static async Task Main(string[] args)
        {
            Console.WriteLine("Iniciando app...");


            // Cargar variables de entorno desde el archivo .env
            DotNetEnv.Env.Load();
            var client = new MongoClient(Environment.GetEnvironmentVariable("mongoConn"));
            var db = client.GetDatabase(Environment.GetEnvironmentVariable("dbName"));

            var users = db.GetCollection<RetoSeguridadConsole.Models.User>("users");

            Console.Write("Usuario: ");
            var u = Console.ReadLine();
            Console.Write("Password: ");
            var p = Console.ReadLine();

            var user = new RetoSeguridadConsole.Models.User { Username = u, Password = p, Roles = new System.Collections.Generic.List<string> { "user" } };
            await users.InsertOneAsync(user);

            Console.WriteLine("Usuario creado (contraseña guardada sin cifrar).");

            RetoSeguridadConsole.ApiStarter.Start(new MongoClient(Environment.GetEnvironmentVariable("mongoConn")));
            Console.WriteLine("Presiona ENTER para terminar.");
            Console.ReadLine();
        }
    }
}
