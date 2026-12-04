using MarathonFileUtils.Sounds.DataStructures;
using MarathonSoundsPlayer;

namespace MarathonSoundGen.Controls.Interfaces
{
    public interface ISampleControl
    {
        List<ComboBox> Selectors { get; set; }
        Dictionary<SamplePropertyName, SoundSlot> SelectedSlots { get; set; }
    }
}
