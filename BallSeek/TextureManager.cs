using Microsoft.Xna.Framework.Graphics;

class TextureManager
{
    public Texture2D ball;
    public Texture2D ballmurderer;
    public Texture2D balldied;
    public Texture2D stone;
    public Texture2D bed;
    public Texture2D chair;
    public Texture2D toilet;
    public Texture2D pumpkin;
    public Texture2D tree;
    public Texture2D square;

    public TextureManager()
    {
        ball = General.gameclient.Content.Load<Texture2D>("sprites/ball");
        ballmurderer = General.gameclient.Content.Load<Texture2D>("sprites/ballmurderer");
        balldied = General.gameclient.Content.Load<Texture2D>("sprites/balldied");
        stone = General.gameclient.Content.Load<Texture2D>("sprites/stone");
        bed = General.gameclient.Content.Load<Texture2D>("sprites/bed");
        chair = General.gameclient.Content.Load<Texture2D>("sprites/chair");
        toilet = General.gameclient.Content.Load<Texture2D>("sprites/toilet");
        pumpkin = General.gameclient.Content.Load<Texture2D>("sprites/pumpkin");
        tree = General.gameclient.Content.Load<Texture2D>("sprites/tree");
        square = new Texture2D(General.gameclient.GraphicsDevice, 10, 10);
        Microsoft.Xna.Framework.Color[] colors = new Microsoft.Xna.Framework.Color[100];
        for(int i = 0; i < colors.Length; i++)
        {
            colors[i] = Microsoft.Xna.Framework.Color.White;
        }
        square.SetData(colors);
    }
}