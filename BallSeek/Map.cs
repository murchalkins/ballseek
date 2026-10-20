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
                return new RectangleF(position.X - ((texture.Width * size.X) / 2), position.Y - ((texture.Height * size.Y) / 2), texture.Width * size.X, texture.Height * size.Y);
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
            objects.Add(new Object { position = new Vector2(-1150f, -1315f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.101037110398f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-1911f, 2309f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.412002423226f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-1911f, 2309f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.312675735495f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(-9235f, 3477f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.308469491997f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(8363f, 2452f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = 0.0723613507877f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(9205f, -3415f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -1.15167296022f, texture = General.scenecontentmanager.pumpkin }); // Тыква
            objects.Add(new Object { position = new Vector2(3099f, -1283f), size = new Vector2(1.4482f, 1.428f), sortinglayer = 0.1f, rotation = -0.0479616478448f, texture = General.scenecontentmanager.pumpkin }); // Тыква
        }
    }
    public void NewYearMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjectsMap();
            objects.Add(new Object { position = new Vector2(-787f, 14f), size = new Vector2(0.8378667f, 1.010175f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.tree }); // Ёлка
        }
    }
    void AddObjectsMap()
    {
        objects.Add(new Object { size = new Vector2(19.3382f, 7.2397f), texture = General.scenecontentmanager.stone }); // Пол
        objects.Add(new Object { position = new Vector2(2.73f, -3745.2f), size = new Vector2(1934.434f, 30.64292f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(2.73f, 3720f), size = new Vector2(1934.434f, 30.64292f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-9510f, -13.7f), size = new Vector2(34.47549f, 776.2675f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(9520f, -13.7f), size = new Vector2(34.47549f, 776.2675f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-7927.5f, -997.69f), size = new Vector2(348.1043f, 27.9857f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-5021.05f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-2748.03f, -997.69f), size = new Vector2(273.7144f, 27.9857f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-1550f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-60.71f, -997.69f), size = new Vector2(333.5629f, 27.9857f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(2690f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(3823.59f, -997.69f), size = new Vector2(258.2778f, 27.9857f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(6240f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(8546.3f, -997.69f), size = new Vector2(228.4209f, 27.9857f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-459.84f, 2071f), size = new Vector2(1841.966f, 29.59f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(8611f, 2526.18f), size = new Vector2(27.47355f, 122.1519f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(7404.71f, 2642f), size = new Vector2(270.377f, 20.24142f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(5060f, 2224f), size = new Vector2(19.97316f, 60.70115f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-1925.79f, 3080f), size = new Vector2(1547.141f, 20.24142f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(1970f, 2877f), size = new Vector2(19.97316f, 60.70115f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-1709f, 2303.13f), size = new Vector2(19.97316f, 75.7061f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-2239f, 2877f), size = new Vector2(19.97316f, 60.70115f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-6250.96f, 2597f), size = new Vector2(687.1903f, 20.24142f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square }); // Стена
        objects.Add(new Object { position = new Vector2(-3310f, -2330f), size = new Vector2(0.6894809f, 0.6813906f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.chair }); // Кресло
        objects.Add(new Object { position = new Vector2(-733f, -2977f), size = new Vector2(0.6206576f, 0.732279f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.toilet }); // Унитаз
        objects.Add(new Object { position = new Vector2(-8428f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.bed }); // Кровать
        objects.Add(new Object { position = new Vector2(-7270f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.bed }); // Кровать
        objects.Add(new Object { position = new Vector2(-6070f, -2800f), size = new Vector2(0.7147f, 1f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.bed }); // Кровать
    }
}