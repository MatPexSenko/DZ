using System;
using System.IO;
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
            string json = data.ToString();
            byte[] bytes = Encoding.UTF8.GetBytes(json);
            bytes = _encryptor.Encrypt(bytes);
            try
            {
                await File.WriteAllBytesAsync(_filePath, bytes, ct);
                return true;
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Save cancelled");
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }
        
        public async UniTask<(bool, JObject)> Load(string version, CancellationToken ct = default)
        {
            if (!File.Exists(_filePath))
                return (false, null);

            try
            {
                byte[] bytes = await File.ReadAllBytesAsync(_filePath, ct);
                bytes = _encryptor.Decrypt(bytes);

                string json = Encoding.UTF8.GetString(bytes);
                return (true, JObject.Parse(json));
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Load cancelled");
                return (false, null);
            }
            catch (Exception)
            {
                return (false, null);
            }
        }
    }
}
