using NAudio.Effects;

namespace MarathonSoundGen.Controls
{
    public class EffectTab
    {
        public IAudioEffect Effect { get; private set; }
        public TabPage Page { get; private set; }
        public EffectControl Editor { get; private set; }

        public EffectTab(IAudioEffect effect, TabPage page, EffectControl editor)
        {
            Effect = effect;
            Page = page;
            Editor = editor;
        }
    }
}
