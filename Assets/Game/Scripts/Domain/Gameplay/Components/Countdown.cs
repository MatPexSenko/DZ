using Game;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace SampleGame.Gameplay
{
    //Can be extended
    public sealed class Countdown : MonoBehaviour , ISaveSerializer<float>
    {
        ///Variable
        [field: SerializeField]
        public float Current { get; set; }

        ///Const
        [field: SerializeField]
        public float Duration { get; private set; }

        public float Serialize()
        {
            return Current;
        }

        public void Deserialize(float data)
        {
            Current = data;
        }
    }
}