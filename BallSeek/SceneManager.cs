using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

class SceneContentManager
{
    public Texture2D ball = null!;
    public Texture2D ballmurderer = null!;
    public Texture2D balldied = null!;
    public Texture2D stone = null!;
    public Texture2D bed = null!;
    public Texture2D chair = null!;
    public Texture2D toilet = null!;
    public Texture2D pumpkin = null!;
    public Texture2D tree = null!;
    public Texture2D square = null!;
    public Texture2D logo = null!;
    public SoundEffect kill = null!;
    public SoundEffect spectatorendmatch = null!;
    public SoundEffect losematch = null!;
    public SoundEffect winmatch = null!;
    public SoundEffect countdownbeforehunt = null!;
    public SpriteFont font = null!;
    public ContentManager contentmanager = null!;

    public SceneContentManager(IServiceProvider provider)
    {
        contentmanager = new ContentManager(provider);
    }
    public void LoadContentScene0()
    {
        logo = contentmanager.Load<Texture2D>("sprites/logo");
    }
    public void LoadContentScene1()
    {
        UnloadAllSceneContents();
        font = contentmanager.Load<SpriteFont>("fonts/font");
        square = new Texture2D(General.gameclient.GraphicsDevice, 10, 10);
        Microsoft.Xna.Framework.Color[] colors = new Microsoft.Xna.Framework.Color[100];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Microsoft.Xna.Framework.Color.White;
        }
        square.SetData(colors);
    }
    public void LoadContentScene2()
    {
        UnloadAllSceneContents();
        winmatch = contentmanager.Load<SoundEffect>("sounds/winmatch");
        losematch = contentmanager.Load<SoundEffect>("sounds/losematch");
        spectatorendmatch = contentmanager.Load<SoundEffect>("sounds/spectatorendmatch");
        kill = contentmanager.Load<SoundEffect>("sounds/kill");
        countdownbeforehunt = contentmanager.Load<SoundEffect>("sounds/countdownbeforehunt");
        font = contentmanager.Load<SpriteFont>("fonts/font");
        ball = contentmanager.Load<Texture2D>("sprites/ball");
            ballmurderer = contentmanager.Load<Texture2D>("sprites/ballmurderer");
            balldied = contentmanager.Load<Texture2D>("sprites/balldied");
            stone = contentmanager.Load<Texture2D>("sprites/stone");
            bed = contentmanager.Load<Texture2D>("sprites/bed");
            chair = contentmanager.Load<Texture2D>("sprites/chair");
            toilet = contentmanager.Load<Texture2D>("sprites/toilet");
            pumpkin = contentmanager.Load<Texture2D>("sprites/pumpkin");
            tree = contentmanager.Load<Texture2D>("sprites/tree");
        
        square = new Texture2D(General.gameclient.GraphicsDevice, 10, 10);
        Microsoft.Xna.Framework.Color[] colors = new Microsoft.Xna.Framework.Color[100];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Microsoft.Xna.Framework.Color.White;
        }
        square.SetData(colors);
    }
    public void UnloadAllSceneContents()
    {
        contentmanager.Unload();
        if (square != null)
        {
            square.Dispose();
            square = null!;
        }
        ball = null!;
        ballmurderer = null!;
        balldied = null!;
        stone = null!;
        bed = null!;
        chair = null!;
        toilet = null!;
        pumpkin = null!;
        tree = null!;
        logo = null!;
        kill = null!;
        spectatorendmatch = null!;
        losematch = null!;
        winmatch = null!;
        countdownbeforehunt = null!;
        font = null!;
    }
}