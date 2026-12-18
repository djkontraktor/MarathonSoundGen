using MarathonSoundGen.Controls.BaseControls;
using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.SoundProperties;
using System.ComponentModel;

namespace MarathonSoundGen.Controls.SoundSourceControls
{
    public partial class SoundSourcePotControl : PotControl<SoundPropertyName>, IPotControl<SoundPropertyName>
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<UserParameter<SoundPropertyName, float>> Parameters
        {
            get
            {
                return mParameters;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<LabeledPot<SoundPropertyName>> Pots
        {
            get
            {
                return mPots;
            }
        }

        private SoundBehaviorType mType;

        public SoundSourcePotControl(SoundBehaviorType mType) : base()
        {
            InitializeComponent();
            this.mType = mType;
            ConstructBase();
        }

        protected override void PopulateParameters()
        {
            switch (mType)
            {
                case SoundBehaviorType.Ambient:
                    mParameters = new List<UserParameter<SoundPropertyName, float>>(AllProperties.AmbientSoundParameters);
                    break;
                case SoundBehaviorType.Random:
                    mParameters = new List<UserParameter<SoundPropertyName, float>>(AllProperties.RandomSoundParameters);
                    break;
                case SoundBehaviorType.Platform:
                    mParameters = new List<UserParameter<SoundPropertyName, float>>(AllProperties.PlatformSoundParameters);
                    break;
            }
        }
    }
}
