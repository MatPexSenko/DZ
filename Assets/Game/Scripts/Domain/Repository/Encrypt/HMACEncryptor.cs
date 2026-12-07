using System;
using System.Security.Cryptography;

namespace Game
{
    public sealed class HMACEncryptor : IEncryptor
    {
        private const int MacSize = 32; // HMAC-SHA256 = 32 байта

        private readonly IEncryptor _inner;
        private readonly byte[] _macKey;

        public HMACEncryptor(IEncryptor inner, byte[] macKey)
        {
            _inner = inner;
            _macKey = macKey;
        }

        public byte[] Encrypt(byte[] data)
        {
            byte[] encrypted = _inner.Encrypt(data);
            
            byte[] mac = ComputeMac(encrypted);
            
            byte[] result = new byte[MacSize + encrypted.Length];
            Buffer.BlockCopy(mac, 0, result, 0, MacSize);
            Buffer.BlockCopy(encrypted, 0, result, MacSize, encrypted.Length);
            return result;
        }

        public byte[] Decrypt(byte[] data)
        {
            if (data.Length <= MacSize)
                throw new CryptographicException("Data is too short");

            byte[] storedMac = new byte[MacSize];
            byte[] encrypted = new byte[data.Length - MacSize];
            Buffer.BlockCopy(data, 0, storedMac, 0, MacSize);
            Buffer.BlockCopy(data, MacSize, encrypted, 0, encrypted.Length);
            
            byte[] actualMac = ComputeMac(encrypted);
            if (!CryptographicOperations.FixedTimeEquals(storedMac, actualMac))
                throw new CryptographicException("MAC mismatch: data is corrupted or tampered");
            
            return _inner.Decrypt(encrypted);
        }

        private byte[] ComputeMac(byte[] data)
        {
            using (var hmac = new HMACSHA256(_macKey))
                return hmac.ComputeHash(data);
        }
    }
}