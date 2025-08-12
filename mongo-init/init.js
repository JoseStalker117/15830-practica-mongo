// MongoDB initialization script for RetoSeguridadConsole
// This script runs when the MongoDB container starts for the first time

// Switch to the retodb database
db = db.getSiblingDB('retodb');

// Create users collection with validation
db.createCollection("users", {
   validator: {
      $jsonSchema: {
         bsonType: "object",
         required: ["username", "password", "roles"],
         properties: {
            username: {
               bsonType: "string",
               description: "Username must be a string and is required"
            },
            password: {
               bsonType: "string",
               description: "Password hash must be a string and is required"
            },
            roles: {
               bsonType: "array",
               items: {
                  bsonType: "string"
               },
               description: "Roles must be an array of strings and is required"
            }
         }
      }
   }
});

// Create indexes for better performance
db.users.createIndex({ "username": 1 }, { unique: true });
db.users.createIndex({ "roles": 1 });

// Insert a default admin user if the collection is empty
if (db.users.countDocuments() === 0) {
   // Note: In production, this should be a properly hashed password
   // This is just for demonstration purposes
   db.users.insertOne({
      username: "admin",
      password: "$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewdBPj4J/HS.iK8O", // "admin123"
      roles: ["admin", "user"],
      createdAt: new Date(),
      updatedAt: new Date()
   });
   
   print("Default admin user created");
}

// Create a test user for demonstration
if (db.users.countDocuments({ username: "testuser" }) === 0) {
   db.users.insertOne({
      username: "testuser",
      password: "$2a$12$LQv3c1yqBWVHxkd0LHAkCOYz6TtxMQJqhN8/LewdBPj4J/HS.iK8O", // "test123"
      roles: ["user"],
      createdAt: new Date(),
      updatedAt: new Date()
   });
   
   print("Test user created");
}

print("MongoDB initialization completed successfully");
print("Database: " + db.getName());
print("Collections: " + db.getCollectionNames());
print("Users count: " + db.users.countDocuments());
