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
        ball = References.gameclient.Content.Load<Texture2D>("sprites/ball");
        ballmurderer = References.gameclient.Content.Load<Texture2D>("sprites/ballmurderer");
        balltranslucent = References.gameclient.Content.Load<Texture2D>("sprites/balltranslucent");
        balldied = References.gameclient.Content.Load<Texture2D>("sprites/balldied");
        wall = References.gameclient.Content.Load<Texture2D>("sprites/wall");
        stone = References.gameclient.Content.Load<Texture2D>("sprites/stone");
        bed = References.gameclient.Content.Load<Texture2D>("sprites/bed");
        chair = References.gameclient.Content.Load<Texture2D>("sprites/chair");
        toilet = References.gameclient.Content.Load<Texture2D>("sprites/toilet");
        pumpkin = References.gameclient.Content.Load<Texture2D>("sprites/pumpkin");
        tree = References.gameclient.Content.Load<Texture2D>("sprites/tree");
        square = References.gameclient.Content.Load<Texture2D>("sprites/square");
        logo = References.gameclient.Content.Load<Texture2D>("sprites/logo");
    }
}