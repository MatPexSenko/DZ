using Game.Gameplay;
using UnityEngine;
using Zenject;

namespace Game
{
    [CreateAssetMenu(
        fileName = "ControlsPresenterInstaller",
        menuName = "Zenject/ControlsPresenter"
    )]
    public sealed class ControlsPresenterInstaller : ScriptableObjectInstaller
    {
        public override void InstallBindings()
        {
            this.Container.BindInterfacesAndSelfTo<ControlsPresenter>().AsSingle().NonLazy();
            
            this.Container.BindInterfacesAndSelfTo<VersionService>().AsSingle().NonLazy();
        }
    }
}