using MarathonSoundsPlayer;
using MarathonSoundsPlayer.Interfaces;

namespace MarathonSoundGen.Controls
{
    public static class EffectParameters
    {
        public static readonly List<IUserParameter> AgcParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("Target (dB)", -18f, -99f, 99f),
            new UserParameter<string, float>("Max Gain (dB)", 30f, -99f, 99f),
            new UserParameter<string, float>("Min Gain (dB)", -20f, -99f, 99f),
            new UserParameter<string, float>("RMS Detector Window (ms)", 50f, 1f, 1000f),
            new UserParameter<string, bool>("Voice Detection", true, false, true),
            new UserParameter<string, float>("Attack (ms)", 50f, 1f, 1000f),
            new UserParameter<string, float>("Release (ms)", 400f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> ReverbParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("Room Size", 0.5f, 0f, 1f),
            new UserParameter<string, float>("Damping", 0.5f, 0f, 1f),
            new UserParameter<string, float>("Width", 1f, 0f, 1f),
        };
    }
}
