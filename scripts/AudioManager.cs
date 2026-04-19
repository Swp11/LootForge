using Godot;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; } = null!;

    [Export] public AudioStreamPlayer MusicPlayer { get; set; } = null!;
    [Export] public AudioStreamPlayer AmbientPlayer { get; set; } = null!;

    public override void _Ready()
    {
        Instance = this;
    }

    public void PlayFarmingAmbient()
    {
    }

    public void PlayBossMusic()
    {
    }

    public void PlayCraftingSfx()
    {
    }

    public void PlaySfx(string sfxName)
    {
    }

    public void CrossfadeTo(AudioStream stream, float duration = 1.0f)
    {
    }
}
