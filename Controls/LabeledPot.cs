using MarathonSoundsPlayer;
using NAudio.Gui;
using System.ComponentModel;

namespace MarathonSoundGen.Controls
{
    public partial class LabeledPot : UserControl
    {

        #region Public Properties

        public Pot Pot
        {
            get
            {
                return pot;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float Value
        {
            get
            {
                return (float)pot.Value;
            }
            set
            {
                pot.Value = value;
            }
        }

        public SoundPropertyName ParamType
        {
            get
            {
                return mParamType;
            }
        }

        #endregion

        #region Private Properties

        private SoundPropertyName mParamType;

        #endregion

        #region Constructor

        public LabeledPot(FloatParameter parameter)
        {
            InitializeComponent();
            mParamType = parameter.Name;
            title_Label.Text = parameter.Name.ToString();
            Pot.Minimum = parameter.Min;
            Pot.Maximum = parameter.Max;
            Pot.Value = parameter.Default;
            this.HandleCreated += LabeledPot_HandleCreated;
        }

        #endregion

        #region Control Callbacks

        private void LabeledPot_HandleCreated(object sender, EventArgs e)
        {
            value_TextBox.Text = pot.Value.ToString();
        }

        private void PotChanged(object sender, EventArgs e)
        {
            value_TextBox.Text = pot.Value.ToString();
        }

        private void ValueChangedText(object sender, EventArgs e)
        {
            double oldVal = pot.Value;

            if (float.TryParse(value_TextBox.Text, out float result))
            {
                if (result >= pot.Minimum && result <= pot.Maximum)
                {
                    pot.Value = result;
                }
                else
                {
                    value_TextBox.Text = oldVal.ToString();
                }
            }
            else
            {
                value_TextBox.Text = oldVal.ToString();
            }
        }

        #endregion

    }
}
