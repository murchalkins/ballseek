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
        contentmanager = new ContentManager(provider, "content");
    }
    public void LoadContentScene0()
    {
        logo = contentmanager.Load<Texture2D>("textures/logo");
        font = contentmanager.Load<SpriteFont>("fonts/font");
    }
    public void LoadContentScene1()
    {
        UnloadAllSceneContents();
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
        ball = contentmanager.Load<Texture2D>("textures/ball");
        ballmurderer = contentmanager.Load<Texture2D>("textures/ballmurderer");
        balldied = contentmanager.Load<Texture2D>("textures/balldied");
        stone = contentmanager.Load<Texture2D>("textures/stone");
        bed = contentmanager.Load<Texture2D>("textures/bed");
        chair = contentmanager.Load<Texture2D>("textures/chair");
        toilet = contentmanager.Load<Texture2D>("textures/toilet");
        pumpkin = contentmanager.Load<Texture2D>("textures/pumpkin");
        tree = contentmanager.Load<Texture2D>("textures/tree");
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
        List<string> assetnames = new List<string>() { "textures/logo", "sounds/winmatch", "sounds/losematch", "sounds/spectatorendmatch", "sounds/kill", "sounds/countdownbeforehunt", "textures/ball", "textures/ballmurderer", "textures/balldied", "textures/stone", "textures/bed", "textures/chair", "textures/toilet", "textures/pumpkin", "textures/tree" };
        contentmanager.UnloadAssets(assetnames);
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
    }
}