using Game;
using Modules.Entities;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    public sealed class TargetObject : MonoBehaviour , ISerializableComponent
    {
        ///Variable
        [field: SerializeField]
        public Entity Value { get; set; }
        
        public struct TargetObjectData
        {
            [JsonProperty] public readonly int TargetId;
            public TargetObjectData(TargetObject component)
            {
                TargetId = component.Value !=null ? component.Value.Id : -1;
            }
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