using System.Drawing;

class Map
{
    public struct Object
    {
        public byte type;
        public float x;
        public float y;
        public float width;
        public float height;
        public float rotation;
        public bool collide;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(x - ((1000f * width) / 2), y - ((1000f * height) / 2), 1000f * width, 1000f * height);
            }
        }
        public Object()
        {
            width = 1f;
            height = 1f;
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
            objects.Add(new Object { x = -1150f, y = -1315f, width = 1.4482f, height = 1.428f, type = 5, rotation = 0.101037110398f }); // Тыква
            objects.Add(new Object { x = -9069f, y = -3330f, width = 1.4482f, height = 1.428f, type = 5, rotation = -0.412002423226f }); // Тыква
            objects.Add(new Object { x = -1911f, y = 2309f, width = 1.4482f, height = 1.428f, type = 5, rotation = -0.312675735495f }); // Тыква
            objects.Add(new Object { x = -9235f, y = 3477f, width = 1.4482f, height = 1.428f, type = 5, rotation = 0.308469491997f }); // Тыква
            objects.Add(new Object { x = 8363f, y = 2452f, width = 1.4482f, height = 1.428f, type = 5, rotation = 0.0723613507877f }); // Тыква
            objects.Add(new Object { x = 9205f, y = -3415f, width = 1.4482f, height = 1.428f, type = 5, rotation = -1.15167296022f }); // Тыква
            objects.Add(new Object { x = 3099f, y = -1283f, width = 1.4482f, height = 1.428f, type = 5, rotation = -0.0479616478448f }); // Тыква
        }
    }
    public void NewYearMapTheme()
    {
        lock (lockobjects)
        {
            objects.Clear();
            AddObjectsMap();
            objects.Add(new Object { x = -787f, y = 14f, width = 0.8378667f, height = 1.010175f, collide = true, type = 6 }); // Ёлка
        }
    }
    void AddObjectsMap()
    {
            objects.Add(new Object { x = 0f, y = 0f, width = 19.3382f, height = 7.2397f }); // Пол
            objects.Add(new Object { x = 2.73f, y = -3745.2f, width = 19.34434f, height = 0.3064292f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 2.73f, y = 3720f, width = 19.34434f, height = 0.3064292f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -8428f, y = -2800f, width = 0.7147f, collide = true, type = 2 }); // Кровать
            objects.Add(new Object { x = -7270f, y = -2800f, width = 0.7147f, collide = true, type = 2 }); // Кровать
            objects.Add(new Object { x = -6070f, y = -2800f, width = 0.7147f, collide = true, type = 2 }); // Кровать
            objects.Add(new Object { x = -9510f, y = -13.7f, width = 0.3447549f, height = 7.762675f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 9520f, y = -13.7f, width = 0.3447549f, height = 7.762675f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -7927.5f, y = -997.69f, width = 3.481043f, height = 0.279857f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -5021.05f, y = -2367.2f, width = 0.3447549f, height = 3.055389f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -2748.03f, y = -997.69f, width = 2.737144f, height = 0.279857f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -1550f, y = -2367.2f, width = 0.3447549f, height = 3.055389f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -60.71f, y = -997.69f, width = 3.335629f, height = 0.279857f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 2690f, y = -2367.2f, width = 0.3447549f, height = 3.055389f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 3823.59f, y = -997.69f, width = 2.582778f, height = 0.279857f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 6240f, y = -2367.2f, width = 0.3447549f, height = 3.055389f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 8546.3f, y = -997.69f, width = 2.284209f, height = 0.279857f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -459.84f, y = 2071f, width = 18.41966f, height = 0.2959f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 8611f, y = 2526.18f, width = 0.2747355f, height = 1.221519f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 7404.71f, y = 2642f, width = 2.70377f, height = 0.2024142f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 5060f, y = 2224f, width = 0.1997316f, height = 0.6070115f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -1925.79f, y = 3080f, width = 15.47141f, height = 0.2024142f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = 1970f, y = 2877f, width = 0.1997316f, height = 0.6070115f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -1709f, y = 2303.13f, width = 0.1997316f, height = 0.757061f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -2239f, y = 2877f, width = 0.1997316f, height = 0.6070115f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -6250.96f, y = 2597f, width = 6.871903f, height = 0.2024142f, collide = true, type = 1 }); // Стена
            objects.Add(new Object { x = -3310f, y = -2330f, width = 0.6894809f, height = 0.6813906f, collide = true, type = 3 }); // Кресло
            objects.Add(new Object { x = -733f, y = -2977f, width = 0.6206576f, height = 0.732279f, collide = true, type = 4 }); // Унитаз
    }
}