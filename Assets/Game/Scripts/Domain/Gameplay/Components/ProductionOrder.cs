using System.Collections.Generic;
using Game;
using Modules.Entities;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    //Can be extended
    public sealed class ProductionOrder : MonoBehaviour, ISerializableComponent
    {
        ///Variable
        [SerializeField]
        private List<EntityConfig> _queue;
        
        public IReadOnlyList<EntityConfig> Queue
        {
            get { return _queue; }
            set { _queue = new List<EntityConfig>(value); }
        }
        
        public JToken Serialize(IComponentSerializer visitor)
        {
            return visitor.Serialize(this);
        }

        public void Deserialize(IComponentSerializer visitor, JToken data)
        {
            visitor.Deserialize(this, data);
        }
    }
}