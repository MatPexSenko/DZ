using System;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Networking;

namespace Game
{
    public sealed class RemoteRepository : IRepository
    {
        private readonly string _uri;
        
        private string _token;
        
        private readonly IEncryptor _encryptor;

        public RemoteRepository(string uri, IEncryptor encryptor)
        {
            _uri = uri;
            _encryptor = encryptor;
        }
        public async UniTask<bool> Save(string version, JObject gameData, CancellationToken ct = default)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(gameData.ToString());
            bytes = _encryptor.Encrypt(bytes);
            
            var body = new JObject
            {
                ["data"] = bytes.ToString()
            };
            var request = new UnityWebRequest($"{_uri}/save?version={version}", "PUT")
            {
                uploadHandler = new UploadHandlerRaw(
                    Encoding.UTF8.GetBytes(Convert.ToBase64String(bytes))),
                downloadHandler = new DownloadHandlerBuffer()
            };
            
            try
            {
                await request.SendWebRequest().WithCancellation(ct);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Save cancelled");
                return false;
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Save error: {request.error}");
                return false;
            }
            
            Debug.Log($"Save Completed {gameData}");
            return true;
        }

        public async UniTask<(bool, JObject)> Load(string version,CancellationToken ct = default)
        {
            var request = UnityWebRequest.Get($"{_uri}/load?version={version}");
            request.downloadHandler = new DownloadHandlerBuffer();
            try
            {
                await request.SendWebRequest().WithCancellation(ct);
            }
            catch (OperationCanceledException)
            {
                Debug.Log("Load cancelled");
                return (false, null);
            }

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Load error: {request.error}");
                return (false, null);
            }
            
            byte[] encrypted = Convert.FromBase64String(request.downloadHandler.text);
            byte[] json = _encryptor.Decrypt(encrypted);
            JObject gameData = JObject.Parse(Encoding.UTF8.GetString(json));

            return (true, gameData);
        }
    }
}
