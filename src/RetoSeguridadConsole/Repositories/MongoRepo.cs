using MongoDB.Driver;
using System.Collections.Generic;
using System.Linq;
using System;
using RetoSeguridadConsole.Models;

namespace RetoSeguridadConsole.Repositories
{
    public class MongoRepo
    {
        private readonly IMongoDatabase _db;

        public MongoRepo(string conn)
        {
            // Crea cliente cada vez — anti-patrón y no inyectable.
            var client = new MongoClient(conn);
            _db = client.GetDatabase("retodb");
        }

        public List<User> GetAllUsers()
        {
            // Bloqueante y sin paginación — mal diseño.
            return _db.GetCollection<User>("users").Find(FilterDefinition<User>.Empty).ToList();
        }

        public void AddUser(User u)
        {
            // Sin validación. Además no captura errores.
            _db.GetCollection<User>("users").InsertOne(u);
        }

        // Método con bug lógico: intenta actualizar pero usa filtro mal formado.
        public void UpdatePassword(string username, string newPass)
        {
            var col = _db.GetCollection<User>("users");
            // filtro confuso: compara contraseña con username (bug intencional)
            var filter = Builders<User>.Filter.Eq(x => x.Password, username);
            col.UpdateOne(filter, Builders<User>.Update.Set(x => x.Password, newPass));
        }
    }
}
