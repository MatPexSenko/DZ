using System.Runtime.Serialization;
using Game;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    
    //Can be extended
    public sealed class DestinationPoint : MonoBehaviour, ISerializableComponent
    {
        ///Variable
        [field: SerializeField]
        public Vector3 Value { get; set; }

        public struct PointPosition
        {
            [JsonProperty]public readonly float PositionX;
            [JsonProperty]public readonly float PositionY;
            [JsonProperty]public readonly float PositionZ;
            public PointPosition(DestinationPoint component)
            {
                PositionX = component.Value.x;
                PositionY = component.Value.y;
                PositionZ = component.Value.z;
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