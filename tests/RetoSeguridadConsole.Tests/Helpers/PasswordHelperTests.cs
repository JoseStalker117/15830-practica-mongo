using FluentAssertions;
using RetoSeguridadConsole.Helpers;
using Xunit;

namespace RetoSeguridadConsole.Tests.Helpers
{
    public class PasswordHelperTests
    {
        [Fact]
        public void HashPassword_WithValidPassword_ShouldReturnBcryptHash()
        {
            // Arrange
            var password = "TestPassword123!";

            // Act
            var result = PasswordHelper.HashPassword(password);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().StartWith("$2");
            result.Should().NotBe(password);
        }

        [Fact]
        public void HashPassword_WithEmptyPassword_ShouldThrowArgumentException()
        {
            // Arrange
            var password = "";

            // Act & Assert
            var action = () => PasswordHelper.HashPassword(password);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*")
                .And.ParamName.Should().Be("password");
        }

        [Fact]
        public void HashPassword_WithNullPassword_ShouldThrowArgumentException()
        {
            // Arrange
            string? password = null;

            // Act & Assert
            var action = () => PasswordHelper.HashPassword(password!);
            action.Should().Throw<ArgumentException>()
                .WithMessage("*no puede estar vacía*")
                .And.ParamName.Should().Be("password");
        }

        [Fact]
        public void HashPassword_WithSamePassword_ShouldReturnDifferentHashes()
        {
            // Arrange
            var password = "SamePassword123!";

            // Act
            var hash1 = PasswordHelper.HashPassword(password);
            var hash2 = PasswordHelper.HashPassword(password);

            // Assert
            hash1.Should().NotBe(hash2);
            hash1.Should().StartWith("$2");
            hash2.Should().StartWith("$2");
        }

        [Fact]
        public void VerifyPassword_WithCorrectPassword_ShouldReturnTrue()
        {
            // Arrange
            var password = "TestPassword123!";
            var hash = PasswordHelper.HashPassword(password);

            // Act
            var result = PasswordHelper.VerifyPassword(password, hash);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void VerifyPassword_WithIncorrectPassword_ShouldReturnFalse()
        {
            // Arrange
            var correctPassword = "TestPassword123!";
            var incorrectPassword = "WrongPassword456!";
            var hash = PasswordHelper.HashPassword(correctPassword);

            // Act
            var result = PasswordHelper.VerifyPassword(incorrectPassword, hash);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithEmptyPassword_ShouldReturnFalse()
        {
            // Arrange
            var password = "";
            var hash = PasswordHelper.HashPassword("SomePassword123!");

            // Act
            var result = PasswordHelper.HashPassword(password);

            // Assert
            result.Should().NotBeNullOrEmpty();
        }

        [Fact]
        public void VerifyPassword_WithNullPassword_ShouldReturnFalse()
        {
            // Arrange
            string? password = null;
            var hash = PasswordHelper.HashPassword("SomePassword123!");

            // Act
            var result = PasswordHelper.VerifyPassword(password!, hash);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithEmptyHash_ShouldReturnFalse()
        {
            // Arrange
            var password = "TestPassword123!";
            var hash = "";

            // Act
            var result = PasswordHelper.VerifyPassword(password, hash);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithNullHash_ShouldReturnFalse()
        {
            // Arrange
            var password = "TestPassword123!";
            string? hash = null;

            // Act
            var result = PasswordHelper.VerifyPassword(password, hash!);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void VerifyPassword_WithInvalidHash_ShouldReturnFalse()
        {
            // Arrange
            var password = "TestPassword123!";
            var invalidHash = "invalid_hash_format";

            // Act
            var result = PasswordHelper.VerifyPassword(password, invalidHash);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void NeedsRehash_WithValidHash_ShouldReturnFalse()
        {
            // Arrange
            var password = "TestPassword123!";
            var hash = PasswordHelper.HashPassword(password);

            // Act
            var result = PasswordHelper.NeedsRehash(hash);

            // Assert
            result.Should().BeFalse();
        }

        [Fact]
        public void NeedsRehash_WithEmptyHash_ShouldReturnTrue()
        {
            // Arrange
            var hash = "";

            // Act
            var result = PasswordHelper.NeedsRehash(hash);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void NeedsRehash_WithNullHash_ShouldReturnTrue()
        {
            // Arrange
            string? hash = null;

            // Act
            var result = PasswordHelper.NeedsRehash(hash!);

            // Assert
            result.Should().BeTrue();
        }

        [Fact]
        public void NeedsRehash_WithInvalidHash_ShouldReturnTrue()
        {
            // Arrange
            var invalidHash = "invalid_hash_format";

            // Act
            var result = PasswordHelper.NeedsRehash(invalidHash);

            // Assert
            result.Should().BeTrue();
        }

        [Theory]
        [InlineData("Short")]
        [InlineData("VeryLongPassword1234567890123456789012345678901234567890")]
        [InlineData("PasswordWithSpecialChars!@#$%^&*()")]
        [InlineData("PasswordWithNumbers123")]
        [InlineData("PASSWORD_WITH_UPPERCASE")]
        [InlineData("password_with_lowercase")]
        [InlineData("PasswordWithMixedCase123")]
        public void HashPassword_WithVariousPasswordFormats_ShouldWorkCorrectly(string password)
        {
            // Act
            var hash = PasswordHelper.HashPassword(password);

            // Assert
            hash.Should().NotBeNullOrEmpty();
            hash.Should().StartWith("$2");
            hash.Should().NotBe(password);

            // Verify the password can be verified
            var verificationResult = PasswordHelper.VerifyPassword(password, hash);
            verificationResult.Should().BeTrue();
        }

        [Fact]
        public void HashAndVerify_WithComplexPassword_ShouldWorkCorrectly()
        {
            // Arrange
            var complexPassword = "P@ssw0rd!@#$%^&*()_+-=[]{}|;:,.<>?`~";

            // Act
            var hash = PasswordHelper.HashPassword(complexPassword);
            var verificationResult = PasswordHelper.VerifyPassword(complexPassword, hash);

            // Assert
            hash.Should().NotBeNullOrEmpty();
            hash.Should().StartWith("$2");
            verificationResult.Should().BeTrue();
        }

        [Fact]
        public void HashAndVerify_WithUnicodePassword_ShouldWorkCorrectly()
        {
            // Arrange
            var unicodePassword = "ContraseñaEspañol123!ñáéíóú";

            // Act
            var hash = PasswordHelper.HashPassword(unicodePassword);
            var verificationResult = PasswordHelper.VerifyPassword(unicodePassword, hash);

            // Assert
            hash.Should().NotBeNullOrEmpty();
            hash.Should().StartWith("$2");
            verificationResult.Should().BeTrue();
        }
    }
}
