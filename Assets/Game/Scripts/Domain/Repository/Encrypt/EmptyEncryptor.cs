namespace Game
{
    public class EmptyEncryptor : IEncryptor
    {
        public byte[] Encrypt(byte[] bytes)
        {
            return bytes;
        }

        public byte[] Decrypt(byte[] bytes)
        {
            return bytes;
        }
    }
}