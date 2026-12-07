using UnityEngine;

namespace Game
{
    public class VersionService
    {
        private const string VersionKey = "save_version";
        private int _currentVersion;

        public VersionService()
        {
            _currentVersion = PlayerPrefs.GetInt(VersionKey, 1);
        }

        public string GetCurrentVersion()
        {
            var version = _currentVersion.ToString();
            
            PlayerPrefs.SetInt(VersionKey, ++_currentVersion);
            PlayerPrefs.Save();
            
            return version;
        }
    }
}