using MarathonSoundGen.Controls.Bindings;
using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer;
using MarathonSoundsPlayer.EffectsExtended;
using MarathonSoundsPlayer.Interfaces;
using NAudio.Gui;
using System.ComponentModel;
using System.Data;

namespace MarathonSoundGen.Controls
{
    public partial class EffectControl : UserControl
    {

        #region Public Properties

        public ObservableAudioEffect Effect;
        public EventHandler EffectChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<IUserParameter> Parameters { get; set; } = new List<IUserParameter>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<LabeledPot<string>> Pots { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<CheckBox> CheckBoxes { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<ComboBox> ComboBoxes { get; set; } = new List<ComboBox>();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<NumericUpDown> NumericUpDowns { get; set; } = new List<NumericUpDown>();

        #endregion

        #region Private Properties

        private FlowLayoutPanel mPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
        };

        private CheckBox mBypassCheckBox = new CheckBox { Name = "Bypass", Text = "Bypass", Appearance = Appearance.Button, Checked = false };
        private LabeledPot<string> mMixPot = new LabeledPot<string>(new UserParameter<string, float>("Mix", 1f, 0f, 1f));
        private Dictionary<string, IControlBinding> mBindings = new Dictionary<string, IControlBinding>();

        #endregion

        #region Constructors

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

            BindingHelpers.BindControl(mMixPot, "Mix", ref Effect, ref mBindings);
            BindingHelpers.BindControl(mBypassCheckBox, "Bypass", ref Effect, ref mBindings);

            this.Controls.Add(mBypassCheckBox);
            this.Controls.Add(mMixPot);

            PopulateParameters();
            PopulateControls();
        }

        #endregion

        #region Control Callbacks

        private void MixChanged(object? sender, EventArgs e)
        {
            HandleEffectChanged();
        }

        private void BypassChanged(object? sender, EventArgs e)
        {
            HandleEffectChanged();
        }

        #endregion

        #region Private Members

        public Pot GetPot(string type)
        {
            return Pots.Where(p => p.ParamType.Equals(type)).FirstOrDefault().Pot;
        }

        private void PopulateParameters()
        {
            Parameters = EffectParameters.GetParameters(Effect.Effect);
        }

        private void PopulateControls()
        {
            foreach (IUserParameter p in Parameters)
            {
                if (p is UserParameter<string, float> floatParam)
                {
                    LabeledPot<string> pot = new LabeledPot<string>(floatParam);
                    pot.RightClicked += Pot_RightClicked;
                    Pots.Add(pot);
                    mPanel.Controls.Add(pot);
                    BindingHelpers.BindControl(pot, floatParam.Name, ref Effect, ref mBindings);
                }
                else if (p is UserParameter<string, bool> boolParam)
                {
                    CheckBox cb = new CheckBox { Name = boolParam.ID, Text = boolParam.ID, Checked = boolParam.Default, Appearance = Appearance.Button };
                    CheckBoxes.Add(cb);
                    mPanel.Controls.Add(cb);
                    BindingHelpers.BindControl(cb, boolParam.Name, ref Effect, ref mBindings);
                }
                else if (p is UserParameter<string, int> intSelParam)
                {
                    if (intSelParam.UseExplicitChoices)
                    {
                        ComboBox cbo = new ComboBox { Name = intSelParam.ID, DropDownStyle = ComboBoxStyle.DropDownList };
                        ComboBoxes.Add(cbo);
                        mPanel.Controls.Add(cbo);
                        BindingHelpers.BindControl(cbo, intSelParam.Name, ref Effect, ref mBindings);
                    }
                    else
                    {
                        NumericUpDown nud = new NumericUpDown { Name = intSelParam.ID, Maximum = intSelParam.Max, Minimum = intSelParam.Min, Value = intSelParam.Default };
                        NumericUpDowns.Add(nud);
                        mPanel.Controls.Add(nud);
                        BindingHelpers.BindControl(nud, intSelParam.Name, ref Effect, ref mBindings);
                    }
                    
                }
            }

            this.Controls.Add(mPanel);
        }

        private void Pot_RightClicked(object? sender, EventArgs e)
        {
            LabeledPot<string> pot = sender as LabeledPot<string>;
            pot.Default();
        }

        protected void HandleEffectChanged()
        {
            EventHandler handler = EffectChanged;

            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        #endregion

    }
}
