using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game
{
    public class FileLocalRepository : IRepository
    {
        private readonly string _filePath;
        private readonly IEncryptor _encryptor;

        public FileLocalRepository(string path, IEncryptor encryptor)
        {
            _filePath = path;
            _encryptor = encryptor;
        }

        public async UniTask<bool> Save(string version, JObject data, CancellationToken ct = default)
        {
            try
            {
                JObject file = await ReadFile(ct) ?? new JObject();
                
                file[version] = data.DeepClone();

                byte[] gameData = Encoding.UTF8.GetBytes(file.ToString());
                byte[] encrypted = _encryptor.Encrypt(gameData);

                await File.WriteAllBytesAsync(_filePath, encrypted, ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Save cancelled");
                return false;
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return false;
            }
        }

        public async UniTask<(bool, JObject)> Load(string version, CancellationToken ct = default)
        {
            try
            {
                JObject file = await ReadFile(ct);
                if (file == null)
                    return (false, null);

                if (file.TryGetValue(version, out JToken token) && token is JObject obj)
                    return (true, obj);

                return (false, null);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Load cancelled");
                return (false, null);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                return (false, null);
            }
        }

        private async UniTask<JObject> ReadFile(CancellationToken ct)
        {
            if (!File.Exists(_filePath))
                return null;

            byte[] bytes = await File.ReadAllBytesAsync(_filePath, ct);

            try
            {
                byte[] plain = _encryptor.Decrypt(bytes);
                return JObject.Parse(Encoding.UTF8.GetString(plain));
            }
            catch (CryptographicException e)
            {
                Debug.LogError($"Save file is invalid: {e.Message}");
                return null;
            }
        }
    }
}