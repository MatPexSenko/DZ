using System;
using Cysharp.Threading.Tasks;

namespace Game.Gameplay
{
    public sealed class ControlsPresenter : IControlsPresenter
    {
        private SaveManager _saveManager;
        private int Version = 1;
        public ControlsPresenter(SaveManager saveManager)
        {
            _saveManager = saveManager;
        }
        
        public void Save(Action<bool, int> callback)
        {
            _saveManager.Save(Version.ToString()).Forget();
            Version++;
        }

        public void Load(string version, Action<bool, int> callback)
        {
            _saveManager.Load(version).Forget();
        }
    }
}
