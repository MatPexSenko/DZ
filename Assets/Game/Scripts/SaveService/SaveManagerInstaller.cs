using Game.Gameplay;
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
            this.Container.BindInterfacesAndSelfTo<SaveManager>().AsSingle().NonLazy();
            
            this.Container.BindInterfacesAndSelfTo<EntitysSerializer>().AsCached().NonLazy();
            this.Container.BindInterfacesAndSelfTo<TargetObjectSerializer>().AsCached().NonLazy();
            this.Container.Bind<IEncryptor>().To<AesEncryptor>().AsSingle().WithArguments("1234567891011");
        }
    }
}