using System.Collections.Generic;
using Modules.Entities;
using Newtonsoft.Json.Linq;
using SampleGame.Common;
using SampleGame.Gameplay;
using UnityEngine;

namespace Game
{
    public interface ISerializableComponent
    {
        string Key => this.GetType().Name;

        JToken Serialize(IComponentSerializer visitor);

        void Deserialize(IComponentSerializer visitor, JToken data);
    }

    public interface IComponentSerializer
    {
        JToken Serialize(TargetObject component);
        JToken Serialize(Countdown component);
        JToken Serialize(DestinationPoint component);
        JToken Serialize(Health component);
        JToken Serialize(ProductionOrder component);
        JToken Serialize(ResourceBag component);
        JToken Serialize(Team component);
        
        void Deserialize(TargetObject component, JToken data);
        void Deserialize(Countdown component, JToken data);
        void Deserialize(DestinationPoint component, JToken data);
        void Deserialize(Health component, JToken data);
        void Deserialize(ProductionOrder component, JToken data);
        void Deserialize(ResourceBag component, JToken data);
        void Deserialize(Team component, JToken data);
    }
    
    public class ComponentSerializer : IComponentSerializer
    {
        private readonly EntityWorld _entityWorld;
        private readonly EntityCatalog _entityCatalog;

        public ComponentSerializer(EntityWorld entityWorld, EntityCatalog entityCatalog)
        {
            _entityWorld = entityWorld;
            _entityCatalog = entityCatalog;
        }
        
        public JToken Serialize(TargetObject component)
        {
            var data = new TargetObject.TargetObjectData(component);

            return JToken.FromObject(data);
        }

        public JToken Serialize(Countdown component)
        {
            return JToken.FromObject(component.Current);
        }

        public JToken Serialize(DestinationPoint component)
        {
            var data = new DestinationPoint.PointPosition(component);
            
            return JToken.FromObject(data);
        }

        public JToken Serialize(Health component)
        {
            return JToken.FromObject(component.Current);
        }

        public JToken Serialize(ProductionOrder component)
        {
            var savedQueue = new List<string>();
            foreach (var config in component.Queue)
            {
                savedQueue.Add(config.Name);
            }
            return JToken.FromObject(savedQueue.ToArray());
        }

        public JToken Serialize(ResourceBag component)
        {
            return JToken.FromObject((component.Type, component.Current));
        }

        public JToken Serialize(Team component)
        {
            return JToken.FromObject(component.Type);
        }

        public void Deserialize(TargetObject component, JToken data)
        {
            var targetData = data.ToObject<TargetObject.TargetObjectData>();

            if (targetData.TargetId >= 0)
            {
                component.Value = _entityWorld.Get(targetData.TargetId);
            }
        }

        public void Deserialize(Countdown component, JToken data)
        {
            component.Current = data.ToObject<float>();
        }

        public void Deserialize(DestinationPoint component, JToken data)
        {
            var pointData = data.ToObject<DestinationPoint.PointPosition>();
            
            component.Value = new Vector3(pointData.PositionX, pointData.PositionY, pointData.PositionZ);
        }

        public void Deserialize(Health component, JToken data)
        {
            component.Current = data.ToObject<int>();
        }

        public void Deserialize(ProductionOrder component, JToken data)
        {
            var order = data.ToObject<string[]>();

            var queue = new List<EntityConfig>();

            foreach (var name in order)
            {
                if(_entityCatalog.FindConfig(name, out var config))
                    queue.Add(config);
            }
            component.Queue = queue;
        }

        public void Deserialize(ResourceBag component, JToken data)
        {
            var componentData = data.ToObject<(ResourceType, int)>();
            
            component.Type = componentData.Item1;
            component.Current = componentData.Item2;
        }

        public void Deserialize(Team component, JToken data)
        {
            component.Type = data.ToObject<TeamType>();
        }
    }
}