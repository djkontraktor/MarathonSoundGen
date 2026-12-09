using MarathonSoundsPlayer;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using NAudio.Effects;
using NAudio.Gui;
using System.ComponentModel;
using System.Data;

namespace MarathonSoundGen.Controls
{
    public partial class EffectControl : UserControl
    {
        public EventHandler EffectChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<IUserParameter> Parameters { get; set; } = new List<IUserParameter>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<LabeledPot<string>> Pots { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<CheckBox> CheckBoxes { get; set; }

        private FlowLayoutPanel mPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
        };

        private CheckBox mBypassCheckBox = new CheckBox { Name = "Bypass", Text = "Bypass", Appearance = Appearance.Button, Checked = false };
        private LabeledPot<string> mMixPot = new LabeledPot<string>(new UserParameter<string, float>("Mix", 1f, 0f, 1f));

        public ObservableAudioEffect Effect;

        public EffectControl(ObservableAudioEffect effect)
        {
            InitializeComponent();

            Pots = new List<LabeledPot<string>>
            {
                mMixPot,
            };

            CheckBoxes = new List<CheckBox>
            {
                mBypassCheckBox,
            };

            mMixPot.Pot.ValueChanged += MixChanged;
            mBypassCheckBox.CheckedChanged += BypassChanged;

            this.Controls.Add(mBypassCheckBox);
            this.Controls.Add(mMixPot);

            Effect = effect;
            PopulateParameters();
            PopulateControls();
        }

        public EffectControl()
        {
            InitializeComponent();

            Pots = new List<LabeledPot<string>>
            {
                mMixPot,
            };

            CheckBoxes = new List<CheckBox>
            {
                mBypassCheckBox,
            };

            mMixPot.Pot.ValueChanged += MixChanged;
            mBypassCheckBox.CheckedChanged += BypassChanged;

            this.Controls.Add(mBypassCheckBox);
            this.Controls.Add(mMixPot);

            PopulateParameters();
            PopulateControls();
        }

        private void MixChanged(object? sender, EventArgs e)
        {
            HandleEffectChanged();
        }

        private void BypassChanged(object? sender, EventArgs e)
        {
            HandleEffectChanged();
        }

        public Pot GetPot(string type)
        {
            return Pots.Where(p => p.ParamType.Equals(type)).FirstOrDefault().Pot;
        }

        private void PopulateParameters()
        {
            switch (Effect.Effect)
            {
                case AutomaticGainControlEffect:
                    Parameters = EffectParameters.AgcParameters;
                    break;
                case BitCrusherEffect:
                    break;
                case ChorusEffect:
                    break;
                case ComfortNoiseEffect:
                    break;
                case CompressorEffect:
                    break;
                case ConvolutionReverbEffect:
                    break;
                case DcBlockerEffect:
                    break;
                case DeEsserEffect:
                    break;
                case DelayEffect:
                    break;
                case FlangerEffect:
                    break;
                case GraphicEqualizer:
                    break;
                case GateEffect:
                    break;
                case LimiterEffect:
                    break;
                case MultibandCompressorEffect:
                    break;
                case NoiseSuppressionEffect:
                    break;
                case PhaserEffect:
                    break;
                case ReverbEffect:
                    Parameters = EffectParameters.ReverbParameters;
                    break;
                case SaturationEffect:
                    break;
                case StereoWidthEffect:
                    break;
                case TransientShaperEffect:
                    break;
                case TremoloEffect:
                    break;
            }
        }

        private void PopulateControls()
        {
            foreach (IUserParameter p in Parameters)
            {
                if (p is UserParameter<string, float> floatParam)
                {
                    LabeledPot<string> pot = new LabeledPot<string>(floatParam);
                    Pots.Add(pot);
                    mPanel.Controls.Add(pot);
                }
                else if (p is UserParameter<string, bool> boolParam)
                {
                    CheckBox cb = new CheckBox { Name = boolParam.ID, Text = boolParam.ID, Checked = boolParam.Default, Appearance = Appearance.Button };
                    CheckBoxes.Add(cb);
                    mPanel.Controls.Add(cb);
                }
            }

            this.Controls.Add(mPanel);
        }

        protected void HandleEffectChanged()
        {
            EventHandler handler = EffectChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

    }
}
