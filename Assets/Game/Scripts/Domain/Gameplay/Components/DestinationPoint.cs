using System.Runtime.Serialization;
using Game;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    
    //Can be extended
    public sealed class DestinationPoint : MonoBehaviour, ISaveSerializer<float[]>
    {
        ///Variable
        [field: SerializeField]
        public Vector3 Value { get; set; }


        public float[] Serialize()
        {
            return new float[]{Value.x,Value.y,Value.z};
        }

        public void Deserialize(float[] data)
        {
            Value = new Vector3(data[0], data[1], data[2]);
        }
    }
}