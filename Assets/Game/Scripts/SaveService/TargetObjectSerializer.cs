using System.Collections.Generic;
using Game;
using Modules.Entities;
using SampleGame.Gameplay;

namespace SampleGame
{
    public struct TargetObjectData
    {
        public int OwnerId;
        
        public int TargetId;
    }
    public sealed class TargetObjectSerializer : ISaveSerializer<TargetObjectData[]>
    {
        private readonly EntityWorld _entityWorld;

        public TargetObjectSerializer(EntityWorld world)
        {
            _entityWorld = world;
        }
        
        public string Key => "targetObjectComponents";
        public TargetObjectData[] Serialize()
        {
            var data = new List<TargetObjectData>();

            foreach (Entity owner in _entityWorld.GetAll())
            {
                if (!owner.TryGetComponent<TargetObject>(out var component))
                    continue;
                
                int targetId = component.Value ? component.Value.Id : -1 ;

                data.Add(new TargetObjectData
                {
                    OwnerId = owner.Id,
                    TargetId = targetId
                });
            }

            return data.ToArray();
        }

        public void Deserialize(TargetObjectData[] data)
        {
            foreach (TargetObjectData link in data)
            {
                Entity owner = _entityWorld.Get(link.OwnerId);

                if (!owner.TryGetComponent<TargetObject>(out var component) || link.TargetId <0)
                    continue;

                component.Value = link.TargetId is int targetId
                    ? _entityWorld.Get(targetId)
                    : null;
            }
        }
    }
}