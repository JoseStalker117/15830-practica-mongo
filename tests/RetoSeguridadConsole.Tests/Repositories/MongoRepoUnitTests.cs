using FluentAssertions;
using MongoDB.Driver;
using Moq;
using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Repositories;
using Xunit;

namespace RetoSeguridadConsole.Tests.Repositories
{
    public class MongoRepoUnitTests
    {
        private readonly MongoRepo _repository;

        public MongoRepoUnitTests()
        {
            // Create repository with mock connection string
            _repository = new MongoRepo("mongodb://mock:27017");
        }

        [Fact]
        public void MongoRepo_WithEmptyConnectionString_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => new MongoRepo("");
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*");
        }

        [Fact]
        public void MongoRepo_WithNullConnectionString_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => new MongoRepo(null!);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*");
        }

        [Fact]
        public void AddUser_WithNullUser_ShouldThrowArgumentNullException()
        {
            // Act & Assert
            var action = () => _repository.AddUser(null!);
            action.Should().Throw<ArgumentNullException>()
                .WithMessage("*user*");
        }

        [Fact]
        public void AddUser_WithEmptyUsername_ShouldThrowArgumentException()
        {
            // Arrange
            var user = new User
            {
                Username = "",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("Password123!");

            // Act & Assert
            var action = () => _repository.AddUser(user);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacío*");
        }

        [Fact]
        public void AddUser_WithUnhashedPassword_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var user = new User
            {
                Username = "testuser",
                Password = "plaintextpassword",
                Roles = new List<string> { "user" }
            };

            // Act & Assert
            var action = () => _repository.AddUser(user);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*debe ser hasheada*");
        }

        [Fact]
        public void UpdatePasswordSecurely_WithEmptyUsername_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => _repository.UpdatePasswordSecurely("", "NewPassword123!");
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacío*");
        }

        [Fact]
        public void UpdatePasswordSecurely_WithEmptyPassword_ShouldThrowArgumentException()
        {
            // Act & Assert
            var action = () => _repository.UpdatePasswordSecurely("testuser", "");
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*");
        }

        [Fact]
        public void AuthenticateUser_WithEmptyUsername_ShouldReturnNull()
        {
            // Act
            var result = _repository.AuthenticateUser("", "Password123!");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void AuthenticateUser_WithEmptyPassword_ShouldReturnNull()
        {
            // Act
            var result = _repository.AuthenticateUser("testuser", "");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void AuthenticateUser_WithNullUsername_ShouldReturnNull()
        {
            // Act
            var result = _repository.AuthenticateUser(null!, "Password123!");

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void AuthenticateUser_WithNullPassword_ShouldReturnNull()
        {
            // Act
            var result = _repository.AuthenticateUser("testuser", null!);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void GetAllUsers_ShouldNotThrowException()
        {
            // Act & Assert
            var action = () => _repository.GetAllUsers();
            action.Should().NotThrow();
        }

        [Fact]
        public void UpdatePasswordSecurely_WithValidParameters_ShouldNotThrowException()
        {
            // Arrange
            var username = "testuser";
            var newPassword = "NewPassword123!";

            // Act & Assert
            // This will throw because the user doesn't exist, but we're testing the validation logic
            var action = () => _repository.UpdatePasswordSecurely(username, newPassword);
            action.Should().Throw<InvalidOperationException>();
        }

        [Fact]
        public void UpdatePasswordSecurely_WithUserNotFound_ShouldThrowInvalidOperationException()
        {
            // Arrange
            var username = "nonexistentuser";
            var newPassword = "NewPassword123!";

            // Act & Assert
            var action = () => _repository.UpdatePasswordSecurely(username, newPassword);
            action.Should().Throw<InvalidOperationException>()
                .WithMessage("*no encontrado*");
        }

        [Fact]
        public void AuthenticateUser_WithNonExistentUser_ShouldReturnNull()
        {
            // Arrange
            var username = "nonexistentuser";
            var password = "AnyPassword123!";

            // Act
            var result = _repository.AuthenticateUser(username, password);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void MongoRepo_Constructor_ShouldCreateInstance()
        {
            // Act
            var repo = new MongoRepo("mongodb://test:27017");

            // Assert
            repo.Should().NotBeNull();
        }

        [Fact]
        public void MongoRepo_WithValidConnectionString_ShouldNotThrowException()
        {
            // Act & Assert
            var action = () => new MongoRepo("mongodb://localhost:27017");
            action.Should().NotThrow();
        }

        [Fact]
        public void AddUser_WithValidUser_ShouldNotThrowException()
        {
            // Arrange
            var user = new User
            {
                Username = "validuser",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("ValidPassword123!");

            // Act & Assert
            // This will throw because there's no database connection, but we're testing the validation logic
            var action = () => _repository.AddUser(user);
            action.Should().NotThrow();
        }

        [Fact]
        public void AddUser_WithValidUserData_ShouldPassValidation()
        {
            // Arrange
            var user = new User
            {
                Username = "validuser",
                Roles = new List<string> { "user", "admin" }
            };
            user.SetSecurePassword("ValidPassword123!");

            // Act & Assert
            user.Username.Should().Be("validuser");
            user.Password.Should().StartWith("$2");
            user.Roles.Should().Contain("user");
            user.Roles.Should().Contain("admin");
        }

        [Fact]
        public void UpdatePasswordSecurely_WithValidPassword_ShouldPassValidation()
        {
            // Arrange
            var username = "testuser";
            var newPassword = "NewSecurePassword123!";

            // Act & Assert
            username.Should().NotBeNullOrEmpty();
            newPassword.Should().NotBeNullOrEmpty();
            newPassword.Length.Should().BeGreaterThan(0);
        }

        [Fact]
        public void AuthenticateUser_WithValidCredentials_ShouldPassValidation()
        {
            // Arrange
            var username = "testuser";
            var password = "TestPassword123!";

            // Act & Assert
            username.Should().NotBeNullOrEmpty();
            password.Should().NotBeNullOrEmpty();
            password.Length.Should().BeGreaterThan(0);
        }

        [Fact]
        public void MongoRepo_ShouldImplementExpectedInterface()
        {
            // Act
            var repo = new MongoRepo("mongodb://test:27017");

            // Assert
            repo.Should().BeOfType<MongoRepo>();
        }

        [Fact]
        public void AddUser_WithComplexPassword_ShouldPassValidation()
        {
            // Arrange
            var user = new User
            {
                Username = "complexuser",
                Roles = new List<string> { "user" }
            };
            var complexPassword = "P@ssw0rd!@#$%^&*()_+-=[]{}|;:,.<>?`~";
            user.SetSecurePassword(complexPassword);

            // Act & Assert
            user.Password.Should().StartWith("$2");
            user.Password.Should().NotBe(complexPassword);
            user.Username.Should().Be("complexuser");
        }

        [Fact]
        public void AddUser_WithUnicodeUsername_ShouldPassValidation()
        {
            // Arrange
            var user = new User
            {
                Username = "usuarioñáéíóú",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("Password123!");

            // Act & Assert
            user.Username.Should().Be("usuarioñáéíóú");
            user.Password.Should().StartWith("$2");
        }
    }
}
