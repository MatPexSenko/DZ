using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace Game
{
    public class SaveManager
    {
        private readonly ISaveSerializer[] _serializers;
        
        private readonly IRepository _repository;

        public SaveManager(ISaveSerializer[] saveSerializers, IRepository repository)
        {
            _serializers = saveSerializers;
            _repository = repository;
        }
        
        public UniTask<bool> Save(string version,CancellationToken ct = default)
        {
            JObject gameData = new JObject();
            
            foreach (ISaveSerializer serializer in _serializers)
                gameData.Add(serializer.Key, serializer.Serialize());
            
            Debug.Log(gameData);

            return _repository.Save(version,gameData, ct);
        }

        public async UniTask<bool> Load(string version, CancellationToken ct = default)
        {
            (bool success, JObject gameData) = await _repository.Load(version,ct);
            if (success)
                foreach (ISaveSerializer serializer in _serializers)
                    if (gameData.TryGetValue(serializer.Key, out JToken data))
                        serializer.Deserialize(data);

            return success;
        }
    }
}