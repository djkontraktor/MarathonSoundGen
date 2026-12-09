using MarathonSoundGen.Controls.Interfaces;
using MarathonSoundsPlayer.EffectsExtended;

namespace MarathonSoundGen.Controls.Bindings
{
    public static class BindingHelpers
    {

        public static void BindControl(Control control, string paramName, ref ObservableAudioEffect effect, ref Dictionary<string, IControlBinding> bindings)
        {
            if (bindings.TryGetValue(paramName, out IControlBinding _) && bindings[paramName] != null)
            {
                bindings[paramName].Dispose();
            }

            if (control is LabeledPot<string> pot)
            {
                bindings[paramName] = new AudioEffectPotBinding(pot, effect, paramName);
            }

            if (control is CheckBox boolControl)
            {
                bindings[paramName] = new AudioEffectCheckBoxBinding(boolControl, effect, paramName);
            }

            if (control is ComboBox selectorControl)
            {
                bindings[paramName] = new AudioEffectComboBoxBinding(selectorControl, effect, paramName);
            }

            if (control is NumericUpDown intControl)
            {
                bindings[paramName] = new AudioEffectNumericUpDownBinding(intControl, effect, paramName);
            }
            
        }

    }
}
