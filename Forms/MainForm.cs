using MarathonFileUtils.Sounds;
using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundGen.Controls;
using MarathonSoundGen.Controls.Effects;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.Interfaces;
using MarathonSoundsPlayer.SoundBehavior;
using MarathonSoundsPlayer.SoundProperties;
using NAudio.Effects;
using System.Collections.ObjectModel;

namespace MarathonSoundGen.Forms
{
    public partial class MainForm : Form
    {

        #region Public Properties

        public Dictionary<TabPage, SoundSource> SoundSourcePages = new Dictionary<TabPage, SoundSource>();

        #endregion

        #region Private Properties

        private readonly SoundEngine mSoundEngine;

        private TabPage mSelectedPage;

        #endregion

        #region Form Lifecycle

        public MainForm()
        {
            InitializeComponent();
            this.FormClosing += MainForm_FormClosing;
            mSoundEngine = new SoundEngine(44100, 50);
            EnsureValidSelectedTab();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            mSoundEngine.Dispose();
        }

        #endregion

        #region Control Callbacks

        private void LoadSoundscapeFileClick(object sender, EventArgs e)
        {
            string filePath = PromptSelectSoundscapeFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                List<SoundSource> soundSources = mSoundEngine.LoadFromFile(filePath, out string soundsFilePath);

                foreach (SoundSource soundSource in soundSources)
                {
                    SoundSourceTabPage tabPage = new SoundSourceTabPage(soundSource, SoundSourceType.Ambient);
                    tabPage.SoundPropertyChanged += SoundPropertyChanged;
                    tabPage.SampleChanged += SampleChanged;
                    tabPage.PlaybackToggled += PlaybackToggled;
                    SoundSourcePages.Add(tabPage, soundSource);
                }

                UpdateControls();
            }
        }

        private void SaveSoundscapeFileClick(object sender, EventArgs e)
        {
            string filePath = PromptSaveSoundscapeFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                mSoundEngine.SaveToFile(filePath, SoundSourcePages.Values.ToList());
            }
        }

        private void loadMarathonSoundsFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string filePath = PromptSelectSoundFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                mSoundEngine.LoadSoundsFile(filePath);
                currentSoundFile_toolStripLabel.Text = filePath;
            }
        }

        private void Audition_Click(object sender, EventArgs e)
        {
            string filePath = PromptSelectSoundFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                List<SoundDefinition> definitions = Utils.OpenM2SoundFile(filePath, out string format);

                using (SoundIdForm form = new SoundIdForm(definitions))
                {
                    form.ShowDialog();
                }
            }
        }

        private void AllSoundSources_TogglePlaybackClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                bool[] votes = SoundSourcePages.Select(src => src.Value.SoundBehavior.Playing).ToArray();

                bool majorityPlaying = (votes.Length > 0) && ((votes.Count(vote => vote) * 2) >= votes.Length);

                foreach (KeyValuePair<TabPage, SoundSource> src in SoundSourcePages)
                {
                    if (majorityPlaying)
                    {
                        src.Value.Stop();
                    }
                    else
                    {
                        src.Value.Start();
                    }
                }
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void AddSoundSourceClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                SoundSlot firstSlot = mSoundEngine.SoundsFile.SoundSlots.First();
                SoundSourceTabPage tabPage = new SoundSourceTabPage(mSoundEngine.Format, SoundSourceType.Ambient) { Text = firstSlot.ID.Name, };
                tabPage.SoundPropertyChanged += SoundPropertyChanged;
                tabPage.SampleChanged += SampleChanged;
                tabPage.PlaybackToggled += PlaybackToggled;
                EnvironmentalSoundProperties defaultProperties = new EnvironmentalSoundProperties(mSoundEngine, firstSlot, 1, 0, 0, 1, 0, 0, 0, 0, 0, new ObservableCollection<IAudioEffect>());
                ISoundBehavior defaultBehavior = new AmbientSoundBehavior(defaultProperties);
                SoundSourcePages.Add(tabPage, new SoundSource(defaultBehavior));
                UpdateControls();
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void AddPlatformClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                SoundSlot firstSlot = mSoundEngine.SoundsFile.SoundSlots.First();
                SoundSourceTabPage tabPage = new SoundSourceTabPage(mSoundEngine.Format, SoundSourceType.Platform) { Text = firstSlot.ID.Name, };
                tabPage.SoundPropertyChanged += PlatformPropertyChanged;
                tabPage.SampleChanged += SampleChanged;
                tabPage.PlaybackToggled += PlaybackToggled;
                SoundPropertiesPlatform defaultProperties = new SoundPropertiesPlatform(mSoundEngine, firstSlot, firstSlot, firstSlot, firstSlot, firstSlot, 1, 1, 1, 0, 0, 1, 1, 1, 1, 1, new ObservableCollection<IAudioEffect>());
                ISoundBehavior defaultBehavior = new PlatformSoundBehavior(defaultProperties);
                SoundSourcePages.Add(tabPage, new SoundSource(defaultBehavior));
                UpdateControls();
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void SoundPropertyChanged(object sender, EventArgs e)
        {
            SoundSourceTabPage page = sender as SoundSourceTabPage;
            SoundSource source = SoundSourcePages[page];

            ObservableCollection<IAudioEffect> effects = new ObservableCollection<IAudioEffect>(source.SoundBehavior.Effects);
            ISoundBehavior newBehavior;

            if (page.RandomChecked)
            {
                RandomSoundProperties properties = new RandomSoundProperties(mSoundEngine, source.SoundBehavior.CurrentSound,
                    page.PotControl.Volume, page.PotControl.DeltaVolume, page.PotControl.DeltaVolumeOffset,
                    page.PotControl.Pitch, page.PotControl.DeltaPitch, page.PotControl.DeltaPitchOffset,
                    page.PotControl.Pan, page.PotControl.DeltaPan, page.PotControl.DeltaPanOffset,
                    page.PotControl.Frequency, page.PotControl.DeltaFrequency, page.PotControl.DeltaFrequencyOffset, effects);

                newBehavior = new RandomSoundBehavior(properties);
            }
            else
            {
                EnvironmentalSoundProperties properties = new EnvironmentalSoundProperties(mSoundEngine, source.SoundBehavior.CurrentSound,
                    page.PotControl.Volume, page.PotControl.DeltaVolume, page.PotControl.DeltaVolumeOffset,
                    page.PotControl.Pitch, page.PotControl.DeltaPitch, page.PotControl.DeltaPitchOffset,
                    page.PotControl.Pan, page.PotControl.DeltaPan, page.PotControl.DeltaPanOffset, effects);

                newBehavior = new AmbientSoundBehavior(properties);
            }

            source.SoundBehavior = newBehavior;

            foreach (KeyValuePair<EffectTabPage, IAudioEffect> effect in page.EffectsControl.EffectPages)
            {
                EffectTabPage etp = effect.Key;

                int effectIndex = source.SoundBehavior.Effects.IndexOf(effect.Value);

                if (source.SoundBehavior.Effects[effectIndex] is ReverbEffect reverb)
                {
                    List<IUserSetting> reverbSettings = etp.UserSettings.Where(s => s.EffectName.Equals("Reverb")).ToList();

                    reverb.Bypass = etp.Bypassed;
                    reverb.Mix = etp.Mix;
                    reverb.RoomSize = (float)(reverbSettings.Where(r => r.ParamName.Equals("Room Size")).FirstOrDefault().UntypedValue);
                    reverb.Damping = (float)(reverbSettings.Where(r => r.ParamName.Equals("Damping")).FirstOrDefault().UntypedValue);
                    reverb.Width = (float)(reverbSettings.Where(r => r.ParamName.Equals("Width")).FirstOrDefault().UntypedValue);
                }

                if (source.SoundBehavior.Effects[effectIndex] is AutomaticGainControlEffect agc)
                {
                    List<IUserSetting> agcSettings = etp.UserSettings.Where(s => s.EffectName.Equals("Automatic Gain Control")).ToList();

                    agc.Bypass = etp.Bypassed;
                    agc.Mix = etp.Mix;
                    agc.TargetDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Target (dB)")).FirstOrDefault().UntypedValue);
                    agc.MaxGainDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Max Gain (dB)")).FirstOrDefault().UntypedValue);
                    agc.MinGainDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Min Gain (dB)")).FirstOrDefault().UntypedValue);
                    agc.RmsWindowMs = (float)(agcSettings.Where(r => r.ParamName.Equals("RMS Detector Window (ms)")).FirstOrDefault().UntypedValue);
                    agc.UseVoiceDetection = (bool)(agcSettings.Where(r => r.ParamName.Equals("Voice Detection")).FirstOrDefault().UntypedValue);
                    agc.AttackMs = (float)(agcSettings.Where(r => r.ParamName.Equals("Attack (ms)")).FirstOrDefault().UntypedValue);
                    agc.ReleaseMs = (float)(agcSettings.Where(r => r.ParamName.Equals("Release (ms)")).FirstOrDefault().UntypedValue);
                }
            }

            source.Start();
        }

        private void PlatformPropertyChanged(object sender, EventArgs e)
        {
            SoundSourceTabPage page = sender as SoundSourceTabPage;
            SoundSource source = SoundSourcePages[page];

            ObservableCollection<IAudioEffect> effects = new ObservableCollection<IAudioEffect>(source.SoundBehavior.Effects);
            ISoundBehavior newBehavior;

            SoundPropertiesPlatform properties = new SoundPropertiesPlatform(mSoundEngine,
                source.SoundBehavior.PlatformStartExtendSound, source.SoundBehavior.PlatformStartRetractSound, source.SoundBehavior.PlatformStopExtendSound, source.SoundBehavior.PlatformStopRetractSound, source.SoundBehavior.PlatformRunningSound,
                    page.PlatPotControl.ExtendedVolume, page.PlatPotControl.RetractedVolume, page.PlatPotControl.Pitch,
                    page.PlatPotControl.ExtendedPan, page.PlatPotControl.RetractedPan, page.PlatPotControl.ExtendSpeed_WU_s, page.PlatPotControl.RetractSpeed_WU_s,
                    page.PlatPotControl.ExtendDelay_s, page.PlatPotControl.RetractDelay_s, page.PlatPotControl.Distance_WU, effects);

            newBehavior = new PlatformSoundBehavior(properties);

            source.SoundBehavior = newBehavior;

            foreach (KeyValuePair<EffectTabPage, IAudioEffect> effect in page.EffectsControl.EffectPages)
            {
                EffectTabPage etp = effect.Key;

                int effectIndex = source.SoundBehavior.Effects.IndexOf(effect.Value);

                if (source.SoundBehavior.Effects[effectIndex] is ReverbEffect reverb)
                {
                    List<IUserSetting> reverbSettings = etp.UserSettings.Where(s => s.EffectName.Equals("Reverb")).ToList();

                    reverb.Bypass = etp.Bypassed;
                    reverb.Mix = etp.Mix;
                    reverb.RoomSize = (float)(reverbSettings.Where(r => r.ParamName.Equals("Room Size")).FirstOrDefault().UntypedValue);
                    reverb.Damping = (float)(reverbSettings.Where(r => r.ParamName.Equals("Damping")).FirstOrDefault().UntypedValue);
                    reverb.Width = (float)(reverbSettings.Where(r => r.ParamName.Equals("Width")).FirstOrDefault().UntypedValue);
                }

                if (source.SoundBehavior.Effects[effectIndex] is AutomaticGainControlEffect agc)
                {
                    List<IUserSetting> agcSettings = etp.UserSettings.Where(s => s.EffectName.Equals("Automatic Gain Control")).ToList();

                    agc.Bypass = etp.Bypassed;
                    agc.Mix = etp.Mix;
                    agc.TargetDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Target (dB)")).FirstOrDefault().UntypedValue);
                    agc.MaxGainDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Max Gain (dB)")).FirstOrDefault().UntypedValue);
                    agc.MinGainDb = (float)(agcSettings.Where(r => r.ParamName.Equals("Min Gain (dB)")).FirstOrDefault().UntypedValue);
                    agc.RmsWindowMs = (float)(agcSettings.Where(r => r.ParamName.Equals("RMS Detector Window (ms)")).FirstOrDefault().UntypedValue);
                    agc.UseVoiceDetection = (bool)(agcSettings.Where(r => r.ParamName.Equals("Voice Detection")).FirstOrDefault().UntypedValue);
                    agc.AttackMs = (float)(agcSettings.Where(r => r.ParamName.Equals("Attack (ms)")).FirstOrDefault().UntypedValue);
                    agc.ReleaseMs = (float)(agcSettings.Where(r => r.ParamName.Equals("Release (ms)")).FirstOrDefault().UntypedValue);
                }
            }

            source.Start();
        }

        private void SampleChanged(object sender, EventArgs e)
        {
            SoundSourceTabPage page = sender as SoundSourceTabPage;
            SoundSource source = SoundSourcePages[page];

            if (source.SoundBehavior is RandomSoundBehavior || source.SoundBehavior is AmbientSoundBehavior)
            {
                try
                {
                    source.SoundBehavior.CurrentSound = mSoundEngine.SoundsFile.SoundSlots.Where(s => s.ID == page.SampleControl.SelectedId).First();
                }
                catch (Exception ex)
                {

                }
            }
            else if (source.SoundBehavior is PlatformSoundBehavior psb)
            {
                try
                {
                    source.SoundBehavior.PlatformStartExtendSound = mSoundEngine.SoundsFile.SoundSlots.Where(s => s.ID == page.PlatSampleControl.StartExtendSound).First();
                    source.SoundBehavior.PlatformStopExtendSound = mSoundEngine.SoundsFile.SoundSlots.Where(s => s.ID == page.PlatSampleControl.StopExtendSound).First();
                    source.SoundBehavior.PlatformStartRetractSound = mSoundEngine.SoundsFile.SoundSlots.Where(s => s.ID == page.PlatSampleControl.StartRetractSound).First();
                    source.SoundBehavior.PlatformStopRetractSound = mSoundEngine.SoundsFile.SoundSlots.Where(s => s.ID == page.PlatSampleControl.StopRetractSound).First();
                }
                catch (Exception ex)
                {

                }
            }
        }

        private void PlaybackToggled(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                SoundSourceTabPage page = sender as SoundSourceTabPage;

                if (SoundSourcePages[page].SoundBehavior.Playing)
                {
                    SoundSourcePages[page].Stop();
                }
                else
                {
                    SoundSourcePages[page].Start();
                }
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void RemoveSoundSourceClick(object sender, EventArgs e)
        {
            if (mSelectedPage == null || !soundSources_TabControl.TabPages.Contains(mSelectedPage))
            {
                return;
            }

            bool removingSelectedPage = ReferenceEquals(soundSources_TabControl.SelectedTab, mSelectedPage);

            int removedIndex = soundSources_TabControl.TabPages.IndexOf(mSelectedPage);

            SoundSourcePages[mSelectedPage].Dispose();
            SoundSourcePages.Remove(mSelectedPage);

            if (soundSources_TabControl.TabPages.Count == 0)
            {
                SetCurrentTabPage(null);
                UpdateControls();
                return;
            }

            if (removingSelectedPage || soundSources_TabControl.SelectedTab == null)
            {
                int replacementIndex = Math.Min(removedIndex, soundSources_TabControl.TabPages.Count - 1);

                soundSources_TabControl.SelectedIndex = replacementIndex;
            }

            EnsureValidSelectedTab();
            UpdateControls();
        }

        private void AddReverbEffect(object sender, EventArgs e)
        {
            ReverbEffect effect = new ReverbEffect();
            AddEffectBase(effect);
        }

        private void AddConvolutionReverbEffect(object sender, EventArgs e)
        {
            ConvolutionReverbEffect effect = new ConvolutionReverbEffect();
            AddEffectBase(effect);
        }

        private void AddDelayEffect(object sender, EventArgs e)
        {
            DelayEffect effect = new DelayEffect();
            AddEffectBase(effect);
        }

        private void AddChorusEffect(object sender, EventArgs e)
        {
            ChorusEffect effect = new ChorusEffect();
            AddEffectBase(effect);
        }

        private void AddCompressorEffect(object sender, EventArgs e)
        {
            CompressorEffect effect = new CompressorEffect();
            AddEffectBase(effect);
        }

        private void AddAutoGainControlEffect(object sender, EventArgs e)
        {
            AutomaticGainControlEffect effect = new AutomaticGainControlEffect();
            AddEffectBase(effect);
        }

        private void AddBitcrusherEffect(object sender, EventArgs e)
        {
            BitCrusherEffect effect = new BitCrusherEffect();
            AddEffectBase(effect);
        }

        private void AddDcBlockerEffect(object sender, EventArgs e)
        {
            DcBlockerEffect effect = new DcBlockerEffect();
            AddEffectBase(effect);
        }

        private void AddDeEsserEffect(object sender, EventArgs e)
        {
            DeEsserEffect effect = new DeEsserEffect();
            AddEffectBase(effect);
        }

        private void AddComfortNoiseEffect(object sender, EventArgs e)
        {
            ComfortNoiseEffect effect = new ComfortNoiseEffect();
            AddEffectBase(effect);
        }

        private void AddEqualizerEffect(object sender, EventArgs e)
        {
            Equalizer effect = new Equalizer();
            AddEffectBase(effect);
        }

        private void AddFlangerEffect(object sender, EventArgs e)
        {
            FlangerEffect effect = new FlangerEffect();
            AddEffectBase(effect);
        }

        private void AddGateEffect(object sender, EventArgs e)
        {
            GateEffect effect = new GateEffect();
            AddEffectBase(effect);
        }

        private void AddLimiterEffect(object sender, EventArgs e)
        {
            LimiterEffect effect = new LimiterEffect();
            AddEffectBase(effect);
        }

        private void AddMultibandCompressorEffect(object sender, EventArgs e)
        {
            MultibandCompressorEffect effect = new MultibandCompressorEffect();
            AddEffectBase(effect);
        }

        private void AddNoiseSuppressionEffect(object sender, EventArgs e)
        {
            NoiseSuppressionEffect effect = new NoiseSuppressionEffect();
            AddEffectBase(effect);
        }

        private void AddPhaserEffect(object sender, EventArgs e)
        {
            PhaserEffect effect = new PhaserEffect();
            AddEffectBase(effect);
        }

        private void AddSaturationEffect(object sender, EventArgs e)
        {
            SaturationEffect effect = new SaturationEffect();
            AddEffectBase(effect);
        }

        private void AddStereoWidthEffect(object sender, EventArgs e)
        {
            StereoWidthEffect effect = new StereoWidthEffect();
            AddEffectBase(effect);
        }

        private void AddTransientShaperEffect(object sender, EventArgs e)
        {
            TransientShaperEffect effect = new TransientShaperEffect();
            AddEffectBase(effect);
        }

        private void AddTremeloEffect(object sender, EventArgs e)
        {
            TremoloEffect effect = new TremoloEffect();
            AddEffectBase(effect);
        }

        private void RemoveEffectClick(object sender, EventArgs e)
        {

        }

        private void AddEffectBase(IAudioEffect effect)
        {
            if (mSelectedPage == null || !soundSources_TabControl.TabPages.Contains(mSelectedPage))
            {
                return;
            }

            SoundSourcePages[mSelectedPage].SoundBehavior.Effects.Add(effect);
            SoundSourceTabPage page = mSelectedPage as SoundSourceTabPage;

            page.EffectsControl.AddEffect(effect);

            EnsureValidSelectedTab();
            UpdateControls();
        }

        private void TabSwitched(object sender, EventArgs e)
        {
            // SelectedTab can be temporarily null while tabs are being added or removed.
            if (soundSources_TabControl.SelectedTab != null)
            {
                SetCurrentTabPage(soundSources_TabControl.SelectedTab);
                return;
            }

            // If pages still exist, wait until WinForms finishes updating the control.
            if (soundSources_TabControl.TabPages.Count > 0 && soundSources_TabControl.IsHandleCreated)
            {
                soundSources_TabControl.BeginInvoke((Action)EnsureValidSelectedTab);
            }
            else
            {
                SetCurrentTabPage(null);
            }
        }

        private void SetCurrentTabPage(TabPage tabPage)
        {
            if (ReferenceEquals(mSelectedPage, tabPage))
            {
                return;
            }

            mSelectedPage = tabPage;

            // Perform any work required when the effective tab changes.
            CurrentTabPageChanged(mSelectedPage);
        }

        private void CurrentTabPageChanged(TabPage currentTabPage)
        {
            if (currentTabPage == null)
            {
                // There are truly no pages in the TabControl.
                return;
            }

            // currentTabPage is the currently displayed page.
            string pageName = currentTabPage.Name;
            string pageText = currentTabPage.Text;
        }

        private void EnsureValidSelectedTab()
        {
            if (soundSources_TabControl.IsDisposed)
            {
                return;
            }

            if (soundSources_TabControl.TabPages.Count == 0)
            {
                SetCurrentTabPage(null);
                return;
            }

            // Select the first page if WinForms currently has no valid selection.
            if (soundSources_TabControl.SelectedIndex < 0)
            {
                soundSources_TabControl.SelectedIndex = 0;
            }

            SetCurrentTabPage(soundSources_TabControl.SelectedTab);
        }

        #endregion

        #region Private Methods

        private void UpdateControls()
        {
            this.soundSources_TabControl.TabPages.Clear();

            foreach (SoundSourceTabPage page in SoundSourcePages.Keys)
            {
                this.soundSources_TabControl.TabPages.Add(page);
            }

            EnsureValidSelectedTab();
        }

        private static string PromptSelectSoundFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Open Marathon Sounds File";

                // The dialog may display .sndA and extensionless files.
                dialog.Filter = "Aleph One Format (*.sndA;*.sndZ)|*.sndA;*.sndZ|Marathon Format (*.*)|*.*";

                dialog.FilterIndex = 1;
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;
                dialog.Multiselect = false;
                dialog.AddExtension = false;
                dialog.RestoreDirectory = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return string.Empty;
                }

                string fullPath = Path.GetFullPath(dialog.FileName);

                // Accept only .sndA or extensionless files.
                string extension = Path.GetExtension(fullPath);

                if (string.IsNullOrEmpty(extension) ||
                    extension.Equals(".sndA", System.StringComparison.OrdinalIgnoreCase) ||
                    extension.Equals(".sndZ", System.StringComparison.OrdinalIgnoreCase))
                {
                    return fullPath;
                }

                return string.Empty;
            }
        }

        private static string PromptSelectSoundscapeFile()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Open Soundscape File";

                // The dialog may display .sndA and extensionless files.
                dialog.Filter = "Soundscape files (*.soundscape)|*.soundscape;*.|All files (*.*)|*.*";

                dialog.FilterIndex = 1;
                dialog.CheckFileExists = true;
                dialog.CheckPathExists = true;
                dialog.Multiselect = false;
                dialog.AddExtension = false;
                dialog.RestoreDirectory = true;

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return string.Empty;
                }

                string fullPath = Path.GetFullPath(dialog.FileName);

                // Accept only .sndA or extensionless files.
                string extension = Path.GetExtension(fullPath);

                if (string.IsNullOrEmpty(extension) || extension.Equals(".soundscape", System.StringComparison.OrdinalIgnoreCase))
                {
                    return fullPath;
                }

                return string.Empty;
            }
        }

        private static string PromptSaveSoundscapeFile()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Save Soundscape File";
                dialog.Filter = "Soundscape files (*.soundscape)|*.soundscape";
                dialog.DefaultExt = "soundscape";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;
                dialog.CheckPathExists = true;
                dialog.FileName = "mysoundscape.soundscape";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return string.Empty;
                }

                string fullPath = Path.GetFullPath(dialog.FileName);

                if (!string.Equals(Path.GetExtension(fullPath), ".soundscape", System.StringComparison.OrdinalIgnoreCase))
                {
                    fullPath += ".soundscape";
                }

                return fullPath;
            }
        }

        private static void ShowLoadSoundsFileErrorDialog()
        {
            MessageBox.Show("No sounds file is loaded. Please load a classic Macintosh-formatted Marathon sounds file or Aleph One .sndA file first.", "No Sounds File Loaded", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion

    }
}
