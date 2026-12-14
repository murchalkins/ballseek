using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

class SceneContentManager
{
    public Texture2D ball = null!;
    public Texture2D ballmurderer = null!;
    public Texture2D balldied = null!;
    public Texture2D ballmechanic = null!;
    public Texture2D ballspy = null!;
    public Texture2D stone = null!;
    public Texture2D bed = null!;
    public Texture2D chair = null!;
    public Texture2D toilet = null!;
    public Texture2D pumpkin = null!;
    public Texture2D tree = null!;
    public Texture2D square = null!;
    public Texture2D logo = null!;
    public Texture2D camera = null!;
    public Texture2D tablet = null!;
    public SoundEffect kill = null!;
    public SoundEffect spectatorendmatch = null!;
    public SoundEffect losematch = null!;
    public SoundEffect winmatch = null!;
    public SoundEffect countdownbeforehunt = null!;
    public SoundEffect closedoor = null!;
    public SoundEffect opendoor = null!;
    public SpriteFont font = null!;
    public ContentManager contentmanager = null!;

    public SceneContentManager(IServiceProvider provider)
    {
        contentmanager = new ContentManager(provider, "content");
    }
    public bool LoadContentScene0()
    {
        try
        {
            font = contentmanager.Load<SpriteFont>("fonts/font");
        }
        catch(Exception e)
        {
            Platform.Global.ShowMessageBox(e.Message, "Error");
            Environment.Exit(0);
            return false;
        }
        try
        {
            logo = contentmanager.Load<Texture2D>("textures/logo");
            if (logo.Width != 1000 || logo.Height != 1000)
            {
                return true;
            }
        }
        catch
        {
            return true;
        }
        return false;
    }
    public bool LoadContentScene1()
    {
        UnloadAllSceneContents();
        try
        {
            square = new Texture2D(General.gameclient.GraphicsDevice, 10, 10);
            Microsoft.Xna.Framework.Color[] colors = new Microsoft.Xna.Framework.Color[100];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = Microsoft.Xna.Framework.Color.White;
            }
            square.SetData(colors);
        }
        catch
        {
            return true;
        }
        return false;
    }
    public bool LoadContentScene2(bool sound)
    {
        UnloadAllSceneContents();
        try
        {
            if (sound)
            {
                winmatch = contentmanager.Load<SoundEffect>("sounds/winmatch");
                losematch = contentmanager.Load<SoundEffect>("sounds/losematch");
                spectatorendmatch = contentmanager.Load<SoundEffect>("sounds/spectatorendmatch");
                kill = contentmanager.Load<SoundEffect>("sounds/kill");
                countdownbeforehunt = contentmanager.Load<SoundEffect>("sounds/countdownbeforehunt");
                closedoor = contentmanager.Load<SoundEffect>("sounds/closedoor");
                opendoor = contentmanager.Load<SoundEffect>("sounds/opendoor");
            }
            ball = contentmanager.Load<Texture2D>("textures/ball");
            if (ball.Width != 250 || ball.Height != 250)
            {
                return true;
            }
            ballmechanic = contentmanager.Load<Texture2D>("textures/ballmechanic");
            if (ballmechanic.Width != 250 || ballmechanic.Height != 250)
            {
                return true;
            }
            ballspy = contentmanager.Load<Texture2D>("textures/ballspy");
            if (ballspy.Width != 250 || ballspy.Height != 250)
            {
                return true;
            }
            ballmurderer = contentmanager.Load<Texture2D>("textures/ballmurderer");
            if (ballmurderer.Width != 250 || ballmurderer.Height != 250)
            {
                return true;
            }
            balldied = contentmanager.Load<Texture2D>("textures/balldied");
            if (balldied.Width != 250 || balldied.Height != 250)
            {
                return true;
            }
            camera = contentmanager.Load<Texture2D>("textures/camera");
            if (camera.Width != 121 || camera.Height != 124)
            {
                return true;
            }
            tablet = contentmanager.Load<Texture2D>("textures/tablet");
            if (tablet.Width != 182 || tablet.Height != 232)
            {
                return true;
            }
            stone = contentmanager.Load<Texture2D>("textures/stone");
            if (stone.Width != 1000 || stone.Height != 1000)
            {
                return true;
            }
            bed = contentmanager.Load<Texture2D>("textures/bed");
            if (bed.Width != 1000 || bed.Height != 1000)
            {
                return true;
            }
            chair = contentmanager.Load<Texture2D>("textures/chair");
            if (chair.Width != 1000 || chair.Height != 1000)
            {
                return true;
            }
            toilet = contentmanager.Load<Texture2D>("textures/toilet");
            if (toilet.Width != 1000 || toilet.Height != 1000)
            {
                return true;
            }
            pumpkin = contentmanager.Load<Texture2D>("textures/pumpkin");
            if (pumpkin.Width != 190 || pumpkin.Height != 195)
            {
                return true;
            }
            tree = contentmanager.Load<Texture2D>("textures/tree");
            if (tree.Width != 1000 || tree.Height != 1000)
            {
                return true;
            }
            square = new Texture2D(General.gameclient.GraphicsDevice, 10, 10);
            Microsoft.Xna.Framework.Color[] colors = new Microsoft.Xna.Framework.Color[100];
            for (int i = 0; i < colors.Length; i++)
            {
                colors[i] = Microsoft.Xna.Framework.Color.White;
            }
            square.SetData(colors);
        }
        catch
        {
            return true;
        }
        return false;
    }
    public void UnloadAllSceneContents()
    {
        List<string> assetnames = new List<string>() { "textures/tablet", "textures/camera", "textures/ballspy", "textures/ballmechanic", "textures/logo", "sounds/opendoor", "sounds/closedoor", "sounds/winmatch", "sounds/losematch", "sounds/spectatorendmatch", "sounds/kill", "sounds/countdownbeforehunt", "textures/ball", "textures/ballmurderer", "textures/balldied", "textures/stone", "textures/bed", "textures/chair", "textures/toilet", "textures/pumpkin", "textures/tree" };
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
        ballmechanic = null!;
        ballspy = null!;
        camera = null!;
        tablet = null!;
        closedoor = null!;
        opendoor = null!;
    }
}