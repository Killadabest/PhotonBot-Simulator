using PhotonBotSimulator.Patches;
using UnityEngine;

namespace PhotonBotSimulator
{
    public sealed class ModController : MonoBehaviour
    {
        public SoundPlayer Sounds { get; private set; } = null!;
        public SpazController Spaz { get; private set; } = null!;
        public bool SpazHeadEnabled { get; private set; }
        public bool SpazHandsEnabled { get; private set; }
        public bool AutoRpcProtection { get; set; } = true;

        private NormalGui _gui = null!;

        private void Awake()
        {
            Sounds = gameObject.AddComponent<SoundPlayer>();
            Spaz = gameObject.AddComponent<SpazController>();
            _gui = gameObject.AddComponent<NormalGui>();
            _gui.Setup(this);
        }

        private void Update()
        {
            if (AutoRpcProtection && (SpazHeadEnabled || SpazHandsEnabled))
                Safety.RPCProtection();
        }

        public void ToggleSpazHead()
        {
            SpazHeadEnabled = !SpazHeadEnabled;
            if (SpazHeadEnabled)
                Spaz.EnableSpazHead();
            else
                Spaz.DisableSpazHead();
        }

        public void ToggleSpazHands()
        {
            SpazHandsEnabled = !SpazHandsEnabled;
            if (SpazHandsEnabled)
                Spaz.EnableSpazHands();
            else
                Spaz.DisableSpazHands();
        }

        public void RunRpcProtectionNow()
        {
            Safety.RPCProtection();
        }
    }
}
