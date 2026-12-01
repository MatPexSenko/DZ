using Game;
using Newtonsoft.Json.Linq;
using SampleGame.Common;
using UnityEngine;

namespace SampleGame.Gameplay
{
    //Can be extended
    public sealed class Team : MonoBehaviour, ISaveSerializer<TeamType>
    {
        ///Variable
        [field: SerializeField]
        public TeamType Type { get; set; }

        public TeamType Serialize()
        {
            return Type;
        }

        public void Deserialize(TeamType data)
        {
            Type = data;
        }
    }
}