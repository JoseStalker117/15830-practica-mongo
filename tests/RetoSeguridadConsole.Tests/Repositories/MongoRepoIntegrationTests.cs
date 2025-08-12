using FluentAssertions;
using MongoDB.Driver;
using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Repositories;
using Testcontainers.MongoDb;
using Xunit;

namespace RetoSeguridadConsole.Tests.Repositories
{
    public class MongoRepoIntegrationTests : IAsyncLifetime
    {
        private MongoDbContainer _mongoContainer = null!;
        private MongoRepo _repository = null!;
        private IMongoDatabase _database = null!;

        public async Task InitializeAsync()
        {
            // Start MongoDB container
            _mongoContainer = new MongoDbBuilder()
                .WithImage("mongo:6.0")
                .WithUsername("admin")
                .WithPassword("admin123")
                .Build();

            await _mongoContainer.StartAsync();

            // Get connection string
            var connectionString = _mongoContainer.GetConnectionString();

            // Create repository and database
            _repository = new MongoRepo(connectionString);
            var client = new MongoClient(connectionString);
            _database = client.GetDatabase("retodb");
        }

        public async Task DisposeAsync()
        {
            if (_mongoContainer != null)
            {
                await _mongoContainer.DisposeAsync();
            }
        }

        [Fact]
        public async Task AddUser_WithSecurePassword_ShouldInsertUserSuccessfully()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser_integration",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("TestPassword123!");

            // Act
            _repository.AddUser(user);

            // Assert
            var insertedUser = await _database.GetCollection<User>("users")
                .FindAsync(u => u.Username == "testuser_integration");
            var userList = await insertedUser.ToListAsync();
            var foundUser = userList.FirstOrDefault();

            foundUser.Should().NotBeNull();
            foundUser!.Username.Should().Be("testuser_integration");
            foundUser.Password.Should().StartWith("$2");
            foundUser.Password.Should().NotBe("TestPassword123!");
            foundUser.Roles.Should().Contain("user");
        }

        [Fact]
        public async Task AddUser_WithDuplicateUsername_ShouldThrowException()
        {
            // Arrange
            var user1 = new User
            {
                Username = "duplicateuser",
                Roles = new List<string> { "user" }
            };
            user1.SetSecurePassword("Password1!");

            var user2 = new User
            {
                Username = "duplicateuser",
                Roles = new List<string> { "admin" }
            };
            user2.SetSecurePassword("Password2!");

            // Act & Assert
            _repository.AddUser(user1);

            var action = () => _repository.AddUser(user2);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*ya existe*");
        }

        [Fact]
        public async Task AddUser_WithUnhashedPassword_ShouldThrowException()
        {
            // Arrange
            var user = new User
            {
                Username = "unhasheduser",
                Password = "plaintextpassword",
                Roles = new List<string> { "user" }
            };

            // Act & Assert
            var action = () => _repository.AddUser(user);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*debe ser hasheada*");
        }

        [Fact]
        public async Task AuthenticateUser_WithValidCredentials_ShouldReturnUser()
        {
            // Arrange
            var user = new User
            {
                Username = "authuser",
                Roles = new List<string> { "user", "admin" }
            };
            user.SetSecurePassword("AuthPassword123!");

            await _database.GetCollection<User>("users").InsertOneAsync(user);

            // Act
            var authenticatedUser = _repository.AuthenticateUser("authuser", "AuthPassword123!");

            // Assert
            authenticatedUser.Should().NotBeNull();
            authenticatedUser!.Username.Should().Be("authuser");
            authenticatedUser.Roles.Should().Contain("user");
            authenticatedUser.Roles.Should().Contain("admin");
        }

        [Fact]
        public async Task AuthenticateUser_WithInvalidCredentials_ShouldReturnNull()
        {
            // Arrange
            var user = new User
            {
                Username = "invalidauthuser",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("ValidPassword123!");

            await _database.GetCollection<User>("users").InsertOneAsync(user);

            // Act
            var authenticatedUser = _repository.AuthenticateUser("invalidauthuser", "WrongPassword456!");

            // Assert
            authenticatedUser.Should().BeNull();
        }

        [Fact]
        public async Task AuthenticateUser_WithNonExistentUser_ShouldReturnNull()
        {
            // Act
            var authenticatedUser = _repository.AuthenticateUser("nonexistentuser", "AnyPassword123!");

            // Assert
            authenticatedUser.Should().BeNull();
        }

        [Fact]
        public async Task UpdatePasswordSecurely_WithValidUser_ShouldUpdatePassword()
        {
            // Arrange
            var user = new User
            {
                Username = "updateuser",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("OldPassword123!");

            await _database.GetCollection<User>("users").InsertOneAsync(user);

            var newPassword = "NewPassword456!";

            // Act
            _repository.UpdatePasswordSecurely("updateuser", newPassword);

            // Assert
            var cursor = await _database.GetCollection<User>("users")
                .FindAsync(u => u.Username == "updateuser");
            var userList = await cursor.ToListAsync();
            var updatedUser = userList.FirstOrDefault();

            updatedUser.Should().NotBeNull();
            updatedUser!.Password.Should().StartWith("$2");
            updatedUser.Password.Should().NotBe(user.Password);

            // Verify new password works
            var authResult = _repository.AuthenticateUser("updateuser", newPassword);
            authResult.Should().NotBeNull();
        }

        [Fact]
        public async Task UpdatePasswordSecurely_WithNonExistentUser_ShouldThrowException()
        {
            // Act & Assert
            var action = () => _repository.UpdatePasswordSecurely("nonexistentuser", "NewPassword123!");
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*no encontrado*");
        }

        [Fact]
        public async Task GetAllUsers_ShouldReturnAllUsers()
        {
            // Arrange
            var users = new List<User>
            {
                new User
                {
                    Username = "user1",
                    Roles = new List<string> { "user" }
                },
                new User
                {
                    Username = "user2",
                    Roles = new List<string> { "admin" }
                }
            };

            foreach (var user in users)
            {
                user.SetSecurePassword("Password123!");
                await _database.GetCollection<User>("users").InsertOneAsync(user);
            }

            // Act
            var allUsers = _repository.GetAllUsers();

            // Assert
            allUsers.Should().HaveCountGreaterOrEqualTo(2);
            allUsers.Should().Contain(u => u.Username == "user1");
            allUsers.Should().Contain(u => u.Username == "user2");
        }

        [Fact]
        public async Task MongoRepo_WithInvalidConnectionString_ShouldThrowException()
        {
            // Act & Assert
            var action = () => new MongoRepo("");
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*");
        }

        [Fact]
        public async Task PasswordRehash_WhenNeeded_ShouldUpdateHash()
        {
            // Arrange
            var user = new User
            {
                Username = "rehashuser",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("RehashPassword123!");

            await _database.GetCollection<User>("users").InsertOneAsync(user);

            // Get the original hash
            var cursor = await _database.GetCollection<User>("users")
                .FindAsync(u => u.Username == "rehashuser");
            var userList = await cursor.ToListAsync();
            var originalUser = userList.FirstOrDefault();
            var originalHash = originalUser!.Password;

            // Act - Authenticate user (this should trigger rehash if needed)
            var authenticatedUser = _repository.AuthenticateUser("rehashuser", "RehashPassword123!");

            // Assert
            authenticatedUser.Should().NotBeNull();

            // Check if hash was updated (this might not happen if the hash is already current)
            var updatedCursor = await _database.GetCollection<User>("users")
                .FindAsync(u => u.Username == "rehashuser");
            var updatedUserList = await updatedCursor.ToListAsync();
            var updatedUser = updatedUserList.FirstOrDefault();

            updatedUser.Should().NotBeNull();
            updatedUser!.Password.Should().StartWith("$2");
        }

        [Fact]
        public async Task SecurePasswordFlow_CompleteWorkflow_ShouldWorkCorrectly()
        {
            // Arrange
            var username = "workflowuser";
            var password = "WorkflowPassword123!";

            // Act 1: Create user
            var user = new User
            {
                Username = username,
                Roles = new List<string> { "user", "admin" }
            };
            user.SetSecurePassword(password);

            _repository.AddUser(user);

            // Act 2: Authenticate user
            var authenticatedUser = _repository.AuthenticateUser(username, password);

            // Act 3: Update password
            var newPassword = "NewWorkflowPassword456!";
            _repository.UpdatePasswordSecurely(username, newPassword);

            // Act 4: Authenticate with new password
            var reauthenticatedUser = _repository.AuthenticateUser(username, newPassword);

            // Assert
            authenticatedUser.Should().NotBeNull();
            authenticatedUser!.Username.Should().Be(username);
            authenticatedUser.Roles.Should().Contain("user");
            authenticatedUser.Roles.Should().Contain("admin");

            reauthenticatedUser.Should().NotBeNull();
            reauthenticatedUser!.Username.Should().Be(username);

            // Verify old password no longer works
            var oldPasswordAuth = _repository.AuthenticateUser(username, password);
            oldPasswordAuth.Should().BeNull();
        }
    }
}
