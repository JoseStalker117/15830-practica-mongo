using FluentAssertions;
using RetoSeguridadConsole.Helpers;
using Xunit;

namespace RetoSeguridadConsole.Tests.Helpers
{
    public class CryptoHelperTests
    {
        [Fact]
        public void Encrypt_WithValidText_ShouldReturnEncryptedString()
        {
            // Arrange
            var plainText = "Test text to encrypt";

            // Act
            var result = CryptoHelper.Encrypt(plainText);

            // Assert
            result.Should().NotBeNullOrEmpty();
            result.Should().NotBe(plainText);
            result.Should().NotContain(plainText);
        }

        [Fact]
        public void Decrypt_WithValidEncryptedText_ShouldReturnOriginalText()
        {
            // Arrange
            var plainText = "Test text to encrypt and decrypt";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void Encrypt_WithEmptyString_ShouldReturnEmptyString()
        {
            // Arrange
            var plainText = "";

            // Act
            var result = CryptoHelper.Encrypt(plainText);

            // Assert
            result.Should().Be(plainText);
        }

        [Fact]
        public void Decrypt_WithEmptyString_ShouldReturnEmptyString()
        {
            // Arrange
            var encryptedText = "";

            // Act
            var result = CryptoHelper.Decrypt(encryptedText);

            // Assert
            result.Should().Be(encryptedText);
        }

        [Fact]
        public void Encrypt_WithNullString_ShouldReturnNull()
        {
            // Arrange
            string? plainText = null;

            // Act
            var result = CryptoHelper.Encrypt(plainText!);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Decrypt_WithNullString_ShouldReturnNull()
        {
            // Arrange
            string? encryptedText = null;

            // Act
            var result = CryptoHelper.Decrypt(encryptedText!);

            // Assert
            result.Should().BeNull();
        }

        [Fact]
        public void Encrypt_WithSameText_ShouldReturnDifferentResults()
        {
            // Arrange
            var plainText = "Same text to encrypt";

            // Act
            var result1 = CryptoHelper.Encrypt(plainText);
            var result2 = CryptoHelper.Encrypt(plainText);

            // Assert
            result1.Should().NotBe(result2);
            result1.Should().NotBe(plainText);
            result2.Should().NotBe(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithSpecialCharacters_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Special chars: !@#$%^&*()_+-=[]{}|;:,.<>?`~";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithUnicodeCharacters_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Unicode: ñáéíóú üöäëï";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithLongText_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "This is a very long text that contains many characters and should be properly encrypted and decrypted without any issues. " +
                           "It includes multiple sentences and various punctuation marks. The encryption should handle this gracefully and ensure " +
                           "that the decryption process returns exactly the same text that was originally encrypted.";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithNumbers_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Numbers: 1234567890 9876543210 3.14159 2.71828";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithMixedContent_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Mixed content: Text123!@# ñáéíóú 3.14159 [brackets] {braces}";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithWhitespace_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "  Text with   multiple    spaces  \t\tand\ttabs\nand\nnewlines  ";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithSingleCharacter_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "A";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithVeryLongText_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = string.Join("", Enumerable.Range(0, 1000).Select(i => $"Line {i}: This is line number {i} with some content. "));

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithBinaryLikeContent_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "\x00\x01\x02\x03\x04\x05\x06\x07\x08\x09\x0A\x0B\x0C\x0D\x0E\x0F";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }

        [Fact]
        public void EncryptDecrypt_WithEmojis_ShouldWorkCorrectly()
        {
            // Arrange
            var plainText = "Emojis: 😀😃😄😁😆😅😂🤣😊😇🙂🙃😉😌😍🥰😘😗😙😚😋😛😝😜🤪🤨🧐🤓😎🤩🥳😏😒😞😔😟😕🙁☹️😣😖😫😩🥺😢😭😤😠😡🤬🤯😳🥵🥶😱😨😰😥😓🤗🤔🤭🤫🤥😶😐😑😯😦😧😮😲🥱😴🤤😪😵🤐🥴🤢🤮🤧😷🤒🤕🤑🤠";

            // Act
            var encrypted = CryptoHelper.Encrypt(plainText);
            var decrypted = CryptoHelper.Decrypt(encrypted);

            // Assert
            decrypted.Should().Be(plainText);
        }
    }
}
