using MarathonSoundsPlayer.EffectsExtended;

namespace MarathonSoundGen.Controls
{
    public class EffectTab
    {
        public ObservableAudioEffect Effect { get; private set; }
        public TabPage Page { get; private set; }
        public EffectControl Editor { get; private set; }

        public EffectTab(ObservableAudioEffect effect, TabPage page, EffectControl editor)
        {
            Effect = effect;
            Page = page;
            Editor = editor;
        }
    }
}
