using System;
using System.Security.Cryptography;

namespace Game
{
    public sealed class AesEncryptor : IEncryptor
    {
        private const byte FormatVersion = 2;
        private const int Iterations = 60;
        private const int KeySize = 32;
        private const int SaltSize = 16;
        private const int IvSize = 16;
        private const int TagSize = 32;

        private const int IvOffset = 1 + SaltSize;
        private const int HeaderSize = IvOffset + IvSize;

        private readonly string _password;

        public AesEncryptor(string password)
        {
            if (string.IsNullOrEmpty(password))
                throw new ArgumentException("Password is required.", nameof(password));

            _password = password;
        }

        public byte[] Encrypt(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            var salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);
            var (aesKey, hmacKey) = DeriveKeys(salt);

            using var aes = CreateAes(aesKey);
            aes.GenerateIV();
            byte[] iv = aes.IV;

            using var encryptor = aes.CreateEncryptor();
            byte[] ciphertext = encryptor.TransformFinalBlock(bytes, 0, bytes.Length);

            // Версия формата | соль | IV | шифротекст | HMAC.
            int tagOffset = HeaderSize + ciphertext.Length;
            var packet = new byte[tagOffset + TagSize];
            packet[0] = FormatVersion;

            Buffer.BlockCopy(salt, 0, packet, 1, SaltSize);
            Buffer.BlockCopy(iv, 0, packet, IvOffset, IvSize);
            Buffer.BlockCopy(ciphertext, 0, packet, HeaderSize, ciphertext.Length);

            using var hmac = new HMACSHA256(hmacKey);
            byte[] tag = hmac.ComputeHash(packet, 0, tagOffset);
            Buffer.BlockCopy(tag, 0, packet, tagOffset, TagSize);

            return packet;
        }

        public byte[] Decrypt(byte[] bytes)
        {
            if (bytes == null)
                throw new ArgumentNullException(nameof(bytes));

            int tagOffset = bytes.Length - TagSize;
            int ciphertextLength = tagOffset - HeaderSize;
            if (ciphertextLength < IvSize || ciphertextLength % IvSize != 0)
                throw new CryptographicException("Invalid encrypted save.");

            var packet = (byte[])bytes.Clone();
            if (packet[0] != FormatVersion)
                throw new CryptographicException("Unsupported encrypted save format.");

            byte[] salt = packet.AsSpan(1, SaltSize).ToArray();
            var (aesKey, hmacKey) = DeriveKeys(salt);

            using var hmac = new HMACSHA256(hmacKey);
            byte[] expectedTag = hmac.ComputeHash(packet, 0, tagOffset);

            if (!CryptographicOperations.FixedTimeEquals(
                    expectedTag, packet.AsSpan(tagOffset, TagSize)))
                throw new CryptographicException("Incorrect password or corrupted save.");

            using var aes = CreateAes(aesKey);
            aes.IV = packet.AsSpan(IvOffset, IvSize).ToArray();

            using var decryptor = aes.CreateDecryptor();
            return decryptor.TransformFinalBlock(packet, HeaderSize, ciphertextLength);
        }

        private (byte[] AesKey, byte[] HmacKey) DeriveKeys(byte[] salt)
        {
            using var kdf = new Rfc2898DeriveBytes(
                _password, salt, Iterations, HashAlgorithmName.SHA256);

            return (kdf.GetBytes(KeySize), kdf.GetBytes(KeySize));
        }

        private static Aes CreateAes(byte[] key)
        {
            var aes = Aes.Create();
            aes.Key = key;
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;
            return aes;
        }
    }
}