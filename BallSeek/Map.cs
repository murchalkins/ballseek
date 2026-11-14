using System.Drawing;
using System.Numerics;
using Microsoft.Xna.Framework.Graphics;

class Map
{
    public struct Room
    {
        public Vector2 position;
        public Vector2 size;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - (size.X / 2), position.Y - (size.Y / 2), size.X, size.Y);
            }
        }
        public Vector2 doorposition;
    }
    public struct Object
    {
        public byte id;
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
    public List<Object> objects = null!;
    public List<Room> rooms = null!;
    public object lockobjects = null!;
    public object lockrooms = null!;
    public void DefaultMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjects();
        }
    }
    public void HalloweenMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjects();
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
            AddObjects();
            objects.Add(new Object { position = new Vector2(-787f, 14f), size = new Vector2(0.8378667f, 1.010175f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.tree }); // Ёлка
        }
    }
    void AddObjects()
    {
        objects.Add(new Object { position = Vector2.Zero, size = new Vector2(19.3382f, 7.2397f), rotation = 0, sortinglayer = 0f, collide = false, texture = General.scenecontentmanager.stone });
        objects.Add(new Object { position = new Vector2(2.73f, -3745.2f), size = new Vector2(1934.434f, 30.64292f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(2.73f, 3720f), size = new Vector2(1934.434f, 30.64292f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-8428f, -2800f), size = new Vector2(0.7147f, 1f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.bed });
        objects.Add(new Object { position = new Vector2(-6070f, -2800f), size = new Vector2(0.7147f, 1f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.bed });
        objects.Add(new Object { position = new Vector2(-7270f, -2800f), size = new Vector2(0.7147f, 1f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.bed });
        objects.Add(new Object { position = new Vector2(-5021.05f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-9510f, -13.7f), size = new Vector2(34.47549f, 776.2675f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-7927.5f, -997.69f), size = new Vector2(348.1043f, 27.9857f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(9520f, -13.7f), size = new Vector2(34.47549f, 776.2675f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-1550f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(2690f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(6240f, -2367.2f), size = new Vector2(34.47549f, 305.5389f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-2748.03f, -997.69f), size = new Vector2(273.7144f, 27.9857f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-60.71f, -997.69f), size = new Vector2(333.5629f, 27.9857f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(3823.59f, -997.69f), size = new Vector2(258.2778f, 27.9857f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(8546.3f, -997.69f), size = new Vector2(228.4209f, 27.9857f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-4275f, -3033f), size = new Vector2(0.6894809f, 0.6813906f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.chair });
        objects.Add(new Object { position = new Vector2(-733f, -2977f), size = new Vector2(0.6206576f, 0.732279f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.toilet });
        objects.Add(new Object { position = new Vector2(-459.84f, 2071f), size = new Vector2(1841.966f, 29.59f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(8611f, 2526.18f), size = new Vector2(27.47355f, 122.1519f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(7404.709f, 2642f), size = new Vector2(270.377f, 20.24142f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-1925.79f, 3080f), size = new Vector2(1547.141f, 20.24142f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-1709f, 2303.13f), size = new Vector2(19.97316f, 75.7061f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-2239f, 2877f), size = new Vector2(19.97313f, 60.70115f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(1970f, 2877f), size = new Vector2(19.97316f, 60.70115f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(5060f, 2224f), size = new Vector2(19.97316f, 60.70115f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(-6250.96f, 2597f), size = new Vector2(687.1903f, 20.24142f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.square });
        objects.Add(new Object { position = new Vector2(2075f, -2979f), size = new Vector2(0.5817423f, 0.732279f), rotation = 0, sortinglayer = 0.1f, collide = true, texture = General.scenecontentmanager.toilet });
    }
    void AddRooms()
    {
        rooms.Add(new Room { position = new Vector2(-7274f, -2370f), size = new Vector2(4155.967f, 2461.004f), doorposition = new Vector2(-5692.31f, -998.91f) });
        rooms.Add(new Room { position = new Vector2(-3280f, -2370f), size = new Vector2(3120f, 2461.004f), doorposition = new Vector2(-4466f, -999f) });
        rooms.Add(new Room { position = new Vector2(580f, -2370f), size = new Vector2(3888f, 2461.004f), doorposition = new Vector2(2056f, -997f) });
        rooms.Add(new Room { position = new Vector2(4456f, -2370f), size = new Vector2(3230f, 2461.004f), doorposition = new Vector2(5587f, -1003f) });
        rooms.Add(new Room { position = new Vector2(7880f, -2370f), size = new Vector2(2920f, 2461.004f), doorposition = new Vector2(6918f, -994f) });
        rooms.Add(new Room { position = new Vector2(0f, 2890f), size = new Vector2(18700.98f, 1360.693f), doorposition = new Vector2(9036f, 2064f) });
    }
    public void ClearCreatedObjects()
    {
        lock (lockobjects)
        {
            f:
            for(int i = 0; i < objects.Count; i++)
            {
                if (objects[i].id != 0)
                {
                    objects.RemoveAt(i);
                    goto f;
                }
            }
        }
    }
    public void AddCreatedObject(float x, float y, byte id, byte type)
    {
        if (id == 0) return;
        switch (type)
        {
            case 0:
                lock (lockobjects)
                {
                    objects.Add(new Object { position = new Vector2(x, y), size = new Vector2(102.6704f, 28.14933f), collide = true, sortinglayer = 0.1f, texture = General.scenecontentmanager.square, id = id }); // Стена
                }
                break;
            case 1:
                lock (lockobjects)
                {
                    objects.Add(new Object { position = new Vector2(x, y), size = new Vector2(1f, 1f), sortinglayer = 0.2f, texture = General.scenecontentmanager.camera, id = id }); // Камера
                }
                break;
            case 2:
                lock (lockobjects)
                {
                    objects.Add(new Object { position = new Vector2(x, y), size = new Vector2(1f, 1f), sortinglayer = 0.2f, texture = General.scenecontentmanager.tablet, id = id }); // Планшет
                }
                break;
        }
    }
    public void RemoveCreatedObjectById(byte id)
    {
        if (id == 0) return;
        Object objectik = GetCreatedObjectById(id);
        if(objectik.id != 0)
        {
            lock (lockobjects)
            {
                objects.Remove(objectik);
            }
        }
    }
    Object GetCreatedObjectById(byte id)
    {
        if(id == 0) return new Object();
        lock (lockobjects)
        {
            for(int i = 0; i < objects.Count; i++)
            {
                if (objects[i].id == id)
                {
                    return objects[i];
                }
            }
        }
        return new Object();
    }
    public void InitRooms()
    {
        rooms = [];
        lockrooms = new object();
        lock (lockrooms)
        {
            AddRooms();
        }
    }
    public void InitObjects()
    {
        objects = [];
        lockobjects = new object();
        DefaultMapTheme();
    }
    public void ClearRooms()
    {
        lock (lockrooms)
        {
            rooms.Clear();
        }
        rooms = null!;
        lockrooms = null!;
    }
    public void ClearObjects()
    {
        lock (lockobjects)
        {
            objects.Clear();
        }
        objects = null!;
        lockobjects = null!;
    }
}