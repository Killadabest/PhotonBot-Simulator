using BepInEx;
using UnityEngine;

namespace PhotonBotSimulator
{
    [BepInPlugin(PluginInfo.Guid, PluginInfo.Name, PluginInfo.Version)]
    public sealed class Plugin : BaseUnityPlugin
    {
        private GameObject? _root;

        private void Awake()
        {
            _root = new GameObject("PhotonBotSimulator Root");
            DontDestroyOnLoad(_root);
            _root.AddComponent<ModController>();
        }

        private void OnDestroy()
        {
            if (_root != null)
                Destroy(_root);
        }
    }
}
