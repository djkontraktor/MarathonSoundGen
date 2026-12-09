using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;

namespace MarathonSoundGen.Controls.Bindings
{
    public class AudioEffectComboBoxBinding : AudioEffectBindingBase, IDisposable
    {

        #region Public Properties

        public ComboBox Combobox
        {
            get { return mCombobox; }
        }

        #endregion

        #region Private Properties

        private readonly ComboBox mCombobox;

        #endregion

        #region Constructor

        public AudioEffectComboBoxBinding(ComboBox comboBox, ObservableAudioEffect effect, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(comboBox);

            mCombobox = comboBox;

            comboBox.SelectedIndexChanged += SelectionChanged;
            comboBox.Disposed += ComboBox_Disposed;

            ConstructBase(effect, propertyName);
        }

        private void SelectionChanged(object? sender, EventArgs e)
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
                mEffect.SetValue(mPropertyName, mCombobox.SelectedValue);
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
            if (mDisposed || mCombobox.IsDisposed)
            {
                return;
            }

            if (mCombobox.InvokeRequired)
            {
                try
                {
                    mCombobox.BeginInvoke(new Action(UpdateControlFromEffect));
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

                if (mCombobox.SelectedValue != effectValue)
                {
                    mCombobox.SelectedValue = effectValue;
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

            mCombobox.SelectedIndexChanged -= SelectionChanged;
            mCombobox.Disposed -= ComboBox_Disposed;
            mEffect.PropertyChanged -= Effect_PropertyChanged;
        }

        #endregion

    }
}
