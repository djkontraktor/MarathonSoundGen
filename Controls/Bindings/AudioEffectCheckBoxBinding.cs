using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;

namespace MarathonSoundGen.Controls.Bindings
{
    public class AudioEffectCheckBoxBinding : AudioEffectBindingBase, IDisposable
    {

        #region Public Properties

        public CheckBox Checkbox
        {
            get { return mCheckbox; }
        }

        #endregion

        #region Private Properties

        private readonly CheckBox mCheckbox;

        #endregion

        #region Constructor

        public AudioEffectCheckBoxBinding(CheckBox checkBox, ObservableAudioEffect effect, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(checkBox);

            mCheckbox = checkBox;

            checkBox.CheckedChanged += CheckStateChanged;
            checkBox.Disposed += CheckBox_Disposed;

            ConstructBase(effect, propertyName);
        }

        private void CheckStateChanged(object? sender, EventArgs e)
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
                mEffect.SetValue(mPropertyName, mCheckbox.Checked);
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
            if (mDisposed || mCheckbox.IsDisposed)
            {
                return;
            }

            if (mCheckbox.InvokeRequired)
            {
                try
                {
                    mCheckbox.BeginInvoke(new Action(UpdateControlFromEffect));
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

                bool value = Convert.ToBoolean(effectValue);

                if (mCheckbox.Checked != value)
                {
                    mCheckbox.Checked = value;
                }
            }
            finally
            {
                mUpdating = previousUpdating;
            }
        }

        private void CheckBox_Disposed(object sender, EventArgs e)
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

            mCheckbox.CheckedChanged -= CheckStateChanged;
            mCheckbox.Disposed -= CheckBox_Disposed;
            mEffect.PropertyChanged -= Effect_PropertyChanged;
        }

        #endregion

    }
}
