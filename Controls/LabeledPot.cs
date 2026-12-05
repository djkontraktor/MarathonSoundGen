using MarathonSoundsPlayer;
using NAudio.Gui;
using System.ComponentModel;

namespace MarathonSoundGen.Controls
{
    public partial class LabeledPot<T> : UserControl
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

        public T ParamType
        {
            get
            {
                return mParamType;
            }
        }

        #endregion

        #region Private Properties

        private T mParamType;

        #endregion

        #region Constructor

        public LabeledPot(UserParameter<T, float> parameter)
        {
            InitializeComponent();
            mParamType = parameter.ID;
            title_Label.Text = parameter.ID.ToString();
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
