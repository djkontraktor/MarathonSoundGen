using MarathonFileUtils.Sounds.SoundsFiles;
using MarathonSoundGen.Controls.SoundSourceControls;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using System.ComponentModel;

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
        private SoundBehaviorType mType;
        private SoundsFile mSoundsFile;
        private readonly List<EffectTab> mEffectTabs;
        private readonly BindingList<ObservableAudioEffect> mEffects;

        #endregion

        #region Constructor

        public SoundSourceControl(SoundSource soundSource, SoundsFile soundsFile)
        {
            ArgumentNullException.ThrowIfNull(soundSource);

            InitializeComponent();

            mEffects = new BindingList<ObservableAudioEffect>();
            mEffectTabs = new List<EffectTab>();

            mSoundSource = soundSource;
            mSoundsFile = soundsFile;

            Init();
        }

        #endregion

        #region Public Members

        public EffectTab AddEffect(ObservableAudioEffect effect)
        {
            ArgumentNullException.ThrowIfNull(effect);

            EffectControl editor = new EffectControl(effect);
            editor.Dock = DockStyle.Fill;

            TabPage page = new TabPage();
            page.Text = GetEffectTabTitle(effect);
            page.Controls.Add(editor);

            EffectTab tab = new EffectTab(effect, page, editor);

            // Optionally make the association directly accessible
            // from the TabPage itself.
            page.Tag = tab;

            mEffects.Add(effect);
            mEffectTabs.Add(tab);
            effects_TabControl.TabPages.Add(page);
            SoundSource.SoundBehavior.Effects.Add(effect);

            effect.PropertyChanged += Effect_PropertyChanged;
            tab.Editor.EffectChanged += EffectControl_PropertyChanged;

            return tab;
        }

        public void RemoveSelectedEffect()
        {
            TabPage selectedPage = effects_TabControl.SelectedTab;

            if (selectedPage == null)
            {
                return;
            }

            EffectTab tab = selectedPage.Tag as EffectTab;

            if (tab != null)
            {
                RemoveEffect(tab);
            }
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
            mPotControl.Dock = DockStyle.Fill;
            mSampleControl.Dock = DockStyle.Fill;
            outer_SplitContainer.Panel1.Controls.Add(mSampleControl);
            sub_SplitContainer.Panel1.Controls.Add(mPotControl);
            mSampleControl.SampleChanged += SampleChanged;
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

        private void Effect_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {

        }

        private void EffectControl_PropertyChanged(object? sender, EventArgs e)
        {
            
        }

        private static string GetEffectTabTitle(ObservableAudioEffect effect)
        {
            return string.IsNullOrWhiteSpace(effect.Name) ? "New Effect" : effect.Name;
        }

        private EffectTab FindEffectTab(ObservableAudioEffect effect)
        {
            foreach (EffectTab tab in mEffectTabs)
            {
                if (ReferenceEquals(tab.Effect, effect))
                {
                    return tab;
                }
            }

            return null;
        }

        private void RemoveEffect(EffectTab tab)
        {
            if (tab == null)
            {
                return;
            }

            tab.Effect.PropertyChanged -= Effect_PropertyChanged;
            tab.Editor.EffectChanged -= EffectControl_PropertyChanged;

            effects_TabControl.TabPages.Remove(tab.Page);
            mEffectTabs.Remove(tab);
            mEffects.Remove(tab.Effect);
            SoundSource.SoundBehavior.Effects.Remove(tab.Effect);

            tab.Editor.Dispose();
            tab.Page.Dispose();
        }

        #endregion

    }
}
