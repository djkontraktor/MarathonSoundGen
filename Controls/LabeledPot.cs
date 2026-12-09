using MarathonSoundsPlayer;
using NAudio.Gui;
using System.ComponentModel;

namespace MarathonSoundGen.Controls
{
    public partial class LabeledPot<T> : UserControl
    {

        #region Public Properties

        public EventHandler RightClicked;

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
                PotChanged(null, EventArgs.Empty);
            }
        }

        public float DefaultValue
        {
            get
            {
                return mDefaultValue;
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
        private float mDefaultValue;

        #endregion

        #region Constructor

        public LabeledPot(UserParameter<T, float> parameter)
        {
            InitializeComponent();
            mParamType = parameter.ID;
            title_Label.Text = parameter.ID.ToString();
            Pot.Maximum = float.MaxValue;
            Pot.Minimum = float.MinValue;
            Pot.Maximum = parameter.Max;
            Pot.Minimum = parameter.Min;
            Pot.Value = parameter.Default;
            mDefaultValue = parameter.Default;
            this.HandleCreated += LabeledPot_HandleCreated;
        }

        #endregion

        #region Public Members

        public void Default()
        {
            Value = mDefaultValue;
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

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Right && ClientRectangle.Contains(e.Location))
            {
                OnRightClicked(EventArgs.Empty);
            }
        }

        protected virtual void OnRightClicked(EventArgs e)
        {
            EventHandler handler = RightClicked;

            if (handler != null)
            {
                handler(this, e);
            }
        }

        #endregion

    }
}
