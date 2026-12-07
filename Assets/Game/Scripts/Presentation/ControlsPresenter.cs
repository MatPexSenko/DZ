using System;
using Cysharp.Threading.Tasks;

namespace Game.Gameplay
{
    public sealed class ControlsPresenter : IControlsPresenter
    {
        private SaveManager _saveManager;
        private VersionService _versionService;
        public ControlsPresenter(SaveManager saveManager, VersionService versionService)
        {
            _saveManager = saveManager;
            _versionService = versionService;
        }
        
        public void Save(Action<bool, int> callback)
        {
            _saveManager.Save(_versionService.GetCurrentVersion()).Forget();
        }

        public void Load(string version, Action<bool, int> callback)
        {
            _saveManager.Load(version).Forget();
        }
    }
}
