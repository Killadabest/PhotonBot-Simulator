namespace PhotonBotSimulator.Patches
{
    public static class Torso
    {
        public enum PoseMode
        {
            Spin,
            Idle
        }

        public static bool enabled;
        public static PoseMode mode = PoseMode.Spin;
    }
}
