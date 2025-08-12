using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Linq; // Added for Take and Concat

namespace RetoSeguridadConsole.Helpers
{
    public class CryptoHelper
    {
        private static readonly string Key = Environment.GetEnvironmentVariable("ENCRYPTION_KEY") ?? "DefaultKey123456789012345678901234";
        private static readonly string IV = Environment.GetEnvironmentVariable("ENCRYPTION_IV") ?? "DefaultIV1234567890";

        public static string Encrypt(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
                return plainText;

            using var aes = Aes.Create();
            // Ensure key is exactly 32 bytes (256 bits) for AES-256
            var keyBytes = Encoding.UTF8.GetBytes(Key);
            if (keyBytes.Length > 32)
                keyBytes = keyBytes.Take(32).ToArray();
            else if (keyBytes.Length < 32)
                keyBytes = keyBytes.Concat(new byte[32 - keyBytes.Length]).ToArray();
            
            // Ensure IV is exactly 16 bytes (128 bits) for AES
            var ivBytes = Encoding.UTF8.GetBytes(IV);
            if (ivBytes.Length > 16)
                ivBytes = ivBytes.Take(16).ToArray();
            else if (ivBytes.Length < 16)
                ivBytes = ivBytes.Concat(new byte[16 - ivBytes.Length]).ToArray();

            aes.Key = keyBytes;
            aes.IV = ivBytes;

            using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            using (var sw = new StreamWriter(cs))
            {
                sw.Write(plainText);
            }
            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return cipherText;

            using var aes = Aes.Create();
            // Ensure key is exactly 32 bytes (256 bits) for AES-256
            var keyBytes = Encoding.UTF8.GetBytes(Key);
            if (keyBytes.Length > 32)
                keyBytes = keyBytes.Take(32).ToArray();
            else if (keyBytes.Length < 32)
                keyBytes = keyBytes.Concat(new byte[32 - keyBytes.Length]).ToArray();
            
            // Ensure IV is exactly 16 bytes (128 bits) for AES
            var ivBytes = Encoding.UTF8.GetBytes(IV);
            if (ivBytes.Length > 16)
                ivBytes = ivBytes.Take(16).ToArray();
            else if (ivBytes.Length < 16)
                ivBytes = ivBytes.Concat(new byte[16 - ivBytes.Length]).ToArray();

            aes.Key = keyBytes;
            aes.IV = ivBytes;

            using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
            using var ms = new MemoryStream(Convert.FromBase64String(cipherText));
            using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr = new StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}
