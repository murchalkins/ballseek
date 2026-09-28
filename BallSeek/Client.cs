using System.Drawing;
using System.Net;
using System.Net.Sockets;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

class Client
{
    static void Main()
    {
        GameClient gameclient = new GameClient();
        gameclient.Run();
    }
}
class GameClient : Game
{
    class Player
    {
        public byte id;
        public byte state = 3;
        public float x;
        public float y;
        public float newx;
        public float newy;
        public float rotation;
        public float newrotation;
    }
    class PlayerMe
    {
        public byte id;
        public byte state = 3;
        public float x;
        public float y;
        public float rotation;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(x - ((400f * 0.5f) / 2), y - ((400f * 0.5f) / 2), (400f * 0.5f), (400f * 0.5f));
            }
        }
    }
    class Empty
    {
        public float x;
        public float y;
        public float width;
        public float height;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(x - (width / 2), y - (height / 2), width, height);
            }
        }
    }
    class Button
    {
        public byte id;
        public float x;
        public float y;
        public float width;
        public float height;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(x - ((1621 * width) / 2f), y - ((278 * height) / 2f), (1621 * width), (278 * height));
            }
        }
        public bool active = true;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.White;
    }
    class Text
    {
        public byte id;
        public string text = "";
        public float x;
        public float y;
        public float width;
        public float height;
        public bool active = true;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.Black;
        public bool fit;
    }
    class Sound
    {
        public byte id;
        public SoundEffectInstance instance = null!;
    }
    bool gamestarted;
    List<Player> players = [];
    PlayerMe me = null!;
    float cameraposx;
    float cameraposy;
    TcpClient clientme = null!;
    public Server server = null!;
    readonly GraphicsDeviceManager? devicemanager;
    byte scene;
    SpriteBatch batch = null!;
    Texture2D squareui = null!;
    Texture2D wall = null!;
    Texture2D ball = null!;
    Texture2D ballmurderer = null!;
    Texture2D balltranslucent = null!;
    Texture2D balldied = null!;
    Texture2D logo = null!;
    Texture2D stone = null!;
    Texture2D bed = null!;
    Texture2D chair = null!;
    Texture2D toilet = null!;
    Texture2D pumpkin = null!;
    Texture2D tree = null!;
    SoundEffect kill = null!;
    SoundEffect spectatorendgame = null!;
    SoundEffect losegame = null!;
    SoundEffect wingame = null!;
    SoundEffect countdownbeforehunt = null!;
    float logosize;
    SpriteFont font = null!;
    List<Button> buttons = [];
    List<Text> texts = [];
    Text inputfield = null!;
    readonly Empty mouse = new Empty { width = 1, height = 1 };
    Button selectedbutton = null!;
    MouseState state = new MouseState();
    KeyboardState state2 = new KeyboardState();
    bool fullscreen;
    Player target = null!;
    const int clientversion = 4;
    int asyncid;
    int asyncid2;
    int asyncid3;
    bool spectator;
    bool go;
    readonly Map map = new Map();
    List<Sound> instancesounds = [];
    readonly object instancesoundslock = new object();
    readonly object uilock = new object();
    readonly object playerslock = new object();
    public GameClient()
    {
        devicemanager = new GraphicsDeviceManager(this);
        IsMouseVisible = true;
        Window.Title = "BallSeek 1.1";
        Window.TextInput += (e, s) =>
        {
            if (scene == 0)
            {
                if (s.Key == Keys.Back)
                {
                    if (inputfield.text.Length > 0)
                    {
                        inputfield.text = inputfield.text.Substring(0, inputfield.text.Length - 1);
                        return;
                    }
                }
                if (s.Key == Keys.Enter)
                {
                    if (inputfield.text.Trim() == "") return;
                    JoinGame(inputfield.text);
                    if (inputfield != null)
                    {
                        inputfield.text = "";
                    }
                    return;
                }
                string allowedchars = "qwertyuiopasdfghjklzxcvbnm1234567890.:-";
                if (allowedchars.Contains(s.Character))
                {
                    inputfield.text += s.Character;
                }
            }
        };
        devicemanager.HardwareModeSwitch = false;
        devicemanager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 2;
        devicemanager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / 2;
        devicemanager.ApplyChanges();
    }
    async Task PlaySound(SoundEffectInstance instance, byte seconds, byte id)
    {
        Sound createdsound = new Sound{ id = id, instance = instance };
        createdsound.instance.Play();
        lock (instancesoundslock)
        {
            instancesounds.Add(createdsound);
        }
        await Task.Delay(seconds * 1000);
        lock (instancesoundslock)
        {
            instancesounds.Remove(createdsound);
        }
    }
    void StopSoundsById(byte id)
    {
        lock (instancesoundslock)
        {
        back:
            foreach (var item in instancesounds)
            {
                if(item.id == id)
                {
                    if (item.instance.State == SoundState.Playing)
                    {
                        item.instance.Stop();
                    }
                    instancesounds.Remove(item);
                    goto back;
                }
            }
        }
    }
    void StopAllSounds()
    {
        lock (instancesoundslock)
        {
        back:
            foreach (var item in instancesounds)
            {
                if (item.instance.State == SoundState.Playing)
                {
                    item.instance.Stop();
                }
                instancesounds.Remove(item);
                goto back;
            }
        }
    }
    void ChangeFullScreen()
    {
        fullscreen = !fullscreen;
        if (fullscreen)
        {
            devicemanager!.IsFullScreen = true;
            devicemanager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            devicemanager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;
        }
        else
        {
            devicemanager!.IsFullScreen = false;
            devicemanager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 2;
            devicemanager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / 2;
        }
        devicemanager.ApplyChanges();
    }
    async Task PacketPusher()
    {
        while (true)
        {
            if (spectator)
            {
                await Task.Delay(50);
                continue;
            }
            if (me != null)
            {
                if (me.state == 2 || me.state == 3)
                {
                    if (gamestarted)
                    {
                        if (go)
                        {
                            clientme.GetStream().Write(Protocol.Client.SetTransformPositionPlayerPacket(me.x, me.y));
                        }
                    }
                }
                if (me.state == 2 || me.state == 3 || me.state == 1)
                {
                    clientme.GetStream().Write(Protocol.Client.SetTransformRotationPlayerPacket(me.rotation));
                }
            }
            await Task.Delay(50);
        }
    }
    void PacketManager()
    {
        NetworkStream stream = clientme.GetStream();
        while (true)
        {
            int packetlength = 0;
            packetlength = StreamReader.ReadInt(stream);
            if(packetlength == -1)
            {
                return;
            }
            if(packetlength > 109)
            {
                LeaveGame(false);
                return;
            }
            
            byte[] buffer = new byte[packetlength];
                int totalReaded = 0;
                while (totalReaded < packetlength)
                {
                    int bytesReaded = stream.Read(buffer, totalReaded, packetlength - totalReaded);
                    totalReaded += bytesReaded;
                }
                HandlePacket(buffer);
        }
    }
    void HandlePacket(byte[] packet)
    {
        using (MemoryStream stream = new MemoryStream(packet))
        {
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 5:
                    float x = StreamReader.ReadFloat(stream);
                    float y = StreamReader.ReadFloat(stream);
                    byte idthis = (byte)stream.ReadByte();
                    if (me.id == idthis)
                    {
                        me.x = x;
                        me.y = y;
                    }
                    else
                    {
                        bool teleport = (byte)stream.ReadByte() == 1 ? true : false;
                        Player player = GetPlayerById(idthis);
                        if(player != null)
                        {
                            if (teleport)
                            {
                                player.x = x;
                                player.y = y;
                                player.newx = x;
                                player.newy = y;
                            }
                            else
                            {
                                player.newx = x;
                                player.newy = y;
                            }
                        }
                    }
                    break;
                case 6:
                    float rotation = StreamReader.ReadFloat(stream);
                    byte idthis2 = (byte)stream.ReadByte();
                    if (me != null)
                    {
                        if (idthis2 == me.id)
                        {
                            me.rotation = rotation;
                            break;
                        }
                    }
                    Player player2 = GetPlayerById(idthis2);
                    if (player2 != null)
                    {
                        player2.newrotation = rotation;
                    }
                    break;
                case 7:
                    byte idthis3 = (byte)stream.ReadByte();
                    Player player3 = GetPlayerById(idthis3);
                    lock (playerslock)
                    {
                        if (players.Contains(player3))
                        {
                           players.Remove(player3);
                        }
                    }
                    break;
                case 8:
                    float x2 = StreamReader.ReadFloat(stream);
                    float y2 = StreamReader.ReadFloat(stream);
                    float rotation2 = StreamReader.ReadFloat(stream);
                    byte stateid = (byte)stream.ReadByte();
                    byte idthis4 = (byte)stream.ReadByte();
                    Player newplayer = new Player();
                    newplayer.x = x2;
                    newplayer.y = y2;
                    newplayer.newx = x2;
                    newplayer.newy = y2;
                    newplayer.rotation = rotation2;
                    newplayer.newrotation = rotation2;
                    newplayer.id = idthis4;
                    newplayer.state = stateid;
                    lock (playerslock)
                    {
                        players.Add(newplayer);
                    }
                    break;
                case 9:
                    byte state = (byte)stream.ReadByte();
                    byte idthis5 = (byte)stream.ReadByte();
                    if (me != null)
                    {
                        if (idthis5 == me.id)
                        {
                            me.state = state;
                            if (me.state == 0)
                            {
                                GetTextById(5).active = false;
                                GetButtonById(4).active = false;
                                spectator = true;
                            }
                            break;
                        }
                    }
                    Player player4 = GetPlayerById(idthis5);
                    lock (playerslock)
                    {
                        if (players.Contains(player4))
                        {
                            player4.state = state;
                        }
                    }
                    break;
                case 10:
                    GetTextById(10).active = true;
                    SoundEffectInstance countdownbeforehuntinstance = countdownbeforehunt.CreateInstance();
                    _ = PlaySound(countdownbeforehuntinstance, 36, 4);
                    gamestarted = true;
                    if(me.state == 3)
                    {
                        GetTextById(5).active = true;
                        GetButtonById(4).active = true;
                        GetTextById(10).text = "Роль: Мирный";
                        GetTextById(10).color = Microsoft.Xna.Framework.Color.Lime;
                        go = true;
                        _ = PushTitle("Игра началась, прячься!", 1);
                    }
                    if (me.state == 2)
                    {
                        GetTextById(10).text = "Роль: Убийца";
                        GetTextById(10).color = Microsoft.Xna.Framework.Color.Red;
                        Task.Run(AllowingMove);
                        _ = PushTitle("Ты выйдешь на охоту через 30 секунд", 1);
                    }
                    break;
                case 11:
                    byte idthis6 = (byte)stream.ReadByte();
                    if(idthis6 == 0)
                    {
                        spectator = true;
                        me = null!;
                        gamestarted = true;
                        break;
                    }
                    me.id = idthis6;
                    break;
                case 12:
                    GetTextById(10).active = false;
                    go = false;
                    StopSoundsById(4);
                    GetTextById(9).active = false;
                    if (me == null)
                    {
                        me = new PlayerMe();
                    }
                    me.state = 3;
                    me.x = 0f;
                    me.y = 0f;
                    cameraposx = 0f;
                    cameraposy = 0f;
                    gamestarted = false;
                    target = null!;
                    spectator = false;
                    asyncid++;
                    GetTextById(5).active = false;
                    GetButtonById(4).active = false;
                    GetTextById(6).active = false;
                    GetButtonById(5).active = false;
                    GetTextById(5).text = "Скрыться";
                    lock (playerslock)
                    {
                        players.Clear();
                    }
                    break;
                case 14:
                    byte colorid = (byte)stream.ReadByte();
                    string title = StreamReader.ReadString(stream);
                    if(title == "")
                    {
                        LeaveGame(false);
                        break;
                    }
                    _ = PushTitle(title, colorid);
                    break;
                case 15:
                    float time = (float)Math.Round(StreamReader.ReadInt(stream) / 60f, 1);
                    GetTextById(9).active = true;
                    GetTextById(9).text = $"Осталось времени: {time}м";
                    break;
                case 16:
                    byte soundid = (byte)stream.ReadByte();
                    switch (soundid)
                    {
                        case 0:
                            SoundEffectInstance instance = kill.CreateInstance();
                            _ = PlaySound(instance, 2, 0);
                            break;
                        case 1:
                            SoundEffectInstance instance2 = losegame.CreateInstance();
                            _ =PlaySound(instance2, 4, 1);
                            break;
                        case 2:
                            SoundEffectInstance instance3 = wingame.CreateInstance();
                            _ = PlaySound(instance3, 2, 2);
                            break;
                        case 3:
                            SoundEffectInstance instance4 = spectatorendgame.CreateInstance();
                            _ = PlaySound(instance4, 5, 3);
                            break;
                    }
                    break;
                case 17:
                    byte holidayid = (byte)stream.ReadByte();
                    switch (holidayid)
                    {
                        case 0:
                            map.DefaultMapTheme();
                            break;
                        case 1:
                            if (pumpkin == null)
                            {
                                pumpkin = Content.Load<Texture2D>("sprites/pumpkin");
                            }
                            map.HalloweenMapTheme();
                            break;
                        case 2:
                            if (tree == null)
                            {
                                tree = Content.Load<Texture2D>("sprites/tree");
                            }
                            map.NewYearMapTheme();
                            break;
                    }
                    break;
                case 18:
                    string reason = StreamReader.ReadString(stream);
                    KickedFromGame(reason);
                    break;
            }
        }
    }
    async Task AllowingMove()
    {
        asyncid++;
        int thisid = asyncid;
        await Task.Delay(30000);
        if (thisid != asyncid)
        {
            return;
        }
        go = true;
        _ = PushTitle("Ты вышел на охоту!", 1);
    }
    async Task PushTitle(string text, byte color)
    {
        asyncid2++;
        int thisid = asyncid2;
        GetTextById(8).text = text;
        GetTextById(8).active = true;
        if(color == 0)
        {
            GetTextById(8).color = Microsoft.Xna.Framework.Color.Red;
        }
        if(color == 1)
        {
            GetTextById(8).color = Microsoft.Xna.Framework.Color.Black;
        }
        if (color == 2)
        {
            GetTextById(8).color = Microsoft.Xna.Framework.Color.Green;
        }
        await Task.Delay(3000);
        if (thisid != asyncid2)
        {
            return;
        }
        GetTextById(8).active = false;
        GetTextById(8).text = "";
        GetTextById(8).color = Microsoft.Xna.Framework.Color.Black;
    }
    public async Task PushTitleUI(string text)
    {
        asyncid3++;
        int thisid = asyncid3;
        GetTextById(4).text = text;
        GetTextById(4).active = true;
        await Task.Delay(3000);
        if (thisid != asyncid3)
        {
            return;
        }
        GetTextById(4).active = false;
        GetTextById(4).text = "";
    }
    void CreateGame()
    {
        if (server == null)
        {
            server = new Server(this);
        }
        else
        {
            if (server.disposed)
            {
                server.servlistener.Dispose();
                server = new Server(this);
            }
        }
    }
    void KickedFromGame(string reason)
    {
        LeaveGame(true);
        _ = PushTitleUI(reason);
    }
    void LeaveGame(bool kicked)
    {
        if (!kicked)
        {
            clientme.GetStream().Write(Protocol.Client.LeaveServerPacket());
        }
        gamestarted = false;
        spectator = false;
        go = false;
        clientme.Close();
        clientme = null!;
        me = null!;
        cameraposx = 0f;
        cameraposy = 0f;
        asyncid++;
        asyncid2++;
        lock (playerslock)
        {
            players.Clear();
        }
        lock (map.lockobjects)
        {
            map.objects.Clear();
        }
        if (!kicked)
        {
            if (server != null)
            {
                lock (server.playerslock)
                {
                back:
                    foreach (var item in server.players)
                    {
                        server.KickPlayer(item, "Создатель вышел из сервера");
                        goto back;
                    }
                }
                server.asyncid2++;
                server.servlistener.Dispose();
                server = null!;
            }
        }
        StopAllSounds();
        ToScene(0);
    }
    public void JoinGame(string ip)
    {
        TcpClient client = new TcpClient();
        clientme = client;
        client.NoDelay = true;
        string[] iparray = ip.Split(':');
        string address = iparray[0].Trim();
        int port = 8080;
        if(iparray.Length == 2)
        {
            port = int.Parse(iparray[1].Trim());
        }
        try
        {
            IPAddress realaddress = Dns.GetHostAddresses(address)[0];
            client.Connect(realaddress, port);
        }
        catch(Exception e)
        {
            _ = PushTitleUI(e.Message);
            return;
        }
        if (server != null)
        {
            if (server.disposed)
            {
                server.servlistener.Dispose();
                server = new Server(this);
            }
        }
        client.GetStream().Write(Protocol.Client.JoinServerPacket(clientversion));
        me = new PlayerMe();
        ToScene(1);
        Task.Run(PacketManager);
        Task.Run(PacketPusher);
    }
    void ToScene(byte scenenumber)
    {
        asyncid3++;
        lock (uilock)
        {
            buttons.Clear();
            texts.Clear();
            inputfield = null!;
        }
        switch (scenenumber)
        {
            case 0:
                lock (uilock)
                {
                    texts.Add(new Text { text = "IP-адрес сервера", y = -150f, width = 3f, height = 3f, id = 3, color = Microsoft.Xna.Framework.Color.White });
                    texts.Add(new Text { y = -250f, width = 3f, height = 3f, id = 4, color = Microsoft.Xna.Framework.Color.Red });
                    buttons.Add(new Button { id = 1, y = 400, width = 0.3f, height = 0.5f });
                    texts.Add(new Text { text = "Создать игру", y = 400f, width = 3f, height = 3f, id = 1 });
                    buttons.Add(new Button { id = 2, y = 200, width = 0.3f, height = 0.5f });
                    texts.Add(new Text { text = "Зайти в игру", y = 200f, width = 3f, height = 3f, id = 2 });
                    inputfield = new Text { width = 3f, height = 3f, id = 5 };
                }
                GetTextById(4).active = false;
                GetTextById(4).fit = true;
                break;
            case 1:
                map.DefaultMapTheme();
                lock (uilock)
                {
                    buttons.Add(new Button { id = 3, x = -750, y = -450, width = 0.2f, height = 0.4f });
                    texts.Add(new Text { text = "Выйти", x = -750, y = -450f, width = 3f, height = 3f, id = 4 });

                    buttons.Add(new Button { id = 4, x = 750, y = 450, width = 0.2f, height = 0.4f });

                    texts.Add(new Text { text = "Скрыться", x = 750, y = 450f, width = 3f, height = 3f, id = 5 });

                    buttons.Add(new Button { id = 5, x = 750, y = 450, width = 0.2f, height = 0.4f });

                    texts.Add(new Text { text = "Убить", x = 750, y = 450f, width = 3f, height = 3f, id = 6 });
                    buttons.Add(new Button { id = 6, y = 200f, width = 0.3f, height = 0.4f });

                    texts.Add(new Text { text = "Запустить игру", x = 0, y = 200f, width = 3f, height = 3f, id = 7 });
                    texts.Add(new Text { y = -200f, width = 3f, height = 3f, id = 8 });
                    texts.Add(new Text { x = 600f, y = -450f, width = 3f, height = 3f, id = 9 });
                    texts.Add(new Text { x = 600f, y = -400f, width = 3f, height = 3f, id = 10 });
                }
                GetTextById(5).active = false;
                GetButtonById(4).active = false;
                GetTextById(6).active = false;
                GetButtonById(5).active = false;
                GetTextById(7).active = false;
                GetButtonById(6).active = false;
                GetTextById(8).active = false;
                GetTextById(9).active = false;
                GetTextById(10).active = false;
                break;
        }
        scene = scenenumber;
    }
    void Disguise()
    {
        me.state = me.state == (byte)3 ? (byte)1 : (byte)3;
        bool boolmake = me.state == 3 ? false : true;
        if (boolmake)
        {
            GetTextById(5).text = "Появиться";
            clientme.GetStream().Write(Protocol.Client.SetTransformPositionPlayerPacket(me.x, me.y));
        }
        else
        {
            GetTextById(5).text = "Скрыться";
        }
            clientme.GetStream().Write(Protocol.Client.SwitchDisguisePlayerPacket(boolmake));
    }
    void Kill(Player player)
    {
        if(player != null)
        {
            clientme.GetStream().Write(Protocol.Client.KillPlayerPacket(player.id));
        }
    }
    Player GetTarget()
    {
        lock (playerslock)
        {
            return players.FirstOrDefault(item => item.state == 1 || (item.state == 3 && GetDistance(item.x, item.y, me.x, me.y) <= 200))!;
        }
    }
    Player GetPlayerById(byte id)
    {
        lock (playerslock)
        {
            return players.FirstOrDefault(item => item.id == id)!;
        }
    }
    float GetDistance(float x1, float y1, float x2, float y2)
    {
        return (float)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
    Text GetTextById(byte id)
    {
        lock (uilock)
        {
            return texts.FirstOrDefault(item => item.id == id)!;
        }
    }
    Button GetButtonById(byte id)
    {
        lock (uilock)
        {
            return buttons.FirstOrDefault(item => item.id == id)!;
        }
    }
    protected override void LoadContent()
    {
        batch = new SpriteBatch(GraphicsDevice);
        squareui = Content.Load<Texture2D>("sprites/squareui");
        font = Content.Load<SpriteFont>("fonts/font");
        ball = Content.Load<Texture2D>("sprites/ball");
        balltranslucent = Content.Load<Texture2D>("sprites/balltranslucent");
        ballmurderer = Content.Load<Texture2D>("sprites/ballmurderer");
        balldied = Content.Load<Texture2D>("sprites/balldied");
        wall = Content.Load<Texture2D>("sprites/wall");
        logo = Content.Load<Texture2D>("sprites/logo");
        stone = Content.Load<Texture2D>("sprites/stone");
        bed = Content.Load<Texture2D>("sprites/bed");
        chair = Content.Load<Texture2D>("sprites/chair");
        toilet = Content.Load<Texture2D>("sprites/toilet");
        wingame = Content.Load<SoundEffect>("sounds/wingame");
        losegame = Content.Load<SoundEffect>("sounds/losegame");
        spectatorendgame = Content.Load<SoundEffect>("sounds/spectatorendgame");
        kill = Content.Load<SoundEffect>("sounds/kill");
        countdownbeforehunt = Content.Load<SoundEffect>("sounds/countdownbeforehunt");
        ToScene(2);
        Task.Run(LogoRun);
    }
    async Task LogoRun()
    {
        await Task.Delay(3000);
        ToScene(0);
    }
    protected override void Update(GameTime gameTime)
    {
        Matrix newmatrix = Matrix.Invert(GetUIMatrix());
        Vector2 mousenew = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), newmatrix);
        mouse.x = mousenew.X;
        mouse.y = mousenew.Y;
        if(scene == 2)
        {
            if (logosize < 0.8f)
            {
                logosize += 0.005f;
            }
        }
        float amount = (float)gameTime.ElapsedGameTime.TotalSeconds * 6f;
        lock (playerslock)
        {
            foreach(var item in players)
            {
                item.x = MathHelper.Lerp(item.x, item.newx, amount);
                item.y = MathHelper.Lerp(item.y, item.newy, amount);
                float normalized = MathHelper.WrapAngle(item.newrotation - item.rotation);
                item.rotation = MathHelper.Lerp(item.rotation, item.rotation + normalized, amount);
            }
        }
        lock (uilock)
        {
            foreach (var item in buttons)
            {
                if (!item.active) continue;
                if (mouse.angle.IntersectsWith(item.angle))
                {
                    selectedbutton = item;
                    selectedbutton.color = Microsoft.Xna.Framework.Color.Gray;
                    break;
                }
                else
                {
                    if (selectedbutton != null)
                    {
                        selectedbutton.color = Microsoft.Xna.Framework.Color.White;
                        selectedbutton = null!;
                    }
                }
            }
        }

            if (Mouse.GetState().LeftButton == ButtonState.Released && state.LeftButton == ButtonState.Pressed)
            {
                if (selectedbutton != null)
                {
                    if (selectedbutton.id == 1)
                    {
                        CreateGame();
                    }
                    if (selectedbutton.id == 2)
                    {
                        if (inputfield.text.Trim() == "") return;
                        JoinGame(inputfield.text.Trim());
                        if (inputfield != null)
                        {
                        inputfield.text = "";
                        }
                    }
                    if (selectedbutton.id == 3)
                    {
                        LeaveGame(false);
                    }
                    if (selectedbutton.id == 4)
                    {
                        Disguise();
                    }
                    if(selectedbutton.id == 5)
                    {
                    Kill(target);
                    }
                    if(selectedbutton.id == 6)
                    {
                    GetTextById(7).active = false;
                    GetButtonById(6).active = false;
                    server.StartGame();
                    }
                }
            }
        
        state = Mouse.GetState();
        if (Keyboard.GetState().IsKeyUp(Keys.F11) && state2.IsKeyDown(Keys.F11))
        {
            ChangeFullScreen();
        }
        state2 = Keyboard.GetState();
        if (scene == 1)
        {
            if(me != null)
            {
                if(me.state == 3 || me.state == 2) {
                    lock (map.lockobjects) {
                        foreach (var item in map.objects)
                        {
                            if (item.collide)
                            {
                                if (item.angle.IntersectsWith(me.angle))
                                {
                                    RectangleF leftrect = new RectangleF(item.angle.Left, item.angle.Top, 1, item.angle.Height);
                                    RectangleF rightrect = new RectangleF(item.angle.Right, item.angle.Top, 1, item.angle.Height);
                                    RectangleF bottomrect = new RectangleF(item.angle.Left, item.angle.Bottom, item.angle.Width, 1);
                                    RectangleF toprect = new RectangleF(item.angle.Left, item.angle.Top, item.angle.Width, 1);
                                    if (leftrect.IntersectsWith(me.angle))
                                    {
                                        me.x -= 6f;
                                    }
                                    if (rightrect.IntersectsWith(me.angle))
                                    {
                                        me.x += 6f;
                                    }
                                    if (toprect.IntersectsWith(me.angle))
                                    {
                                        me.y -= 6f;
                                    }
                                    if (bottomrect.IntersectsWith(me.angle))
                                    {
                                        me.y += 6f;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (!spectator)
            {
                if (me != null)
                {
                    cameraposx = me.x;
                    cameraposy = me.y;
                }
            }
            else
            {
                if (Keyboard.GetState().IsKeyDown(Keys.W))
                {
                    cameraposy -= 12f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.S))
                {
                    cameraposy += 12f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.A))
                {
                    cameraposx -= 12f;
                }
                if (Keyboard.GetState().IsKeyDown(Keys.D))
                {
                    cameraposx += 12f;
                }
            }
            if (server != null)
            {
                if (!server.gamestarted)
                {
                    if (server.GetPlayersAuthorized() > 1)
                    {
                        GetTextById(7).active = true;
                        GetButtonById(6).active = true;
                    }
                    else
                    {
                        GetTextById(7).active = false;
                        GetButtonById(6).active = false;
                    }
                }
            }
            if (gamestarted)
            {
                if (me != null)
                {
                    if (me.state == 2)
                    {
                        target = GetTarget();
                        if (target != null)
                        {
                            if (go)
                            {
                                GetTextById(6).active = true;
                                GetButtonById(5).active = true;
                            }
                            else
                            {
                                GetTextById(6).active = false;
                                GetButtonById(5).active = false;
                            }
                        }
                        else
                        {
                            GetTextById(6).active = false;
                            GetButtonById(5).active = false;
                        }
                    }
                }
            }
            if (!spectator)
            {
                if (gamestarted)
                {
                    if (me != null)
                    {
                        if (me.state != 1)
                        {
                            if (go)
                            {
                                if (Keyboard.GetState().IsKeyDown(Keys.W))
                                {
                                    me.y -= 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.S))
                                {
                                    me.y += 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.A))
                                {
                                    me.x -= 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.D))
                                {
                                    me.x += 6f;
                                }
                            }
                        }
                    }
                }
            }
            if (spectator) return;
            Matrix newmatrix2 = Matrix.Invert(GetWorldMatrix());
            Vector2 mousenew2 = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), newmatrix2);
            if (me != null)
            {
                float newx = mousenew2.X - me.x;
                float newy = mousenew2.Y - me.y;
                me.rotation = (float)Math.Atan2(newy, newx);
            }
        }

    }
    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.Black);
        if (scene == 1)
        {
            batch.Begin(SpriteSortMode.FrontToBack, transformMatrix: GetWorldMatrix());
            lock (map.lockobjects)
            {
                foreach (var item in map.objects) // Объекты карты
                {
                    switch (item.type)
                    {
                        case 0:
                            batch.Draw(stone, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(stone.Width / 2, stone.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0f);
                            break;
                        case 1:
                            batch.Draw(wall, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(wall.Width / 2, wall.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            break;
                        case 2:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1700)
                                batch.Draw(bed, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(bed.Width / 2, bed.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            break;
                        case 3:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1500)
                                batch.Draw(chair, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(chair.Width / 2, chair.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            break;
                        case 4:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1500)
                                batch.Draw(toilet, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(toilet.Width / 2, toilet.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            break;
                        case 5:
                            if (pumpkin != null)
                            {
                                if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1400)
                                    batch.Draw(pumpkin, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(pumpkin.Width / 2, pumpkin.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            }
                            break;
                        case 6:
                            if (tree != null)
                            {
                                if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1600)
                                    batch.Draw(tree, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(tree.Width / 2, tree.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0.1f);
                            }
                            break;
                    }
                }
            }
            if (me != null) // Наш силуэт
            {
                switch (me.state)
                {
                    case 3:
                        batch.Draw(ball, new Vector2(me.x, me.y), null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(ball.Width / 2, ball.Height / 2), 0.5f, SpriteEffects.None, 0.3f);
                        break;
                    case 2:
                        batch.Draw(ballmurderer, new Vector2(me.x, me.y), null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(ballmurderer.Width / 2, ballmurderer.Height / 2), 0.5f, SpriteEffects.None, 0.4f);
                        break;
                    case 1:
                        batch.Draw(balltranslucent, new Vector2(me.x, me.y), null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(balltranslucent.Width / 2, balltranslucent.Height / 2), 0.5f, SpriteEffects.None, 1f);
                        break;
                    case 0:
                        batch.Draw(balldied, new Vector2(me.x, me.y), null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(balldied.Width / 2, balldied.Height / 2), 0.5f, SpriteEffects.None, 0.2f);
                        break;
                }
            }
            lock (playerslock)
            {
                foreach (var item in players) // Чужие силуэты
                {
                    switch (item.state)
                    {
                        case 3:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1300)
                                batch.Draw(ball, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(ball.Width / 2, ball.Height / 2), 0.5f, SpriteEffects.None, 0.3f);
                            break;
                        case 2:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1300)
                                batch.Draw(ballmurderer, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(ballmurderer.Width / 2, ballmurderer.Height / 2), 0.5f, SpriteEffects.None, 0.4f);
                            break;
                        case 1:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1300)
                                batch.Draw(balltranslucent, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(balltranslucent.Width / 2, balltranslucent.Height / 2), 0.5f, SpriteEffects.None, 1f);
                            break;
                        case 0:
                            if (GetDistance(cameraposx, cameraposy, item.x, item.y) <= 1300)
                                batch.Draw(balldied, new Vector2(item.x, item.y), null, Microsoft.Xna.Framework.Color.White, item.rotation, new Vector2(balldied.Width / 2, balldied.Height / 2), 0.5f, SpriteEffects.None, 0.2f);
                            break;
                    }
                }
            }
                batch.End();
            
        }
        batch.Begin(transformMatrix: GetUIMatrix());
        if (scene == 2)
        {
            lock (uilock)
            {
                batch.Draw(logo, Vector2.Zero, null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(logo.Width / 2, logo.Height / 2), logosize, SpriteEffects.None, 0f);
            }
        }
        lock (uilock)
        {
            foreach (var item in buttons)
            {
                if (!item.active) continue;
                batch.Draw(squareui, new Vector2(item.x, item.y), null, item.color, 0f, new Vector2(squareui.Width / 2, squareui.Height / 2), new Vector2(item.width, item.height), SpriteEffects.None, 1f);
            }
            foreach (var item in texts)
            {
                if (!item.active) continue;
                if (item.text == "") continue;
                if (item.fit)
                {
                    Vector2 scaletext = font.MeasureString(item.text);
                    float targetscalex = item.width;
                    if (scaletext.X > 600)
                    {
                        targetscalex = 1800f / scaletext.X;
                    }
                    batch.DrawString(font, item.text, new Vector2(item.x, item.y), item.color, 0f, new Vector2(scaletext.X / 2, scaletext.Y / 2), new Vector2(targetscalex, item.height), SpriteEffects.None, 0f);
                }
                else
                {
                    batch.DrawString(font, item.text, new Vector2(item.x, item.y), item.color, 0f, new Vector2(font.MeasureString(item.text).X / 2, font.MeasureString(item.text).Y / 2), new Vector2(item.width, item.height), SpriteEffects.None, 0f);
                }
            }

            if (inputfield != null)
            {
                if (inputfield.active)
                {
                    batch.Draw(squareui, new Vector2(inputfield.x, inputfield.y), null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(squareui.Width / 2, squareui.Height / 2), new Vector2(0.6f, 0.5f), SpriteEffects.None, 1f);
                    if (inputfield.text != "")
                    {
                        Vector2 scaletext = font.MeasureString(inputfield.text);
                        float targetscalex = inputfield.width;
                        if (scaletext.X > 300)
                        {
                            targetscalex = 900f / scaletext.X;
                        }
                        batch.DrawString(font, inputfield.text, new Vector2(inputfield.x, inputfield.y), inputfield.color, 0f, new Vector2(scaletext.X / 2, scaletext.Y / 2), new Vector2(targetscalex, inputfield.height), SpriteEffects.None, 0f);
                    }
                }
            }
        }
            batch.End();
        
    }
    Matrix GetUIMatrix()
    {
        return Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
    Matrix GetWorldMatrix()
    {
        return Matrix.CreateTranslation(new Vector3(-cameraposx, -cameraposy, 0f)) * Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
}