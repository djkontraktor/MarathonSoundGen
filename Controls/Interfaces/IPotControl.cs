using MarathonSoundsPlayer;

namespace MarathonSoundGen.Controls.Interfaces
{
    public interface IPotControl<T>
    {
        List<UserParameter<T, float>> Parameters { get; }
        List<LabeledPot<T>> Pots { get; }
    }
}
