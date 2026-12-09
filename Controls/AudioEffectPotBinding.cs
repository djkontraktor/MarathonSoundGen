using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;
using System.Globalization;

namespace MarathonSoundGen.Controls
{
    public class AudioEffectPotBinding : IDisposable
    {

        #region Public Properties

        public LabeledPot<string> Pot
        {
            get { return mPot; }
        }

        public ObservableAudioEffect Effect
        {
            get { return mEffect; }
        }

        public string PropertyName
        {
            get { return mPropertyName; }
        }

        #endregion

        #region Private Properties

        private readonly LabeledPot<string> mPot;
        private readonly ObservableAudioEffect mEffect;
        private readonly string mPropertyName;
        private bool mUpdating;
        private bool mDisposed;

        #endregion

        #region Constructor

        public AudioEffectPotBinding(LabeledPot<string> pot, ObservableAudioEffect effect, string propertyName)
        {
            ArgumentNullException.ThrowIfNull(pot);
            ArgumentNullException.ThrowIfNull(effect);

            if (string.IsNullOrWhiteSpace(propertyName))
            {
                throw new ArgumentException("An effect property name is required.", nameof(propertyName));
            }

            if (!effect.ContainsProperty(propertyName))
            {
                throw new ArgumentException("Effect '" + effect.EffectType.FullName + "' does not have a public property named '" + propertyName + "'.", nameof(propertyName));
            }

            if (!effect.GetPropertyInfo(propertyName).CanWrite)
            {
                throw new ArgumentException("Effect property '" + propertyName + "' is read-only.", nameof(propertyName));
            }

            mPot = pot;
            mEffect = effect;
            mPropertyName = propertyName;

            pot.Pot.ValueChanged += Pot_ValueChanged;
            pot.Disposed += Pot_Disposed;
            effect.PropertyChanged += Effect_PropertyChanged;

            UpdatePotFromEffect();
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

        private void Effect_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (mDisposed || mUpdating)
            {
                return;
            }

            if (!string.IsNullOrEmpty(e.PropertyName) && !string.Equals(e.PropertyName, mPropertyName, StringComparison.Ordinal))
            {
                return;
            }

            UpdatePotFromEffect();
        }

        private void UpdatePotFromEffect()
        {
            if (mDisposed || mPot.IsDisposed)
            {
                return;
            }

            if (mPot.InvokeRequired)
            {
                try
                {
                    mPot.BeginInvoke(new Action(UpdatePotFromEffect));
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

        public void Dispose()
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
