using Microsoft.Xna.Framework.Graphics;

class FontManager
{
    public SpriteFont font;

    public FontManager()
    {
        font = General.gameclient.Content.Load<SpriteFont>("fonts/font");
    }
}