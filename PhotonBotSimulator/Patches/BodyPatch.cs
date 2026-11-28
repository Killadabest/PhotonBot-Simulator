using Object = UnityEngine.Object;

namespace PhotonBotSimulator.Patches
{
    public static class BodyPatch
    {
        private static Object? recBodyRotary;

        public static void SetBodyPatch(bool enabled, Torso.PoseMode mode = Torso.PoseMode.Spin)
        {
            Torso.enabled = enabled;
            Torso.mode = mode;

            if (enabled)
                recBodyRotary = null;

            if (!enabled && recBodyRotary != null)
                Object.Destroy(recBodyRotary);
        }
    }
}
