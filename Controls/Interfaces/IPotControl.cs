using MarathonSoundsPlayer;

namespace MarathonSoundGen.Controls.Interfaces
{
    public interface IPotControl
    {
        List<FloatParameter> Parameters { get; set; }
        List<LabeledPot> Pots { get; set; }
    }
}
