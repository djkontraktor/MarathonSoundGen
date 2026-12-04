using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Gui;
using System.ComponentModel;

namespace MarathonSoundGen.Controls
{
    public partial class PotControl : UserControl, IPotControl
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<FloatParameter> Parameters { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<LabeledPot> Pots { get; set; }

        private FlowLayoutPanel mPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
        };

        private SoundBehaviorType mType;

        public PotControl(SoundBehaviorType type)
        {
            InitializeComponent();
            Pots = new List<LabeledPot>();
            mType = type;
            PopulateParameters();
            PopulateControls();
        }

        public Pot GetPot(SoundPropertyName type)
        {
            return Pots.Where(p => p.ParamType.Equals(type)).FirstOrDefault().Pot;
        }

        private void PopulateParameters()
        {
            switch (mType)
            {
                case SoundBehaviorType.Ambient:
                    Parameters = new List<FloatParameter>(AllProperties.AmbientSoundParameters);
                    break;
                case SoundBehaviorType.Random:
                    Parameters = new List<FloatParameter>(AllProperties.RandomSoundParameters);
                    break;
                case SoundBehaviorType.Platform:
                    Parameters = new List<FloatParameter>(AllProperties.PlatformSoundParameters);
                    break;
            }
        }

        private void PopulateControls()
        {
            foreach (FloatParameter p in Parameters)
            {
                LabeledPot pot = new LabeledPot(p);
                Pots.Add(pot);
                mPanel.Controls.Add(pot);
            }

            this.Controls.Add(mPanel);
        }

    }
}
