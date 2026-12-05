using MarathonFileUtils.Sounds.SoundsFiles;
using MarathonSoundGen.Controls.SoundSourceControls;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.Interfaces;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundGen.Controls
{
    public partial class SoundSourceControl : UserControl
    {

        #region Public Properties

        public SoundSource SoundSource
        {
            get
            {
                return mSoundSource;
            }
        }

        #endregion

        #region Private Properties

        private SoundSource mSoundSource;
        private SoundSourcePotControl mPotControl;
        private SampleControl mSampleControl;
        private EffectControl mEffectControl;
        private SoundBehaviorType mType;
        private SoundsFile mSoundsFile;

        #endregion

        #region Constructor

        public SoundSourceControl(SoundSource soundSource, SoundsFile soundsFile)
        {
            ArgumentNullException.ThrowIfNull(soundSource);

            InitializeComponent();

            mSoundSource = soundSource;
            mSoundsFile = soundsFile;

            Init();
        }

        #endregion

        #region Private Members

        private void Init()
        {
            PlaceControls();
            ClearBindings();
            BindProperties();
        }

        private void PlaceControls()
        {
            switch (mSoundSource.SoundBehavior)
            {
                case IAmbientSoundBehavior:
                    mType = SoundBehaviorType.Ambient;
                    break;
                case IRandomSoundBehavior:
                    mType = SoundBehaviorType.Random;
                    break;
                case IPlatformSoundBehavior:
                    mType = SoundBehaviorType.Platform;
                    break;
            }

            mPotControl = new SoundSourcePotControl(mType);
            mSampleControl = new SampleControl(mType, mSoundsFile);
            mEffectControl = new EffectControl();
            mPotControl.Dock = DockStyle.Fill;
            mSampleControl.Dock = DockStyle.Fill;
            outer_SplitContainer.Panel1.Controls.Add(mSampleControl);
            sub_SplitContainer.Panel1.Controls.Add(mPotControl);
            sub_SplitContainer.Panel2.Controls.Add(mEffectControl);
            mSampleControl.SampleChanged += SampleChanged;
            mEffectControl.EffectChanged += EffectChanged;
        }

        private void EffectChanged(object? sender, EventArgs e)
        {
            mSoundSource.SoundBehavior.Effects = new ObservableCollection<IAudioEffect>() { mEffectControl.Effect };
        }

        private void BindProperties()
        {
            ISoundBehavior soundBehavior = mSoundSource.SoundBehavior;
            IAmbientSoundBehavior asb = soundBehavior as IAmbientSoundBehavior;
            IRandomSoundBehavior rsb = soundBehavior as IRandomSoundBehavior;
            IPlatformSoundBehavior psb = soundBehavior as IPlatformSoundBehavior;

            BindPot(SoundPropertyName.Pitch, soundBehavior);

            if (asb != null || rsb != null)
            {
                BindPot(SoundPropertyName.DeltaPitch, soundBehavior);
                BindPot(SoundPropertyName.DeltaPitchOffset, soundBehavior);
                BindPot(SoundPropertyName.Volume, soundBehavior);
                BindPot(SoundPropertyName.DeltaVolume, soundBehavior);
                BindPot(SoundPropertyName.DeltaVolumeOffset, soundBehavior);
                BindPot(SoundPropertyName.Pan, soundBehavior);
                BindPot(SoundPropertyName.DeltaPan, soundBehavior);
                BindPot(SoundPropertyName.DeltaPanOffset, soundBehavior);
            }

            if (rsb != null)
            {
                BindPot(SoundPropertyName.Period, soundBehavior);
                BindPot(SoundPropertyName.DeltaPeriod, soundBehavior);
                BindPot(SoundPropertyName.DeltaPeriodOffset, soundBehavior);
            }

            if (psb != null)
            {
                BindPot(SoundPropertyName.ExtendedVolume, soundBehavior);
                BindPot(SoundPropertyName.RetractedVolume, soundBehavior);
                BindPot(SoundPropertyName.ExtendedPan, soundBehavior);
                BindPot(SoundPropertyName.RetractedPan, soundBehavior);
                BindPot(SoundPropertyName.ExtendSpeed_WU_s, soundBehavior);
                BindPot(SoundPropertyName.RetractSpeed_WU_s, soundBehavior);
                BindPot(SoundPropertyName.ExtendDelay_s, soundBehavior);
                BindPot(SoundPropertyName.RetractDelay_s, soundBehavior);
                BindPot(SoundPropertyName.Distance_WU, soundBehavior);
            }
        }

        private void BindPot(SoundPropertyName property, ISoundBehavior behavior)
        {
            mPotControl.GetPot(property).DataBindings.Add("Value", behavior, property.ToString(), false, DataSourceUpdateMode.OnPropertyChanged);
        }

        private void ClearBindings()
        {
            mPotControl.DataBindings.Clear();
        }

        private void SampleChanged(object? sender, EventArgs e)
        {
            ISoundBehavior soundBehavior = mSoundSource.SoundBehavior;
            IAmbientSoundBehavior asb = soundBehavior as IAmbientSoundBehavior;
            IRandomSoundBehavior rsb = soundBehavior as IRandomSoundBehavior;
            IPlatformSoundBehavior psb = soundBehavior as IPlatformSoundBehavior;

            if (asb != null)
            {
                asb.Sound = mSampleControl.SelectedSlots[SamplePropertyName.Sound];
            }

            if (rsb != null)
            {
                rsb.Sound = mSampleControl.SelectedSlots[SamplePropertyName.Sound];
            }

            if (psb != null)
            {
                psb.PlatformStartExtendSound = mSampleControl.SelectedSlots[SamplePropertyName.PlatformStartExtendSound];
                psb.PlatformStopExtendSound = mSampleControl.SelectedSlots[SamplePropertyName.PlatformStopExtendSound];
                psb.PlatformStartRetractSound = mSampleControl.SelectedSlots[SamplePropertyName.PlatformStartRetractSound];
                psb.PlatformStopRetractSound = mSampleControl.SelectedSlots[SamplePropertyName.PlatformStopRetractSound];
                psb.PlatformRunningSound = mSampleControl.SelectedSlots[SamplePropertyName.PlatformRunningSound];
            }
        }

        #endregion

    }
}
