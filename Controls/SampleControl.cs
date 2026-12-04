using MarathonFileUtils.Sounds.DataStructures;
using MarathonFileUtils.Sounds.SoundsFiles;
using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer;
using System.ComponentModel;

namespace MarathonSoundGen.Controls
{
    public partial class SampleControl : UserControl, ISampleControl
    {

        #region Public Properties

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ComboBox> Selectors { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Dictionary<SamplePropertyName, SoundSlot> SelectedSlots { get; set; }

        public EventHandler SampleChanged;

        #endregion

        #region Private Properties

        private TableLayoutPanel mPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
        };

        private SoundBehaviorType mType;
        private SoundsFile mSoundsFile;

        #endregion

        #region Constructor

        public SampleControl(SoundBehaviorType type, SoundsFile soundsFile)
        {
            InitializeComponent();
            mType = type;
            mSoundsFile = soundsFile;

            SelectedSlots = new Dictionary<SamplePropertyName, SoundSlot>
            {
                { SamplePropertyName.Sound, null },
                { SamplePropertyName.PlatformStartExtendSound, null },
                { SamplePropertyName.PlatformStopExtendSound, null },
                { SamplePropertyName.PlatformStartRetractSound, null },
                { SamplePropertyName.PlatformStopRetractSound, null },
                { SamplePropertyName.PlatformRunningSound, null },
            };

            Selectors = new List<ComboBox>();
            PopulateControls();
        }

        #endregion

        #region Private Members

        private void PopulateControls()
        {
            Dictionary<SamplePropertyName, string> selectorNames = new Dictionary<SamplePropertyName, string>();

            if (mType.Equals(SoundBehaviorType.Platform))
            {
                selectorNames.Add(SamplePropertyName.PlatformStartExtendSound, "Start Extend Sound");
                selectorNames.Add(SamplePropertyName.PlatformStopExtendSound, "Stop Extend Sound");
                selectorNames.Add(SamplePropertyName.PlatformStartRetractSound, "Start Retract Sound");
                selectorNames.Add(SamplePropertyName.PlatformStopRetractSound, "Stop Retract Sound");
                selectorNames.Add(SamplePropertyName.PlatformRunningSound, "Running Sound");
            }
            else
            {
                selectorNames.Add(SamplePropertyName.Sound, "Sound");
            }

            int rowIndex = 0;

            foreach (KeyValuePair<SamplePropertyName, string> s in selectorNames)
            {
                List<SoundSlot> dataSource = new List<SoundSlot>(mSoundsFile.SoundSlots);
                ComboBox selector = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Name = s.Key.ToString(), DataSource = dataSource, DisplayMember = "Name", ValueMember = nameof(SoundSlot), Width = 500 };
                selector.SelectedValueChanged += Selector_SelectedValueChanged;
                Label label = new Label { Text = s.Value };
                Selectors.Add(selector);
                mPanel.Controls.Add(label, 0, rowIndex);
                mPanel.Controls.Add(selector, 1, rowIndex);
                rowIndex++;
            }

            this.Controls.Add(mPanel);
        }

        private void Selector_SelectedValueChanged(object? sender, EventArgs e)
        {
            ComboBox cb = sender as ComboBox;
            SamplePropertyName property = (SamplePropertyName)Enum.Parse(typeof(SamplePropertyName), cb.Name);
            SelectedSlots[property] = cb.SelectedItem as SoundSlot;
            OnSoundSelectionChanged();
        }

        private void OnSoundSelectionChanged()
        {
            EventHandler handler = SampleChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

    }
}
