using MarathonFileUtils.Sounds;
using MarathonFileUtils.Sounds.DataStructures;
using MarathonFileUtils.Sounds.SoundsFiles;
using MarathonSoundGen.Controls;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.Interfaces;
using MarathonSoundsPlayer.SoundBehavior;
using NAudio.Effects;
using System.ComponentModel;

namespace MarathonSoundGen.Forms
{
    public partial class MainForm : Form
    {

        #region Private Properties

        private readonly SoundEngine mSoundEngine;
        private readonly BindingList<SoundSource> mSoundSources;
        private readonly List<SoundSourceTab> mTabs;

        #endregion

        #region Form Lifecycle

        public MainForm()
        {
            InitializeComponent();

            mSoundSources = new BindingList<SoundSource>();
            mTabs = new List<SoundSourceTab>();

            this.FormClosing += MainForm_FormClosing;
            mSoundEngine = new SoundEngine(44100, 50);
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            mSoundEngine.Dispose();
        }

        #endregion

        #region Control Callbacks

        #region File Menu

        #region Save/Load SoundScape

        private void LoadSoundscapeFileClick(object sender, EventArgs e)
        {
            string filePath = PromptSelectSoundscapeFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                List<SoundSource> soundSources = mSoundEngine.LoadFromFile(filePath, out string soundsFilePath);

                foreach (SoundSource soundSource in soundSources)
                {
                    AddSoundSource(soundSource);
                }
            }
        }

        private void SaveSoundscapeFileClick(object sender, EventArgs e)
        {
            string filePath = PromptSaveSoundscapeFile();

            if (!string.IsNullOrWhiteSpace(filePath))
            {
                mSoundEngine.SaveToFile(filePath, mSoundSources.ToList());
            }
        }

        #endregion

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

        #endregion

        #region Playback Control

        private void AllSoundSources_TogglePlaybackClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                bool[] votes = mSoundSources.Select(src => src.SoundBehavior.Active).ToArray();

                bool majorityPlaying = (votes.Length > 0) && ((votes.Count(vote => vote) * 2) >= votes.Length);

                foreach (SoundSource src in mSoundSources)
                {
                    if (majorityPlaying)
                    {
                        src.Stop();
                    }
                    else
                    {
                        src.Start();
                    }
                }
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        #endregion

        #region Add/Remove Sound Source

        private void AddAmbientSoundClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                SoundSlot firstSlot = GetFirstValidSoundSlot(mSoundEngine.SoundsFile);
                ISoundBehavior defaultBehavior = new AmbientSoundBehavior(mSoundEngine, firstSlot);
                SoundSource item = new SoundSource(defaultBehavior);
                SoundSourceTab newTab = AddSoundSource(item);
                soundSources_TabControl.SelectedTab = newTab.Page;
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void AddRandomSoundClick(object sender, EventArgs e)
        {
            if (mSoundEngine.SoundsFileLoaded)
            {
                SoundSlot firstSlot = GetFirstValidSoundSlot(mSoundEngine.SoundsFile);
                ISoundBehavior defaultBehavior = new RandomSoundBehavior(mSoundEngine, firstSlot);
                SoundSource item = new SoundSource(defaultBehavior);
                SoundSourceTab newTab = AddSoundSource(item);
                soundSources_TabControl.SelectedTab = newTab.Page;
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
                SoundSlot firstSlot = GetFirstValidSoundSlot(mSoundEngine.SoundsFile);
                ISoundBehavior defaultBehavior = new PlatformSoundBehavior(mSoundEngine, firstSlot);
                SoundSource item = new SoundSource(defaultBehavior);
                SoundSourceTab newTab = AddSoundSource(item);
                soundSources_TabControl.SelectedTab = newTab.Page;
            }
            else
            {
                ShowLoadSoundsFileErrorDialog();
            }
        }

        private void RemoveSoundSourceClick(object sender, EventArgs e)
        {
            TabPage selectedPage = soundSources_TabControl.SelectedTab;

            if (selectedPage == null)
            {
                return;
            }

            SoundSourceTab tab = selectedPage.Tag as SoundSourceTab;

            if (tab != null)
            {
                RemoveSoundSource(tab);
            }
        }

        #endregion

        #region Effects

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
            TabPage selectedPage = soundSources_TabControl.SelectedTab;

            if (selectedPage == null)
            {
                return;
            }

            SoundSourceTab tab = selectedPage.Tag as SoundSourceTab;

            if (tab != null)
            {
                tab.SoundSource.SoundBehavior.Effects.Add(effect);
            }
        }

        #endregion

        #endregion

        #region Private Methods

        #region Sound Source Management

        private SoundSlot GetFirstValidSoundSlot(SoundsFile soundsFile)
        {
            foreach (SoundSlot slot in soundsFile.SoundSlots)
            {
                if (slot.Samples.Count != 0)
                {
                    return slot;
                }
            }

            return null;
        }

        private SoundSourceTab AddSoundSource(SoundSource soundSource)
        {
            ArgumentNullException.ThrowIfNull(soundSource);

            SoundSourceControl editor = new SoundSourceControl(soundSource, mSoundEngine.SoundsFile);
            editor.Dock = DockStyle.Fill;

            TabPage page = new TabPage();
            page.Text = GetTabTitle(soundSource);
            page.Controls.Add(editor);

            SoundSourceTab tab = new SoundSourceTab(soundSource, page, editor, new List<EffectTab>());

            // Optionally make the association directly accessible
            // from the TabPage itself.
            page.Tag = tab;

            mSoundSources.Add(soundSource);
            mTabs.Add(tab);
            soundSources_TabControl.TabPages.Add(page);

            soundSource.SoundBehavior.PropertyChanged += SoundSource_PropertyChanged;

            return tab;
        }

        private void RemoveSoundSource(SoundSourceTab tab)
        {
            if (tab == null)
            {
                return;
            }

            tab.SoundSource.SoundBehavior.PropertyChanged -= SoundSource_PropertyChanged;

            soundSources_TabControl.TabPages.Remove(tab.Page);
            mTabs.Remove(tab);
            mSoundSources.Remove(tab.SoundSource);

            tab.Editor.Dispose();
            tab.Page.Dispose();
        }

        private void SoundSource_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SoundSource soundSource = sender as SoundSource;

            if (soundSource == null)
            {
                return;
            }

            if (e.PropertyName == "Name")
            {
                SoundSourceTab tab = FindTab(soundSource);

                if (tab != null)
                {
                    tab.Page.Text = "Changed";
                }
            }
        }

        #endregion

        #region Tab Controls

        private SoundSourceTab FindTab(SoundSource soundSource)
        {
            foreach (SoundSourceTab tab in mTabs)
            {
                if (ReferenceEquals(tab.SoundSource, soundSource))
                {
                    return tab;
                }
            }

            return null;
        }

        private static string GetTabTitle(SoundSource soundSource)
        {
            return string.IsNullOrWhiteSpace(soundSource.SoundBehavior.SoundName) ? "New SoundSource" : soundSource.SoundBehavior.SoundName;
        }

        #endregion

        #region User Prompts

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

        #endregion

    }
}
