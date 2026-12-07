using System.Text;
using Game.Gameplay;
using SampleGame;
using SampleGame.Gameplay;
using Unity.VisualScripting;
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
        [SerializeField]
        private string _fileName = "GameSave.txt";

        [SerializeField] private string _macKey = "0000000000000000001";
        
        [SerializeField]
        private string _uri = "http://127.0.0.1:8888";
        
        public override void InstallBindings()
        {
            byte[] macKey = Encoding.UTF8.GetBytes(_macKey);
            
            this.Container
                .Bind<FileLocalRepository>()
                .AsSingle()
                .WithArguments(_fileName, new ChecksumEncryptor());
            
             this.Container
                 .Bind<RemoteRepository>()
                 .AsSingle()
                 .WithArguments(_uri, new HMACEncryptor(new EmptyEncryptor(), macKey));
             
             this.Container.Bind<IRepository>().To<SyncRepository>().FromMethod(CreateAsyncRepository);
        }

        private SyncRepository CreateAsyncRepository()
        {
            return new SyncRepository(this.Container.Resolve<FileLocalRepository>(),
                this.Container.Resolve<RemoteRepository>() );
        }
    }
}
