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
            [JsonProperty]public readonly float _positionX;
            [JsonProperty]public readonly float _positionY;
            [JsonProperty]public readonly float _positionZ;
            public PointPosition(DestinationPoint component)
            {
                _positionX = component.Value.x;
                _positionY = component.Value.y;
                _positionZ = component.Value.z;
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