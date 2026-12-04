using MarathonSoundsPlayer;

namespace MarathonSoundGen.Controls
{
    public class SoundSourceTab
    {
        public SoundSource SoundSource { get; private set; }
        public TabPage Page { get; private set; }
        public SoundSourceControl Editor { get; private set; }

        public SoundSourceTab(SoundSource soundSource, TabPage page, SoundSourceControl editor)
        {
            SoundSource = soundSource;
            Page = page;
            Editor = editor;
        }
    }
}
