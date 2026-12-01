using Game.Gameplay;
using SampleGame;
using SampleGame.Gameplay;
using UnityEngine;
using Zenject;

namespace Game
{
    
    [CreateAssetMenu(
        fileName = "RepositoryInstaller",
        menuName = "Zenject/Repository"
    )]
    public sealed class RepositoryInstaller : ScriptableObjectInstaller
    {
        // [SerializeField]
        // private string _fileName = "GameSave.txt";  
        
        [SerializeField]
        private string _uri = "http://127.0.0.1:8888";
        
        public override void InstallBindings()
        {
            // this.Container
            //     .BindInterfacesAndSelfTo<FileLocalRepository>()
            //     .AsSingle()
            //     .WithArguments(_fileName);
            
            this.Container
                .BindInterfacesAndSelfTo<RemoteRepository>()
                .AsSingle()
                .WithArguments(_uri);
        }
    }
}
