using System;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game
{
    public class SyncRepository : IRepository
    {
        private IRepository[] _repositories;

        public SyncRepository(params IRepository[] repositories)
        {
            _repositories = repositories;
        }
        public async UniTask<bool> Save(string version, JObject data, CancellationToken ct = default)
        {
            data["Time"] = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            int count = _repositories.Length;
            if (count == 0)
                return false;
            
            UniTask<bool>[] tasks = new UniTask<bool>[count];
            for (int i = 0; i < count; i++)
                tasks[i] = _repositories[i].Save(version, data, ct);
            
            bool[] results = await UniTask.WhenAll(tasks);
            return results.Any(result => result);
        }

        public async UniTask<(bool, JObject)> Load(string version, CancellationToken ct = default)
        {
            int count = _repositories.Length;
            if (count == 0)
                return (false, null);
            
            UniTask<(bool, JObject)>[] tasks = new UniTask<(bool, JObject)>[count];
            for (int i = 0; i < count; i++)
                tasks[i] = _repositories[i].Load(version, ct);
            
            (bool, JObject)[] results = await UniTask.WhenAll(tasks);

            long lastTimeStamp = 0;
            JObject lastData = null;
            
            for (int i = 0; i < count; i++)
            {
                Debug.Log(lastTimeStamp);
                (bool result, JObject data) = results[i];
                if (!result || data == null)
                    continue;
                
                long timestamp = 0;
                
                if (data.TryGetValue("Time", out JToken token))
                    timestamp = token.Value<long>();
                
                if (timestamp > lastTimeStamp)
                {
                    lastTimeStamp = timestamp;
                    lastData = data;
                    Debug.Log($"LAST REPOSITORY : {_repositories[i].GetType().Name}");
                }
            }
            
            return lastData != null ? (true, lastData) : (false, null);
        }
    }
}