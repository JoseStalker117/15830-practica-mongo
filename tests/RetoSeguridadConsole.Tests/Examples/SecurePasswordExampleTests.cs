using FluentAssertions;
using Moq;
using RetoSeguridadConsole.Examples;
using RetoSeguridadConsole.Models;
using RetoSeguridadConsole.Repositories;
using Xunit;

namespace RetoSeguridadConsole.Tests.Examples
{
    public class SecurePasswordExampleTests
    {
        private readonly Mock<MongoRepo> _mockRepository;
        private readonly SecurePasswordExample _examples;

        public SecurePasswordExampleTests()
        {
            _mockRepository = new Mock<MongoRepo>();
            _examples = new SecurePasswordExample("mongodb://mock:27017");
        }

        [Fact]
        public void SecurePasswordExample_Constructor_ShouldCreateInstance()
        {
            // Act & Assert
            _examples.Should().NotBeNull();
        }

        [Fact]
        public void CreateUserWithSecurePassword_WithValidData_ShouldCallRepository()
        {
            // Arrange
            var user = new User
            {
                Username = "usuario_ejemplo",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("MiContraseña123!");

            _mockRepository.Setup(r => r.AddUser(It.IsAny<User>()))
                .Callback<User>(u => 
                {
                    u.Username.Should().Be("usuario_ejemplo");
                    u.Password.Should().StartWith("$2");
                    u.Roles.Should().Contain("user");
                });

            // Act
            _examples.CreateUserWithSecurePassword();

            // Assert
            _mockRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Once);
        }

        [Fact]
        public void CreateUserWithSecurePassword_WhenRepositoryThrowsException_ShouldHandleGracefully()
        {
            // Arrange
            _mockRepository.Setup(r => r.AddUser(It.IsAny<User>()))
                .Throws(new InvalidOperationException("Database connection failed"));

            // Act
            var action = () => _examples.CreateUserWithSecurePassword();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void AuthenticateUserExample_WithValidCredentials_ShouldCallRepository()
        {
            // Arrange
            var authenticatedUser = new User
            {
                Username = "usuario_ejemplo",
                Roles = new List<string> { "user" }
            };
            authenticatedUser.SetSecurePassword("MiContraseña123!");

            _mockRepository.Setup(r => r.AuthenticateUser("usuario_ejemplo", "MiContraseña123!"))
                .Returns(authenticatedUser);

            // Act
            _examples.AuthenticateUserExample();

            // Assert
            _mockRepository.Verify(r => r.AuthenticateUser("usuario_ejemplo", "MiContraseña123!"), Times.Once);
        }

        [Fact]
        public void AuthenticateUserExample_WithInvalidCredentials_ShouldCallRepository()
        {
            // Arrange
            _mockRepository.Setup(r => r.AuthenticateUser("usuario_ejemplo", "MiContraseña123!"))
                .Returns((User?)null);

            // Act
            _examples.AuthenticateUserExample();

            // Assert
            _mockRepository.Verify(r => r.AuthenticateUser("usuario_ejemplo", "MiContraseña123!"), Times.Once);
        }

        [Fact]
        public void AuthenticateUserExample_WhenRepositoryThrowsException_ShouldHandleGracefully()
        {
            // Arrange
            _mockRepository.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Database connection failed"));

            // Act
            var action = () => _examples.AuthenticateUserExample();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void UpdatePasswordExample_WithValidData_ShouldCallRepository()
        {
            // Arrange
            var updatedUser = new User
            {
                Username = "usuario_ejemplo",
                Roles = new List<string> { "user" }
            };
            updatedUser.SetSecurePassword("NuevaContraseña456!");

            _mockRepository.Setup(r => r.UpdatePasswordSecurely("usuario_ejemplo", "NuevaContraseña456!"));
            _mockRepository.Setup(r => r.AuthenticateUser("usuario_ejemplo", "NuevaContraseña456!"))
                .Returns(updatedUser);

            // Act
            _examples.UpdatePasswordExample();

            // Assert
            _mockRepository.Verify(r => r.UpdatePasswordSecurely("usuario_ejemplo", "NuevaContraseña456!"), Times.Once);
            _mockRepository.Verify(r => r.AuthenticateUser("usuario_ejemplo", "NuevaContraseña456!"), Times.Once);
        }

        [Fact]
        public void UpdatePasswordExample_WhenUpdateThrowsException_ShouldHandleGracefully()
        {
            // Arrange
            _mockRepository.Setup(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("User not found"));

            // Act
            var action = () => _examples.UpdatePasswordExample();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void UpdatePasswordExample_WhenAuthenticationThrowsException_ShouldHandleGracefully()
        {
            // Arrange
            _mockRepository.Setup(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()));
            _mockRepository.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Database connection failed"));

            // Act
            var action = () => _examples.UpdatePasswordExample();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void PasswordHashVerificationExample_WithValidUsers_ShouldCallRepository()
        {
            // Arrange
            var users = new List<User>
            {
                new User
                {
                    Username = "user1",
                    Password = "$2a$12$hashedpassword1",
                    Roles = new List<string> { "user" }
                },
                new User
                {
                    Username = "user2",
                    Password = "$2a$12$hashedpassword2",
                    Roles = new List<string> { "admin" }
                }
            };

            _mockRepository.Setup(r => r.GetAllUsers())
                .Returns(users);

            // Act
            _examples.PasswordHashVerificationExample();

            // Assert
            _mockRepository.Verify(r => r.GetAllUsers(), Times.Once);
        }

        [Fact]
        public void PasswordHashVerificationExample_WithEmptyUserList_ShouldCallRepository()
        {
            // Arrange
            var users = new List<User>();

            _mockRepository.Setup(r => r.GetAllUsers())
                .Returns(users);

            // Act
            _examples.PasswordHashVerificationExample();

            // Assert
            _mockRepository.Verify(r => r.GetAllUsers(), Times.Once);
        }

        [Fact]
        public void PasswordHashVerificationExample_WhenRepositoryThrowsException_ShouldHandleGracefully()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllUsers())
                .Throws(new InvalidOperationException("Database connection failed"));

            // Act
            var action = () => _examples.PasswordHashVerificationExample();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void RunAllExamples_ShouldCallAllExampleMethods()
        {
            // Arrange
            var users = new List<User>
            {
                new User
                {
                    Username = "testuser",
                    Password = "$2a$12$hashedpassword",
                    Roles = new List<string> { "user" }
                }
            };

            _mockRepository.Setup(r => r.GetAllUsers()).Returns(users);
            _mockRepository.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(users.First());
            _mockRepository.Setup(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()));

            // Act
            _examples.RunAllExamples();

            // Assert
            _mockRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Once);
            _mockRepository.Verify(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
            _mockRepository.Verify(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockRepository.Verify(r => r.GetAllUsers(), Times.Once);
        }

        [Fact]
        public void RunAllExamples_WhenExceptionsOccur_ShouldContinueExecution()
        {
            // Arrange
            _mockRepository.Setup(r => r.AddUser(It.IsAny<User>()))
                .Throws(new InvalidOperationException("Add user failed"));
            _mockRepository.Setup(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Authentication failed"));
            _mockRepository.Setup(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()))
                .Throws(new InvalidOperationException("Update failed"));
            _mockRepository.Setup(r => r.GetAllUsers())
                .Throws(new InvalidOperationException("Get users failed"));

            // Act
            var action = () => _examples.RunAllExamples();

            // Assert
            action.Should().NotThrow();
        }

        [Fact]
        public void SecurePasswordExample_WithMockRepository_ShouldWorkCorrectly()
        {
            // Arrange
            var testUser = new User
            {
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            testUser.SetSecurePassword("TestPassword123!");

            _mockRepository.Setup(r => r.AddUser(It.IsAny<User>()))
                .Callback<User>(u => 
                {
                    u.Username.Should().Be("usuario_ejemplo");
                    u.Password.Should().StartWith("$2");
                    u.Password.Should().NotBe("MiContraseña123!");
                });

            _mockRepository.Setup(r => r.AuthenticateUser("usuario_ejemplo", "MiContraseña123!"))
                .Returns(testUser);

            _mockRepository.Setup(r => r.UpdatePasswordSecurely("usuario_ejemplo", "NuevaContraseña456!"));
            _mockRepository.Setup(r => r.AuthenticateUser("usuario_ejemplo", "NuevaContraseña456!"))
                .Returns(testUser);

            var users = new List<User> { testUser };
            _mockRepository.Setup(r => r.GetAllUsers()).Returns(users);

            // Act
            _examples.RunAllExamples();

            // Assert
            _mockRepository.Verify(r => r.AddUser(It.IsAny<User>()), Times.Once);
            _mockRepository.Verify(r => r.AuthenticateUser(It.IsAny<string>(), It.IsAny<string>()), Times.Exactly(2));
            _mockRepository.Verify(r => r.UpdatePasswordSecurely(It.IsAny<string>(), It.IsAny<string>()), Times.Once);
            _mockRepository.Verify(r => r.GetAllUsers(), Times.Once);
        }
    }
}
