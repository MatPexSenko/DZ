using System;
using System.Collections.Generic;
using System.Linq;
using Modules.Entities;
using Newtonsoft.Json.Linq;
using SampleGame.Gameplay;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game
{
    public struct EntitySaveData
    {
        public int EntityId;
        
        public string Name;
        
        public float[] Position;
        public float[] Rotation;
        public List<ComponentSaveData> Components;
    }

    public struct ComponentSaveData
    {
        public string Key;
        public JToken State;
    }
    
    public sealed class EntitiesSerializer : ISaveSerializer<EntitySaveData[]>
    {
        public string Key => "Entities";
        
        private readonly EntityWorld _entityWorld;
        
        private readonly ComponentSerializer _componentSerializer;

        public EntitiesSerializer(EntityWorld entityWorld, ComponentSerializer componentSerializer)
        {
            _entityWorld = entityWorld;
            _componentSerializer = componentSerializer;
        }
        
        public EntitySaveData[] Serialize()
        {
            var entities = _entityWorld.GetAll();
            
            var result = new EntitySaveData[entities.Count()];
            int index = 0;

            foreach (var entity in entities)
            {
                var components = entity.gameObject.GetComponents<ISerializableComponent>();
                Transform transform = entity.transform;
                Vector3 position = transform.position;
                Quaternion rotation = transform.rotation;
                
                var data = new EntitySaveData
                {
                    EntityId = entity.Id,
                    Name = entity.Name,
                    Position = new[] { position.x, position.y, position.z },
                    Rotation = new[] { rotation.x, rotation.y, rotation.z, rotation.w },
                    Components = new List<ComponentSaveData>()
                };
                foreach (var component in components)
                {
                    data.Components.Add(new ComponentSaveData
                    {
                        Key = component.Key,
                        State = component.Serialize(_componentSerializer)
                    });
                }
                result[index++] = data;
            }
            return result;
        }

        public void Deserialize(EntitySaveData[] data)
        {
            _entityWorld.DestroyAll();

            foreach (var entity in data)
            {
                Vector3 pos = new Vector3(entity.Position[0], entity.Position[1], entity.Position[2]);
                Quaternion quaternion = new Quaternion(entity.Rotation[0], entity.Rotation[1], entity.Rotation[2], entity.Rotation[3]);
                _entityWorld.Spawn(entity.Name, pos, quaternion, entity.EntityId);
            }

            foreach (var entity in data)
            {
                var gameObject = _entityWorld.Get(entity.EntityId);
                
                foreach(var component in gameObject.GetComponents<ISerializableComponent>())
                {
                    foreach (var componentData in entity.Components)
                    {
                        if (component.Key == componentData.Key)
                        {
                            component.Deserialize(_componentSerializer,componentData.State);
                        }
                    }
                }
            }
        }
    }
}
