using Microsoft.Xna.Framework.Audio;

class SoundManager
{
    // Мир
    public SoundEffect kill = null!;
    public SoundEffect spectatorendgame = null!;
    public SoundEffect losegame = null!;
    public SoundEffect wingame = null!;
    public SoundEffect countdownbeforehunt = null!;
    public SoundManager()
    {
        wingame = General.gameclient.Content.Load<SoundEffect>("sounds/wingame");
        losegame = General.gameclient.Content.Load<SoundEffect>("sounds/losegame");
        spectatorendgame = General.gameclient.Content.Load<SoundEffect>("sounds/spectatorendgame");
        kill = General.gameclient.Content.Load<SoundEffect>("sounds/kill");
        countdownbeforehunt = General.gameclient.Content.Load<SoundEffect>("sounds/countdownbeforehunt");
    }
}