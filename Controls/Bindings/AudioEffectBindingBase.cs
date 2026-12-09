using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer.EffectsExtended;
using System.ComponentModel;

namespace MarathonSoundGen.Controls.Bindings
{
    public abstract class AudioEffectBindingBase : IControlBinding, IDisposable
    {

        #region Public Properties

        public ObservableAudioEffect Effect
        {
            get { return mEffect; }
        }

        public string PropertyName
        {
            get { return mPropertyName; }
        }

        #endregion

        #region Protected Properties

        protected ObservableAudioEffect mEffect { get; private set; }
        protected string mPropertyName { get; private set; }
        protected bool mUpdating;
        protected bool mDisposed;

        #endregion

        #region Abstract Members

        protected abstract void Effect_PropertyChanged(object? sender, PropertyChangedEventArgs e);
        protected abstract void UpdateControlFromEffect();
        public abstract void Dispose();

        #endregion

        #region Virtual Members

        protected virtual void ConstructBase(ObservableAudioEffect effect, string propertyName)
        {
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

            mEffect = effect;
            mPropertyName = propertyName;

            effect.PropertyChanged += Effect_PropertyChanged;

            UpdateControlFromEffect();
        }

        #endregion

    }
}
