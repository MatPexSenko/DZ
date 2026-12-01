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

    public sealed class ComponentSaveData
    {
        public string Key;
        public JToken State;
    }
    
    public sealed class EntitysSerializer : ISaveSerializer<EntitySaveData[]>
    {
        public string Key => "Entitys";
        
        private readonly EntityWorld _entityWorld;

        public EntitysSerializer(EntityWorld entityWorld)
        {
            _entityWorld = entityWorld;
        }
        
        public EntitySaveData[] Serialize()
        {
            var entities = _entityWorld.GetAll();
            
            var result = new EntitySaveData[entities.Count()];
            int index = 0;

            foreach (var entity in entities)
            {
                var components = entity.gameObject.GetComponents<ISaveSerializer>();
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
                        State = component.Serialize()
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
                
                var gameObject = _entityWorld.Spawn(entity.Name, pos, quaternion).gameObject;
                
                foreach(var component in gameObject.GetComponents<ISaveSerializer>())
                {
                    foreach (var componentData in entity.Components)
                    {
                        if (component.Key == componentData.Key)
                        {
                            component.Deserialize(componentData.State);
                        }
                    }
                }
            }
        }
    }
}
