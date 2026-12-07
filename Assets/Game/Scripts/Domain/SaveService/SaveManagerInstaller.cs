using Game.Gameplay;
using Modules.Entities;
using SampleGame;
using UnityEngine;
using Zenject;

namespace Game
{
    [CreateAssetMenu(
        fileName = "SaveManagerInstaller",
        menuName = "Zenject/SaveManager"
    )]
    public sealed class SaveManagerInstaller : ScriptableObjectInstaller
    {
        public override void InstallBindings()
        {
            this.Container.BindInterfacesAndSelfTo<SaveManager>().AsSingle();

            this.Container.BindInterfacesAndSelfTo<EntitiesSerializer>().AsSingle();

            this.Container.BindInterfacesAndSelfTo<ComponentSerializer>().AsSingle();
        }
    }
}