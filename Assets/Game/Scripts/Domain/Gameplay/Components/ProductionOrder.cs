using System.Collections.Generic;
using Game;
using Modules.Entities;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    //Can be extended
    public sealed class ProductionOrder : MonoBehaviour, ISaveSerializer<EntityConfig[]>
    {
        ///Variable
        [SerializeField]
        private List<EntityConfig> _queue;
        
        public IReadOnlyList<EntityConfig> Queue
        {
            get { return _queue; }
            set { _queue = new List<EntityConfig>(value); }
        }

        public EntityConfig[] Serialize()
        {
            var savedQueue = new List<EntityConfig>();
                foreach (var config in Queue)
                {
                    savedQueue.Add(config);
                }
                
                return savedQueue.ToArray();
        }

        public void Deserialize(EntityConfig[] data)
        {
            _queue.Clear();
            foreach (var config in data)
                _queue.Add(config);
        }
    }
}