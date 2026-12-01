using Game;
using Newtonsoft.Json.Linq;
using SampleGame.Common;
using UnityEngine;

namespace SampleGame.Gameplay
{
    //Can be extended
    public sealed class ResourceBag : MonoBehaviour, ISaveSerializer<(ResourceType, int)>
    {
        ///Variable
        [field: SerializeField]
        public ResourceType Type { get; set; }
        
        ///Variable
        [field: SerializeField]
        public int Current { get; set; }
        
        ///Const
        [field: SerializeField]
        public int Capacity { get; set; }
        
        public JObject Save()
        {
            return new JObject(new JProperty("Type", Type), new JProperty("Current", Current) );
        }

        public (ResourceType, int) Serialize()
        {
            return (Type, Current);
        }

        public void Deserialize((ResourceType, int) data)
        {
            Type = data.Item1;
            Current = data.Item2;
        }
    }
}