using MarathonSoundsPlayer;
using MarathonSoundsPlayer.Interfaces;
using NAudio.Dsp;
using NAudio.Effects;

namespace MarathonSoundGen.Controls
{
    public static class EffectParameters
    {

        #region Parameter Definitions

        public static readonly List<IUserParameter> AgcParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("TargetDb", -18f, -99f, 99f),
            new UserParameter<string, float>("MaxGainDb", 30f, -99f, 99f),
            new UserParameter<string, float>("MinGainDb", -20f, -99f, 99f),
            new UserParameter<string, float>("RmsWindowMs", 50f, 1f, 1000f),
            new UserParameter<string, bool>("UseVoiceDetection", true, false, true),
            new UserParameter<string, float>("AttackMs", 50f, 1f, 1000f),
            new UserParameter<string, float>("ReleaseMs", 400f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> BitCrusherParameters = new List<IUserParameter>
        {
            new UserParameter<string, int>("BitDepth", 8, 1, 32),
            new UserParameter<string, int>("TargetSampleRate", 22050, 0, 96000),
            new UserParameter<string, bool>("Smoothing", true, false, true),
        };

        public static readonly List<IUserParameter> ChorusParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("BaseDelayMs", 15f, 1f, 10000f),
            new UserParameter<string, float>("RateHz", 0.8f, 0.1f, 10000f),
            new UserParameter<string, float>("Feedback", 0f, 0f, 1f),
        };

        public static readonly List<IUserParameter> ComfortNoiseParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("LevelDb", -60f, -100f, 0f),
            new UserParameter<string, float>("Tone", 0.6f, 0f, 1f),
        };

        public static readonly List<IUserParameter> CompressorParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("ThresholdDb", -18f, -100f, 0f),
            new UserParameter<string, float>("Ratio", 4f, 1f, 1000f),
            new UserParameter<string, float>("KneeDb", 6f, 0f, 100f),
            new UserParameter<string, float>("MakeUpGainDb", 0f, 0f, 100f),
            new UserParameter<string, DetectorMode>("Detector", DetectorMode.Peak, DetectorMode.Peak, DetectorMode.Peak),
            new UserParameter<string, float>("RmsWindowMs", 10f, 1f, 1000f),
            new UserParameter<string, float>("AttackMs", 10f, 1f, 1000f),
            new UserParameter<string, float>("ReleaseMs", 100f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> ConvolutionReverbParameters = new List<IUserParameter>
        {
            new UserParameter<string, int>("PartitionSize", 256, 128, 1024), // Only powers of two from 128 to 1024
            // Need to provide it impulse response array float[], etc...
        };

        public static readonly List<IUserParameter> DcBlockerParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("CutoffFrequency", 20f, 0f, 30000f),
        };

        public static readonly List<IUserParameter> DeEsserParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("CrossoverFrequency", 6000f, 1f, 30000f),
            new UserParameter<string, float>("ThresholdDb", -30f, -100f, 0f),
            new UserParameter<string, float>("Ratio", 4f, 1f, 1000f),
            new UserParameter<string, float>("AttackMs", 1f, 1f, 1000f),
            new UserParameter<string, float>("ReleaseMs", 60f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> DelayParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("DelayMs", 350f, 1f, 5000f),
            new UserParameter<string, float>("Feedback", 0.4f, 0f, 1f),
            new UserParameter<string, float>("Damping", 0f, 0f, 1f),
            new UserParameter<string, bool>("TempoSync", false, false, true),
            new UserParameter<string, double>("Tempo", 120d, 1d, 1000d),
            new UserParameter<string, NoteDivision>("Division", NoteDivision.Quarter, NoteDivision.Quarter, NoteDivision.Quarter),
            new UserParameter<string, bool>("PingPong", false, false, true),
        };

        public static readonly List<IUserParameter> FlangerParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("BaseDelayMs", 1.5f, 1f, 5000f),
            new UserParameter<string, float>("DepthMs", 2f, 1f, 1000f),
            new UserParameter<string, float>("RateHz", 0.3f, 0f, 30000f),
            new UserParameter<string, float>("Feedback", 0.3f, -0.99f, 0.99f),
            // Supports sync to tempo
        };

        public static readonly List<IUserParameter> GateParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("ThresholdDb", -40f, -100f, 0f),
            new UserParameter<string, float>("RangeDb", -80f, -100f, 0f),
            new UserParameter<string, float>("Ratio", 10f, 1f, 1000f),
            new UserParameter<string, float>("HysteresisDb", 3f, 0f, 100f),
            new UserParameter<string, float>("AttackMs", 1f, 1f, 1000f),
            new UserParameter<string, float>("HoldMs", 10f, 1f, 1000f),
            new UserParameter<string, float>("ReleaseMs", 100f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> LimiterParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("CeilingDb", -0.3f, -100f, 0f),
            new UserParameter<string, float>("ReleaseMs", 50f, 1f, 1000f),
            new UserParameter<string, float>("LookaheadMs", 5f, 1f, 1000f),
            new UserParameter<string, bool>("TruePeak", true, false, true),
            new UserParameter<string, int>("OversampleFactor", 4, 1, 4), // only 1, 2, or 4
        };

        public static readonly List<IUserParameter> NoiseSuppressionParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("Aggressiveness", 1.5f, 0f, 100f),
            new UserParameter<string, float>("SpectralFloor", 0.08f, 0f, 1f),
            new UserParameter<string, float>("NoiseAdaptation", 0.05f, 0f, 1f),
            new UserParameter<string, int>("FrameSize", 512, 256, 2048), // Only powers of two from 256 to 2048
            // Supports multiple channel classes
        };

        public static readonly List<IUserParameter> PhaserParameters = new List<IUserParameter>
        {
            new UserParameter<string, int>("Stages", 4, 1, 100),
            new UserParameter<string, float>("MinFrequency", 300f, 1f, 30000f),
            new UserParameter<string, float>("MaxFrequency", 1500f, 1f, 30000f),
            new UserParameter<string, float>("RateHz", 0.5f, 0f, 30000f),
            new UserParameter<string, float>("Feedback", 0.3f, -0.99f, 0.99f),
        };

        public static readonly List<IUserParameter> ReverbParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("RoomSize", 0.5f, 0f, 1f),
            new UserParameter<string, float>("Damping", 0.5f, 0f, 1f),
            new UserParameter<string, float>("Width", 1f, 0f, 1f),
        };

        public static readonly List<IUserParameter> SaturationParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("DriveDb", 6f, 0.1f, 100f),
            new UserParameter<string, float>("OutputGainDb", 0f, -100f, 100f),
            new UserParameter<string, SaturationCurve>("Curve", SaturationCurve.Tanh, SaturationCurve.Tanh, SaturationCurve.Tanh),
            new UserParameter<string, int>("OversampleFactor", 4, 1, 4), // only 1, 2, or 4
        };

        public static readonly List<IUserParameter> StereoWidthParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("Width", 1f, 0f, 2f),
        };

        public static readonly List<IUserParameter> TransientShaperParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("AttackDb", 0f, -100f, 100f),
            new UserParameter<string, float>("SustainDb", 0f, -100f, 100f),
            new UserParameter<string, float>("FastMs", 2f, 1f, 1000f),
            new UserParameter<string, float>("SlowMs", 80f, 1f, 1000f),
        };

        public static readonly List<IUserParameter> TremoloParameters = new List<IUserParameter>
        {
            new UserParameter<string, float>("Depth", 0.5f, 0f, 1f),
            new UserParameter<string, float>("RateHz", 5f, 0.1f, 10000f),
            new UserParameter<string, LfoWaveform>("Waveform", LfoWaveform.Sine, LfoWaveform.Sine, LfoWaveform.Sine),
            new UserParameter<string, bool>("AutoPan", false, false, true),
            // Support sync to tempo
        };

        #endregion

        #region Public Members

        public static List<IUserParameter> GetParameters(IAudioEffect effect)
        {
            switch (effect)
            {
                case AutomaticGainControlEffect:
                    return AgcParameters;
                case BitCrusherEffect:
                    return BitCrusherParameters;
                case ChorusEffect:
                    return ChorusParameters;
                case ComfortNoiseEffect:
                    return ComfortNoiseParameters;
                case CompressorEffect:
                    return CompressorParameters;
                case ConvolutionReverbEffect:
                    return ConvolutionReverbParameters;
                case DcBlockerEffect:
                    return DcBlockerParameters;
                case DeEsserEffect:
                    return DeEsserParameters;
                case DelayEffect:
                    return DelayParameters;
                case FlangerEffect:
                    return FlangerParameters;
                case GraphicEqualizer:
                    throw new NotImplementedException();
                case GateEffect:
                    return GateParameters;
                case LimiterEffect:
                    return LimiterParameters;
                case MultibandCompressorEffect:
                    throw new NotImplementedException();
                case NoiseSuppressionEffect:
                    return NoiseSuppressionParameters;
                case PhaserEffect:
                    return PhaserParameters;
                case ReverbEffect:
                    return ReverbParameters;
                case SaturationEffect:
                    return SaturationParameters;
                case StereoWidthEffect:
                    return StereoWidthParameters;
                case TransientShaperEffect:
                    return TransientShaperParameters;
                case TremoloEffect:
                    return TremoloParameters;
                default:
                    throw new NotImplementedException();
            }
        }

        #endregion

    }
}
