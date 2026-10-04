using Microsoft.Xna.Framework.Graphics;

class TextureManager
{
    // Мир
    public Texture2D ball;
    public Texture2D ballmurderer;
    public Texture2D balltranslucent;
    public Texture2D balldied;
    public Texture2D wall;
    public Texture2D stone;
    public Texture2D bed;
    public Texture2D chair;
    public Texture2D toilet;
    public Texture2D pumpkin;
    public Texture2D tree;
    // Интерфейс
    public Texture2D square;
    public Texture2D logo;
    public TextureManager()
    {
        ball = General.gameclient.Content.Load<Texture2D>("sprites/ball");
        ballmurderer = General.gameclient.Content.Load<Texture2D>("sprites/ballmurderer");
        balltranslucent = General.gameclient.Content.Load<Texture2D>("sprites/balltranslucent");
        balldied = General.gameclient.Content.Load<Texture2D>("sprites/balldied");
        wall = General.gameclient.Content.Load<Texture2D>("sprites/wall");
        stone = General.gameclient.Content.Load<Texture2D>("sprites/stone");
        bed = General.gameclient.Content.Load<Texture2D>("sprites/bed");
        chair = General.gameclient.Content.Load<Texture2D>("sprites/chair");
        toilet = General.gameclient.Content.Load<Texture2D>("sprites/toilet");
        pumpkin = General.gameclient.Content.Load<Texture2D>("sprites/pumpkin");
        tree = General.gameclient.Content.Load<Texture2D>("sprites/tree");
        square = General.gameclient.Content.Load<Texture2D>("sprites/square");
        logo = General.gameclient.Content.Load<Texture2D>("sprites/logo");
    }
}