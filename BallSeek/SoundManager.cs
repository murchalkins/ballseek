using Microsoft.Xna.Framework.Audio;

class SoundManager
{
    // Мир
    public SoundEffect kill = null!;
    public SoundEffect spectatorendmatch = null!;
    public SoundEffect losematch = null!;
    public SoundEffect winmatch = null!;
    public SoundEffect countdownbeforehunt = null!;
    public SoundManager()
    {
        winmatch = General.gameclient.Content.Load<SoundEffect>("sounds/winmatch");
        losematch = General.gameclient.Content.Load<SoundEffect>("sounds/losematch");
        spectatorendmatch = General.gameclient.Content.Load<SoundEffect>("sounds/spectatorendmatch");
        kill = General.gameclient.Content.Load<SoundEffect>("sounds/kill");
        countdownbeforehunt = General.gameclient.Content.Load<SoundEffect>("sounds/countdownbeforehunt");
    }
}