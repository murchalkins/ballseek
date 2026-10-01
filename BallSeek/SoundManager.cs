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
        wingame = References.gameclient.Content.Load<SoundEffect>("sounds/wingame");
        losegame = References.gameclient.Content.Load<SoundEffect>("sounds/losegame");
        spectatorendgame = References.gameclient.Content.Load<SoundEffect>("sounds/spectatorendgame");
        kill = References.gameclient.Content.Load<SoundEffect>("sounds/kill");
        countdownbeforehunt = References.gameclient.Content.Load<SoundEffect>("sounds/countdownbeforehunt");
    }
}