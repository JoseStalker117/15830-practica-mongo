using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using RetoSeguridadConsole.Models;
using MongoDB.Driver;
using System.Linq;

namespace RetoSeguridadConsole
{
    public static class ApiStarter
    {
        public static void Start(MongoClient client)
        {
            var builder = WebApplication.CreateBuilder();
            var app = builder.Build();

            // Endpoints con malas prácticas intencionales
            app.MapGet("/users", () =>
            {
                var db = client.GetDatabase("retodb");
                var users = db.GetCollection<User>("users").Find(_ => true).ToList();
                return users;
            });

            app.MapPost("/login", (User incoming) =>
            {
                var db = client.GetDatabase("retodb");
                var u = db.GetCollection<User>("users").Find(x => x.Username == incoming.Username && x.Password == incoming.Password).FirstOrDefault();
                if (u == null) return Results.Unauthorized();
                return Results.Ok("token-123");
            });

            app.Run("http://localhost:5000");
        }
    }
}
