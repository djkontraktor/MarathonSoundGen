using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;
using System.Globalization;

namespace MarathonSoundGen.Controls.Bindings
{
    public class AudioEffectNumericUpDownBinding : AudioEffectBindingBase, IDisposable
    {

        #region Public Properties

        public NumericUpDown Numericupdown
        {
            get { return mNumericupdown; }
        }

        #endregion

        #region Private Properties

        private readonly NumericUpDown mNumericupdown;

        #endregion

        #region Constructor

        public AudioEffectNumericUpDownBinding(NumericUpDown numericUpDown, ObservableAudioEffect effect, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(numericUpDown);

            mNumericupdown = numericUpDown;

            numericUpDown.ValueChanged += ValueChanged;
            numericUpDown.Disposed += ComboBox_Disposed;

            ConstructBase(effect, propertyName);
        }

        private void ValueChanged(object? sender, EventArgs e)
        {
            if (mUpdating || mDisposed)
            {
                return;
            }

            try
            {
                mUpdating = true;

                // ObservableAudioEffect.SetValue performs conversion to the
                // actual property type, such as float, double, or int.
                mEffect.SetValue(mPropertyName, (int)mNumericupdown.Value);
            }
            finally
            {
                mUpdating = false;
            }
        }

        #endregion

        #region Private Members

        protected override void Effect_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (mDisposed || mUpdating)
            {
                return;
            }

            if (!string.IsNullOrEmpty(e.PropertyName) && !string.Equals(e.PropertyName, mPropertyName, StringComparison.Ordinal))
            {
                return;
            }

            UpdateControlFromEffect();
        }

        protected override void UpdateControlFromEffect()
        {
            if (mDisposed || mNumericupdown.IsDisposed)
            {
                return;
            }

            if (mNumericupdown.InvokeRequired)
            {
                try
                {
                    mNumericupdown.BeginInvoke(new Action(UpdateControlFromEffect));
                }
                catch (InvalidOperationException)
                {
                    // The control is being destroyed.
                }

                return;
            }

            bool previousUpdating = mUpdating;

            try
            {
                mUpdating = true;

                object effectValue = mEffect.GetValue(mPropertyName);

                int value = Convert.ToInt32(effectValue, CultureInfo.InvariantCulture);

                if ((int)mNumericupdown.Value != value)
                {
                    mNumericupdown.Value = value;
                }
            }
            finally
            {
                mUpdating = previousUpdating;
            }
        }

        private void ComboBox_Disposed(object sender, EventArgs e)
        {
            Dispose();
        }

        public override void Dispose()
        {
            if (mDisposed)
            {
                return;
            }

            mDisposed = true;

            mNumericupdown.ValueChanged -= ValueChanged;
            mNumericupdown.Disposed -= ComboBox_Disposed;
            mEffect.PropertyChanged -= Effect_PropertyChanged;
        }

        #endregion

    }
}
