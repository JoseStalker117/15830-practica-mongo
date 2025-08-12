using System.Collections.Generic;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RetoSeguridadConsole.Models
{
    public class User
    {
        [BsonId]
        public ObjectId Id { get; set; }
        public string Username { get; set; }
        // Contraseña almacenada en texto plano (error intencional).
        public string Password { get; set; }
        public List<string> Roles { get; set; }
    }
}
