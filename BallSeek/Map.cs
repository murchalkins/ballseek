using System.Drawing;
using System.Numerics;
using Microsoft.Xna.Framework.Graphics;

class Map
{
    public struct Object
    {
        public Texture2D texture = null!;
        public Vector2 position;
        public Vector2 size;
        public float rotation;
        public bool collide;
        public float sortinglayer;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - ((1000f * size.X) / 2), position.Y - ((1000f * size.Y) / 2), 1000f * size.X, 1000f * size.Y);
            }
        }
        public Object()
        {
            size = new Vector2(1f, 1f);
        }
    }
    public List<Object> objects = [];
    public readonly object lockobjects = new object();
    public void DefaultMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjectsMap();
        }
    }
    public void HalloweenMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjectsMap();
            objects.Add(new Object { position = new Vector2(-1150f, -1315f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.101037110398f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-1911f, 2309f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.412002423226f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-1911f, 2309f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.312675735495f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-9235f, 3477f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.308469491997f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(8363f, 2452f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.0723613507877f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(9205f, -3415f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -1.15167296022f, texture = References.texturemanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(3099f, -1283f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.0479616478448f, texture = References.texturemanager.pumpkin }); // Тыква
        }
    }
    public void NewYearMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjectsMap();
            objects.Add(new Object { position = new Vector2(-787f, 14f), size = new Vector2(0.8378667f, 1.010175f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.tree }); // Ёлка
        }
    }
    void AddObjectsMap()
    {
            objects.Add(new Object { size = new Vector2(19.3382f, 7.2397f), texture = References.texturemanager.stone }); // Пол
            objects.Add(new Object { position = new Vector2(2.73f, -3745.2f), size = new Vector2(19.34434f, 0.3064292f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(2.73f, 3720f), size = new Vector2(19.34434f, 0.3064292f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-8428f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.bed }); // Кровать
            objects.Add(new Object { position = new Vector2(-7270f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.bed }); // Кровать
            objects.Add(new Object { position = new Vector2(-6070f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.bed }); // Кровать
            objects.Add(new Object { position = new Vector2(-9510f, -13.7f), size = new Vector2(0.3447549f, 7.762675f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(9520f, -13.7f), size = new Vector2(0.3447549f, 7.762675f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-7927.5f, -997.69f), size = new Vector2(3.481043f, 0.279857f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-5021.05f, -2367.2f), size = new Vector2(0.3447549f, 3.055389f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-2748.03f, -997.69f), size = new Vector2(2.737144f, 0.279857f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-1550f, -2367.2f), size = new Vector2(0.3447549f, 3.055389f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-60.71f, -997.69f), size = new Vector2(3.335629f, 0.279857f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(2690f, -2367.2f), size = new Vector2(0.3447549f, 3.055389f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(3823.59f, -997.69f), size = new Vector2(2.582778f, 0.279857f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(6240f, -2367.2f), size = new Vector2(0.3447549f, 3.055389f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(8546.3f, -997.69f), size = new Vector2(2.284209f, 0.279857f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-459.84f, 2071f), size = new Vector2(18.41966f, 0.2959f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(8611f, 2526.18f), size = new Vector2(0.2747355f, 1.221519f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(7404.71f, 2642f), size = new Vector2(2.70377f, 0.2024142f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(5060f, 2224f), size = new Vector2(0.1997316f, 0.6070115f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-1925.79f, 3080f), size = new Vector2(15.47141f, 0.2024142f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(1970f, 2877f), size = new Vector2(0.1997316f, 0.6070115f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-1709f, 2303.13f), size = new Vector2(0.1997316f, 0.757061f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-2239f, 2877f), size = new Vector2(0.1997316f, 0.6070115f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-6250.96f, 2597f), size = new Vector2(6.871903f, 0.2024142f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.wall }); // Стена
            objects.Add(new Object { position = new Vector2(-3310f, -2330f), size = new Vector2(0.6894809f, 0.6813906f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.chair}); // Кресло
            objects.Add(new Object { position = new Vector2(-733f, -2977f), size = new Vector2(0.6206576f, 0.732279f), collide = true, sortinglayer = 0.1f, texture = References.texturemanager.toilet }); // Унитаз
    }
}