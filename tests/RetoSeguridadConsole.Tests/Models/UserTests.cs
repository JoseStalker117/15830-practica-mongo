using FluentAssertions;
using MongoDB.Bson;
using RetoSeguridadConsole.Helpers;
using RetoSeguridadConsole.Models;
using Xunit;

namespace RetoSeguridadConsole.Tests.Models
{
    public class UserTests
    {
        [Fact]
        public void SetSecurePassword_WithValidPassword_ShouldHashPassword()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var plainTextPassword = "TestPassword123!";

            // Act
            user.SetSecurePassword(plainTextPassword);

            // Assert
            user.Password.Should().NotBeNullOrEmpty();
            user.Password.Should().StartWith("$2");
            user.Password.Should().NotBe(plainTextPassword);
        }

        [Fact]
        public void SetSecurePassword_WithEmptyPassword_ShouldThrowArgumentException()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var emptyPassword = "";

            // Act & Assert
            var action = () => user.SetSecurePassword(emptyPassword);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*")
                .And.ParamName.Should().Be("password");
        }

        [Fact]
        public void SetSecurePassword_WithNullPassword_ShouldThrowArgumentException()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            string? nullPassword = null;

            // Act & Assert
            var action = () => user.SetSecurePassword(nullPassword!);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*")
                .And.ParamName.Should().Be("password");
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var plainTextPassword = "TestPassword123!";
            user.SetSecurePassword(plainTextPassword);

            // Act
            var result = user.VerifyPassword(plainTextPassword);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var correctPassword = "TestPassword123!";
            var incorrectPassword = "WrongPassword456!";
            user.SetSecurePassword(correctPassword);

            // Act
            var result = user.VerifyPassword(incorrectPassword);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithEmptyPassword_ShouldReturnFalse()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Password = PasswordHelper.HashPassword("SomePassword123!"),
                Roles = new List<string> { "user" }
            };
            var emptyPassword = "";

            // Act
            var result = user.VerifyPassword(emptyPassword);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithNullPassword_ShouldReturnFalse()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Password = PasswordHelper.HashPassword("SomePassword123!"),
                Roles = new List<string> { "user" }
            };
            string? nullPassword = null;

            // Act
            var result = user.VerifyPassword(nullPassword!);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void PasswordNeedsRehash_WithValidHash_ShouldReturnFalse()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            user.SetSecurePassword("TestPassword123!");

            // Act
            var result = user.PasswordNeedsRehash();

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void PasswordNeedsRehash_WithEmptyPassword_ShouldReturnTrue()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Password = "",
                Roles = new List<string> { "user" }
            };

            // Act
            var result = user.PasswordNeedsRehash();

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void PasswordNeedsRehash_WithNullPassword_ShouldReturnTrue()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Password = null!,
                Roles = new List<string> { "user" }
            };

            // Act
            var result = user.PasswordNeedsRehash();

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void PasswordNeedsRehash_WithInvalidHash_ShouldReturnTrue()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Password = "invalid_hash_format",
                Roles = new List<string> { "user" }
            };

            // Act
            var result = user.PasswordNeedsRehash();

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void User_WithSecurePassword_ShouldBeAbleToVerifyMultipleTimes()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var plainTextPassword = "TestPassword123!";
            user.SetSecurePassword(plainTextPassword);

            // Act & Assert
            for (int i = 0; i < 5; i++)
            {
                var result = user.VerifyPassword(plainTextPassword);
                result.Should().BeTrue();
            }
        }

        [Fact]
        public void User_WithSecurePassword_ShouldNotStorePlainTextPassword()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var plainTextPassword = "TestPassword123!";

            // Act
            user.SetSecurePassword(plainTextPassword);

            // Assert
            user.Password.Should().NotBe(plainTextPassword);
            user.Password.Should().StartWith("$2");
        }

        [Theory]
        [InlineData("Short")]
        [InlineData("VeryLongPassword1234567890123456789012345678901234567890")]
        [InlineData("PasswordWithSpecialChars!@#$%^&*()")]
        [InlineData("PasswordWithNumbers123")]
        [InlineData("PASSWORD_WITH_UPPERCASE")]
        [InlineData("password_with_lowercase")]
        [InlineData("PasswordWithMixedCase123")]
        public void User_WithVariousPasswordFormats_ShouldWorkCorrectly(string password)
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };

            // Act
            user.SetSecurePassword(password);

            // Assert
            user.Password.Should().NotBeNullOrEmpty();
            user.Password.Should().StartWith("$2");
            user.Password.Should().NotBe(password);

            // Verify the password can be verified
            var verificationResult = user.VerifyPassword(password);
            verificationResult.Should().BeTrue();
        }

        [Fact]
        public void User_WithComplexPassword_ShouldWorkCorrectly()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var complexPassword = "P@ssw0rd!@#$%^&*()_+-=[]{}|;:,.<>?`~";

            // Act
            user.SetSecurePassword(complexPassword);

            // Assert
            user.Password.Should().NotBeNullOrEmpty();
            user.Password.Should().StartWith("$2");
            user.VerifyPassword(complexPassword).Should().BeTrue();
        }

        [Fact]
        public void User_WithUnicodePassword_ShouldWorkCorrectly()
        {
            // Arrange
            var user = new User
            {
                Id = ObjectId.GenerateNewId(),
                Username = "testuser",
                Roles = new List<string> { "user" }
            };
            var unicodePassword = "ContraseñaEspañol123!ñáéíóú";

            // Act
            user.SetSecurePassword(unicodePassword);

            // Assert
            user.Password.Should().NotBeNullOrEmpty();
            user.Password.Should().StartWith("$2");
            user.VerifyPassword(unicodePassword).Should().BeTrue();
        }

        [Fact]
        public void User_Properties_ShouldBeSetCorrectly()
        {
            // Arrange
            var userId = ObjectId.GenerateNewId();
            var username = "testuser";
            var roles = new List<string> { "user", "admin" };

            // Act
            var user = new User
            {
                Id = userId,
                Username = username,
                Roles = roles
            };

            // Assert
            user.Id.Should().Be(userId);
            user.Username.Should().Be(username);
            user.Roles.Should().BeEquivalentTo(roles);
        }
    }
}
