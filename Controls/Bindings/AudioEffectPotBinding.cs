using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;
using System.Globalization;

namespace MarathonSoundGen.Controls.Bindings
{
    public class AudioEffectPotBinding : AudioEffectBindingBase, IDisposable
    {

        #region Public Properties

        public LabeledPot<string> Pot
        {
            get { return mPot; }
        }

        #endregion

        #region Private Properties

        private readonly LabeledPot<string> mPot;

        #endregion

        #region Constructor

        public AudioEffectPotBinding(LabeledPot<string> pot, ObservableAudioEffect effect, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(pot);

            mPot = pot;

            pot.Pot.ValueChanged += Pot_ValueChanged;
            pot.Disposed += Pot_Disposed;

            ConstructBase(effect, propertyName);
        }

        #endregion

        #region Private Members

        private void Pot_ValueChanged(object sender, EventArgs e)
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
                mEffect.SetValue(mPropertyName, mPot.Value);
            }
            finally
            {
                mUpdating = false;
            }
        }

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
            if (mDisposed || mPot.IsDisposed)
            {
                return;
            }

            if (mPot.InvokeRequired)
            {
                try
                {
                    mPot.BeginInvoke(new Action(UpdateControlFromEffect));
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

                float value = Convert.ToSingle(effectValue, CultureInfo.InvariantCulture);

                // Protect against values outside the configured Pot range.
                if (value < mPot.Pot.Minimum)
                {
                    value = (float)mPot.Pot.Minimum;
                }
                else if (value > mPot.Pot.Maximum)
                {
                    value = (float)mPot.Pot.Maximum;
                }

                if (mPot.Value != value)
                {
                    mPot.Value = value;
                }
            }
            finally
            {
                mUpdating = previousUpdating;
            }
        }

        private void Pot_Disposed(object sender, EventArgs e)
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

            mPot.Pot.ValueChanged -= Pot_ValueChanged;
            mPot.Disposed -= Pot_Disposed;
            mEffect.PropertyChanged -= Effect_PropertyChanged;
        }

        #endregion

    }
}
