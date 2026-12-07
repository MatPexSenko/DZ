using System;
using System.Security.Cryptography;

namespace Game
{
    public sealed class ChecksumEncryptor : IEncryptor
    {
        private const int HashSize = 32; // SHA-256 = 32 байта

        public byte[] Encrypt(byte[] data)
        {
            byte[] hash = ComputeHash(data);
            
            byte[] result = new byte[HashSize + data.Length];
            Buffer.BlockCopy(hash, 0, result, 0, HashSize);
            Buffer.BlockCopy(data, 0, result, HashSize, data.Length);
            return result;
        }

        public byte[] Decrypt(byte[] data)
        {
            if (data.Length <= HashSize)
                throw new CryptographicException("Data is too short");

            byte[] storedHash = new byte[HashSize];
            byte[] payload = new byte[data.Length - HashSize];
            Buffer.BlockCopy(data, 0, storedHash, 0, HashSize);
            Buffer.BlockCopy(data, HashSize, payload, 0, payload.Length);

            byte[] actualHash = ComputeHash(payload);
            if (!CryptographicOperations.FixedTimeEquals(storedHash, actualHash))
                throw new CryptographicException("Checksum mismatch: data is corrupted");

            return payload;
        }

        private static byte[] ComputeHash(byte[] data)
        {
            using (var sha = SHA256.Create())
                return sha.ComputeHash(data);
        }
    }
}