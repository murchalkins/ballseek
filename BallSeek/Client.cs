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
        public byte state = 2;
        public Vector2 position;
        public Vector2 newposition;
        public float rotation;
        public float newrotation;
        public byte roleid;
        public byte rolesubid;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - (General.scenecontentmanager.ball.Width / 2), position.Y - (General.scenecontentmanager.ball.Height / 2), General.scenecontentmanager.ball.Width, General.scenecontentmanager.ball.Height);
            }
        }
        public Texture2D texture = General.scenecontentmanager.ball;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.White;
        public float sortinglayer = 0.3f;
    }
    class PlayerMe
    {
        public byte state = 2;
        public Vector2 position;
        public float rotation;
        public Vector2 oldposition;
        public float oldrotation;
        public byte roleid;
        public byte rolesubid;
        public bool move;
        public Player target = null!;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - ((General.scenecontentmanager.ball.Width * 0.5f) / 2), position.Y - ((General.scenecontentmanager.ball.Height * 0.5f) / 2), (General.scenecontentmanager.ball.Width * 0.5f), (General.scenecontentmanager.ball.Height * 0.5f));
            }
        }
        public bool IsMurderer()
        {
            return roleid == 1;
        }
        public Texture2D texture = null!;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.White;
        public float sortinglayer = 0.3f;
        public bool placingcamera;
        public bool viewingcamera;
        public Vector2? cameraposition;
        public Vector2? doorposition;
        public bool doorcooldown;
        public bool haveplayer;
        // Ниже важно
        public byte id;
        public TcpClient client = null!;
        public bool matchstarted;
        public bool visitor;
        public Camera camera = new Camera();
        public bool keepalived;
    }
    class Empty
    {
        public Vector2 position;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - 0.5f, position.Y - 0.5f, 1, 1);
            }
        }
    }
    class Button
    {
        public byte id;
        public Vector2 position;
        public Vector2 size;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - ((General.scenecontentmanager.square.Width * size.X) / 2f), position.Y - ((General.scenecontentmanager.square.Height * size.Y) / 2f), (General.scenecontentmanager.square.Width * size.X), (General.scenecontentmanager.square.Height * size.Y));
            }
        }
        public bool active = true;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.White;
        public TextButton text = null!;
    }
    class TextButton
    {
        public string text = "";
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.Black;
    }
    class Text
    {
        public byte id;
        public string text = "";
        public Vector2 position;
        public Vector2 size;
        public bool active = true;
        public Microsoft.Xna.Framework.Color color = Microsoft.Xna.Framework.Color.Black;
        public bool fit;
        public bool rightorigin;
    }
    class Sound
    {
        public byte id;
        public SoundEffectInstance instance = null!;
    }
    class Camera
    {
        public Vector2 position;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - 960, position.Y - 540, 1920, 1080);
            }
        }
    }
    class InputField
    {
        public byte id;
        public string text = "";
        public Vector2 position;
        public Vector2 size;
        public bool active = true;
    }
    List<Player> players = [];
    PlayerMe me = null!;
    readonly GraphicsDeviceManager? devicemanager;
    byte scene;
    SpriteBatch batch = null!;
    float logosize;
    List<Button> buttons = [];
    List<Text> texts = [];
    InputField inputfield = null!;
    readonly Empty mouse = new Empty();
    Button selectedbutton = null!;
    MouseState state = new MouseState();
    readonly Map map = new Map();
    List<Sound> instancesounds = [];
    readonly object instancesoundslock = new object();
    readonly object uilock = new object();
    readonly object playerslock = new object();
    bool pressedctrl;
    bool pressedv;
    Dictionary<string, object> settings = [];
    bool error;
    CancellationTokenSource source = new CancellationTokenSource();
    CancellationTokenSource sourcetitle = new CancellationTokenSource();
    float timermurderer;
    RectangleF screen = new RectangleF(-960, -540, 1920, 1080);
    float seconds;
    int fps;
    int savedfps;
    public bool loading;

    public GameClient()
    {
        General.gameclient = this;
        devicemanager = new GraphicsDeviceManager(this);
        IsMouseVisible = true;
        Window.Title = "BallSeek 1.1.1";
        Window.KeyDown += (e, s) =>
        {
            if (s.Key == Keys.F11)
            {
                ChangeFullScreen();
            }
            if(s.Key == Keys.LeftControl)
            {
                pressedctrl = true;
            }
            if (s.Key == Keys.V)
            {
                pressedv = true;
            }
            if (pressedctrl && pressedv && scene == 1)
            {
                    if (inputfield != null)
                    {
                        string text = Platform.Global.GetTextFromClipboard()!;
                        if (text != null)
                        {
                            string allowedchars = "qwertyuiopasdfghjklzxcvbnm1234567890.:-";
                            for (int i = 0; i < text.Length; i++)
                            {
                                if (!allowedchars.Contains(text[i]))
                                {
                                    return;
                                }
                            }
                            inputfield.text += text;
                        }
                    }
                
            }
        };
        Window.KeyUp += (e, s) =>
        {
            if (s.Key == Keys.LeftControl)
            {
                pressedctrl = false;
            }
            if (s.Key == Keys.V)
            {
                pressedv = false;
            }
        };
        Window.TextInput += (e, s) =>
        {
            if (scene == 1)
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
                        if (inputfield.text == "") return;
                        string cashtext = inputfield.text;
                        inputfield.text = "";
                        JoinMatch(cashtext);
                        return;
                    }
                    string allowedchars = "qwertyuiopasdfghjklzxcvbnm1234567890.:-";
                    if (allowedchars.Contains(s.Character))
                    {
                        inputfield.text += s.Character;
                    }
                
            }
        };
        devicemanager.SynchronizeWithVerticalRetrace = false;
        LoadSettings();
        if (settings["fps"] is int fps)
        {
        if(fps <= 1)
        {
        fps = -1;
        settings["fps"] = -1;
        }
        if (fps == -1)
        {
        IsFixedTimeStep = false;
        }
        else
        {
        IsFixedTimeStep = true;
        TargetElapsedTime = TimeSpan.FromSeconds(1f / fps);
        }
        }
        devicemanager.HardwareModeSwitch = false;
        devicemanager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 2;
        devicemanager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / 2;
        devicemanager.ApplyChanges();
    }
    async Task PlaySound(SoundEffectInstance instance, byte seconds, byte id)
    {
      
            Sound createdsound = new Sound { id = id, instance = instance };
            createdsound.instance.Play();
            lock (instancesoundslock)
            {
                instancesounds.Add(createdsound);
            }
            await Task.Delay(seconds * 1000, source.Token);
            lock (instancesoundslock)
            {
                instancesounds.Remove(createdsound);
            }
    }
    void StopSoundsById(byte id)
    {
        if (!bool.Parse(settings["sound"].ToString()!)) return;
        lock (instancesoundslock)
        {
        back:
            for(int i = 0; i < instancesounds.Count; i++)
            {
                if (instancesounds[i].id == id)
                {
                    if (instancesounds[i].instance.State == SoundState.Playing)
                    {
                        instancesounds[i].instance.Stop();
                    }
                    instancesounds.Remove(instancesounds[i]);
                    goto back;
                }
            }
        }
    }
    void StopAllSounds()
    {
        if (!bool.Parse(settings["sound"].ToString()!)) return;
        lock (instancesoundslock)
        {
        back:
            if (instancesounds.Count > 0)
            {
                if (instancesounds[0].instance.State == SoundState.Playing)
                {
                    instancesounds[0].instance.Stop();
                }
                instancesounds.Remove(instancesounds[0]);
                goto back;
            }
        }
    }
    void ChangeFullScreen()
    {
        if (!devicemanager!.IsFullScreen)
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
    async Task MovementPacketsPlayer()
    {
        while (true)
        {
            source.Token.ThrowIfCancellationRequested();
            if (me.haveplayer)
            {
                if(me.roleid == 1)
                {
                    if (me.matchstarted)
                    {
                        if (me.move)
                        {
                            if (me.oldposition != me.position)
                            {
                                PushPacket<Protocol.Client.TransformPositionPlayerPacket>(me.client, Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
                                me.oldposition = me.position;
                                if (me.viewingcamera)
                                {
                                    me.viewingcamera = false;
                                    me.camera.position = me.position;
                                    PushPacket<Protocol.Client.UseCameraPacket>(me.client, Protocol.Client.SendUseCameraPacket(false));
                                }
                            }
                        }
                    }
                    if (me.oldrotation != me.rotation)
                    {
                        PushPacket<Protocol.Client.TransformRotationPlayerPacket>(me.client, Protocol.Client.SendTransformRotationPlayerPacket(me.rotation, false));
                        me.oldrotation = me.rotation;
                    }
                }
                else
                {
                    if (!me.visitor && me.state != 0)
                    {
                        if (me.matchstarted)
                        {
                            if (me.state == 2)
                            {
                                if (me.oldposition != me.position)
                                {
                                    PushPacket<Protocol.Client.TransformPositionPlayerPacket>(me.client, Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
                                    me.oldposition = me.position;
                                }
                            }
                        }
                        if (me.oldrotation != me.rotation)
                        {
                            PushPacket<Protocol.Client.TransformRotationPlayerPacket>(me.client, Protocol.Client.SendTransformRotationPlayerPacket(me.rotation, false));
                            me.oldrotation = me.rotation;
                        }
                    }
                }
            }
            await Task.Delay(50, source.Token);
        }
    }
    async Task KeepAlivePlayer()
    {
        while (true)
        {
            source.Token.ThrowIfCancellationRequested();
            me.keepalived = false;
            PushPacket<Protocol.Client.KeepAlivePacket>(me.client, Protocol.Client.SendKeepAlivePacket(false));
            await Task.Delay(10000, source.Token);
            if (!me.keepalived)
            {
                KickedFromMatch("Превышено время ожидания");
            }
        }
    }
    void PacketManager()
    {
            NetworkStream stream = me.client.GetStream();
            while (true)
            {
                int packetlength = 0;
                packetlength = StreamReader.ReadInt(stream);
                if (packetlength == -1)
                {
                    return;
                }
                if (packetlength > 109)
                {
                LeaveMatch(false);
                return;
                }
                ReadPacket(packetlength, stream);
            }
    }
    void ReadPacket(int packetlength, NetworkStream stream)
    {
        Span<byte> buffer = stackalloc byte[packetlength];
        int totalReaded = 0;
        while (totalReaded < packetlength)
        {
            int bytesReaded = stream.Read(buffer.Slice(totalReaded, packetlength - totalReaded));
            totalReaded += bytesReaded;
        }
        HandlePacket(buffer.ToArray());
    }
    void HandlePacket(byte[] packet)
    {
        using MemoryStream stream = new MemoryStream(packet);
        
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 8:
                float x = StreamReader.ReadFloat(stream);
                float y = StreamReader.ReadFloat(stream);
                byte idthis = (byte)stream.ReadByte();
                Player player = GetPlayerById(idthis);
                if (player != null)
                {
                    player.newposition = new Vector2(x, y);
                }
                break;
            case 23:
                float x23 = StreamReader.ReadFloat(stream);
                float y23 = StreamReader.ReadFloat(stream);
                byte idthis22 = (byte)stream.ReadByte();
                if(me.haveplayer)
                {
                    if(me.id == idthis22)
                    {
                        me.position = new Vector2(x23, y23);
                        me.oldposition = new Vector2(x23, y23);
                        break;
                    }
                }
                Player player22 = GetPlayerById(idthis22);
                if (player22 != null)
                {
                    player22.position = new Vector2(x23, y23);
                    player22.newposition = new Vector2(x23, y23);
                }
                break;
            case 26:
                float rotation2 = StreamReader.ReadFloat(stream);
                byte idthis223 = (byte)stream.ReadByte();
                if (me.haveplayer)
                {
                    if (me.id == idthis223)
                    {
                        me.rotation = rotation2;
                        me.oldrotation = rotation2;
                        break;
                    }
                }
                Player player223 = GetPlayerById(idthis223);
                if (player223 != null)
                {
                    player223.newrotation = rotation2;
                    player223.rotation = rotation2;
                }
                break;
            case 9:
                    float rotation = StreamReader.ReadFloat(stream);
                    byte idthis2 = (byte)stream.ReadByte();
                    if (me.haveplayer)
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
                case 10:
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
                case 11:
                    float x2 = StreamReader.ReadFloat(stream);
                    float y2 = StreamReader.ReadFloat(stream);
                    float rotation256 = StreamReader.ReadFloat(stream);
                    byte stateid = (byte)stream.ReadByte();
                    byte idthis4 = (byte)stream.ReadByte();
                    Player newplayer = new Player();
                    newplayer.position = new Vector2(x2, y2);
                    newplayer.newposition = new Vector2(x2, y2);
                    newplayer.rotation = rotation256;
                    newplayer.newrotation = rotation256;
                    newplayer.id = idthis4;
                    newplayer.state = stateid;
                if (stateid == 1)
                {
                    newplayer.color = new Microsoft.Xna.Framework.Color(Microsoft.Xna.Framework.Color.DarkSlateGray.R, Microsoft.Xna.Framework.Color.DarkSlateGray.G, Microsoft.Xna.Framework.Color.DarkSlateGray.B, (byte)5);
                }
                if (stateid == 2)
                {
                    newplayer.color = Microsoft.Xna.Framework.Color.White;
                }
                if (stateid == 0)
                {
                    newplayer.texture = General.scenecontentmanager.balldied;
                }
                lock (playerslock)
                    {
                        players.Add(newplayer);
                    }
                    break;
                case 12:
                    byte state = (byte)stream.ReadByte();
                    byte idthis5 = (byte)stream.ReadByte();
                    if (me.haveplayer)
                    {
                        if (idthis5 == me.id)
                        {
                        if (state == 0)
                        {
                            GetButtonById(2).active = false;
                            GetButtonById(6).active = false;
                            me.texture = General.scenecontentmanager.balldied;
                            me.color = Microsoft.Xna.Framework.Color.White;
                            me.sortinglayer = 0.2f;
                        }
                        me.state = state;
                            break;
                        }
                    }
                    Player player4 = GetPlayerById(idthis5);
                    lock (playerslock)
                    {
                        if (players.Contains(player4))
                        {
                        if(state == 1)
                        {
                            player4.color = new Microsoft.Xna.Framework.Color(Microsoft.Xna.Framework.Color.DarkSlateGray.R, Microsoft.Xna.Framework.Color.DarkSlateGray.G, Microsoft.Xna.Framework.Color.DarkSlateGray.B, (byte)5);
                        }
                        if (state == 2)
                        {
                            player4.color = Microsoft.Xna.Framework.Color.White;
                        }
                        if(state == 0)
                        {
                            player4.texture = General.scenecontentmanager.balldied;
                            player4.color = Microsoft.Xna.Framework.Color.White;
                            player4.sortinglayer = 0.2f;
                        }
                            player4.state = state;
                        }
                    }
                    break;
                case 13:
                 GetTextById(3).active = true;
                if (General.scenecontentmanager.countdownbeforehunt != null)
                {
                    SoundEffectInstance countdownbeforehuntinstance = General.scenecontentmanager.countdownbeforehunt.CreateInstance();
                    _ = PlaySound(countdownbeforehuntinstance, 36, 4);
                }
                    me.matchstarted = true;
                    break;
                case 14:
                ToScene(2);
                _ = MovementPacketsPlayer();
                _ = KeepAlivePlayer();
                byte idthis6 = (byte)stream.ReadByte();
                    bool data2 = StreamReader.ReadBool(stream);
                me.id = idthis6;
                me.matchstarted = data2;
                if (me.matchstarted)
                {
                    me.visitor = true;
                }
                else
                {
                    me.texture = General.scenecontentmanager.ball;
                    me.haveplayer = true;
                }
                    break;
                case 15:
                    StopSoundsById(4);
                sourcetitle.Cancel();
                sourcetitle = new CancellationTokenSource();
                if (!me.haveplayer)
                    {
                    me.haveplayer = true;
                    }
                    else
                    {
                    me.texture = General.scenecontentmanager.ball;
                    me.color = Microsoft.Xna.Framework.Color.White;
                    me.sortinglayer = 0.3f;
                    me.state = 2;
                    me.roleid = 0;
                    me.rolesubid = 0;
                    me.position = Vector2.Zero;
                    me.oldposition = Vector2.Zero;
                    me.move = false;
                    me.cameraposition = null;
                    me.viewingcamera = false;
                    me.placingcamera = false;
                    me.doorposition = null;
                    me.doorcooldown = false;
                    }
                if (map.rooms != null)
                {
                    map.ClearRooms();
                }
                me.matchstarted = false;
                me.visitor = false;
                map.ClearCreatedObjects();
                    me.camera.position = Vector2.Zero;
                    GetButtonById(2).active = false;
                    GetButtonById(2).text.text = "Скрыться";
                    GetButtonById(5).active = false;
                GetButtonById(6).active = false;
                GetTextById(2).active = false;
                    GetTextById(3).active = false;
                    lock (playerslock)
                    {
                        players.Clear();
                    }
                    break;
                case 16:
                    byte colorid = (byte)stream.ReadByte();
                    byte symbolslength = (byte)stream.ReadByte();
                    string title = StreamReader.ReadString(stream, symbolslength);
                    if(title == "")
                    {
                        LeaveMatch(false);
                        break;
                    }
                    _ = PushTitleScene2(title, colorid);
                    break;
                case 17:
                    float time = (float)Math.Round(StreamReader.ReadInt(stream) / 60f, 1);
                    GetTextById(2).active = true;
                    GetTextById(2).text = $"Осталось времени: {time}м";
                    break;
                case 18:
                if (!bool.Parse(settings["sound"].ToString()!)) return;
                    byte soundid = (byte)stream.ReadByte();
                    switch (soundid)
                    {
                        case 0:
                        if (General.scenecontentmanager.kill != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.kill.CreateInstance();
                            _ = PlaySound(instance, 2, 0);
                        }
                            break;
                        case 1:
                        if (General.scenecontentmanager.losematch != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.losematch.CreateInstance();
                            _ = PlaySound(instance, 4, 1);
                        }
                            break;
                        case 2:
                        if (General.scenecontentmanager.winmatch != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.winmatch.CreateInstance();
                            _ = PlaySound(instance, 2, 2);
                        }
                            break;
                        case 3:
                        if (General.scenecontentmanager.spectatorendmatch != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.spectatorendmatch.CreateInstance();
                            _ = PlaySound(instance, 5, 3);
                        }
                        break;
                        case 5:
                        if (General.scenecontentmanager.closedoor != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.closedoor.CreateInstance();
                            _ = PlaySound(instance, 3, 5);
                        }
                        break;
                    case 6:
                        if (General.scenecontentmanager.opendoor != null)
                        {
                            SoundEffectInstance instance = General.scenecontentmanager.opendoor.CreateInstance();
                            _ = PlaySound(instance, 3, 6);
                        }
                        break;
                    }
                    break;
                case 19:
                    byte holidayid = (byte)stream.ReadByte();
                    switch (holidayid)
                    {
                        case 0:
                            map.DefaultMapTheme();
                            break;
                        case 1:
                            map.HalloweenMapTheme();
                            break;
                        case 2:
                            map.NewYearMapTheme();
                            break;
                    }
                    break;
                case 20:
                byte lengthsymbols = (byte)stream.ReadByte();
                    string reason = StreamReader.ReadString(stream, lengthsymbols);
                if (reason == "")
                {
                    LeaveMatch(false);
                    break;
                }
                KickedFromMatch(reason);
                    break;
                case 21:
                bool server = StreamReader.ReadBool(stream);
                if (server)
                {
                    PushPacket<Protocol.Client.KeepAlivePacket>(me.client, Protocol.Client.SendKeepAlivePacket(true));
                }
                else
                {
                    me.keepalived = true;
                }
                    break;
                case 22:
                byte roleid = (byte)stream.ReadByte();
                byte rolesubid = (byte)stream.ReadByte();
                byte playerid = (byte)stream.ReadByte();
                if (me.haveplayer)
                {
                    if (playerid == me.id)
                    {
                        if(roleid == 0)
                        {
                            GetButtonById(2).active = true;
                            GetTextById(3).color = Microsoft.Xna.Framework.Color.Lime;
                            me.move = true;
                            switch (rolesubid)
                            {
                                case 0:
                                    _ = PushTitleScene2("Матч начался, прячься!", 1);
                                    me.texture = General.scenecontentmanager.ball;
                                    GetTextById(3).text = "Роль: Мирный";
                                    break;
                                case 1:
                                    _ = PushTitleScene2("Матч начался, прячься и закрывай двери!", 1);
                                    me.texture = General.scenecontentmanager.ballmechanic;
                                    GetTextById(3).text = "Роль: Механик";
                                    map.InitRooms();
                                    break;
                            }
                        }
                        else
                        {
                            GetTextById(3).color = Microsoft.Xna.Framework.Color.Red;
                            timermurderer = 30f;
                            switch (rolesubid)
                            {
                                case 0:
                                    _ = PushTitleScene2("Ты выйдешь на охоту через 30 секунд", 1);
                                    me.texture = General.scenecontentmanager.ballmurderer;
                                    GetTextById(3).text = "Роль: Убийца";
                                    break;
                                case 1:
                                    _ = PushTitleScene2("Ты выйдешь на охоту через 30 секунд\nПоставь в любое место камеру с помощью ПКМ", 1);
                                    me.texture = General.scenecontentmanager.ballspy;
                                    GetTextById(3).text = "Роль: Шпион";
                                    me.placingcamera = true;
                                    break;
                            }
                        }
                        me.roleid = roleid;
                        me.rolesubid = rolesubid;
                    }
                    else
                    {
                        if (roleid == 0)
                        {
                            switch (rolesubid)
                            {
                                case 0:
                                     GetPlayerById(playerid).texture = General.scenecontentmanager.ball;
                                    break;
                                case 1:
                                    GetPlayerById(playerid).texture = General.scenecontentmanager.ballmechanic;
                                    break;
                            }
                        }
                        else
                        {
                            switch (rolesubid)
                            {
                                case 0:
                                    GetPlayerById(playerid).texture = General.scenecontentmanager.ballmurderer;
                                    break;
                                case 1:
                                    GetPlayerById(playerid).texture = General.scenecontentmanager.ballspy;
                                    break;
                            }
                        }
                        GetPlayerById(playerid).roleid = roleid;
                        GetPlayerById(playerid).rolesubid = rolesubid;
                    }
                }
                else
                {
                    if (roleid == 0)
                    {
                        switch (rolesubid)
                        {
                            case 0:
                                GetPlayerById(playerid).texture = General.scenecontentmanager.ball;
                                break;
                            case 1:
                                GetPlayerById(playerid).texture = General.scenecontentmanager.ballmechanic;
                                break;
                        }
                    }
                    else
                    {
                        switch (rolesubid)
                        {
                            case 0:
                                GetPlayerById(playerid).texture = General.scenecontentmanager.ballmurderer;
                                break;
                            case 1:
                                GetPlayerById(playerid).texture = General.scenecontentmanager.ballspy;
                                break;
                        }
                    }
                    GetPlayerById(playerid).roleid = roleid;
                    GetPlayerById(playerid).rolesubid = rolesubid;
                }
                    break;
            case 24:
                float objectx = StreamReader.ReadFloat(stream);
                float objecty = StreamReader.ReadFloat(stream);
                byte objectid = (byte)stream.ReadByte();
                byte objecttype = (byte)stream.ReadByte();
                map.AddCreatedObject(objectx, objecty, objectid, objecttype);
                break;
            case 25:
                byte objectid2 = (byte)stream.ReadByte();
                map.RemoveCreatedObjectById(objectid2);
                break;
            case 29:
                me.doorcooldown = false;
                break;
            default:
                LeaveMatch(false);
                break;
        }
    }
    async Task PushTitleScene2(string text, byte color)
    {
        sourcetitle.Cancel();
        sourcetitle = new CancellationTokenSource();
        GetTextById(1).text = text;
            GetTextById(1).active = true;
            if (color == 0)
            {
                GetTextById(1).color = Microsoft.Xna.Framework.Color.Red;
            }
            if (color == 1)
            {
                GetTextById(1).color = Microsoft.Xna.Framework.Color.Black;
            }
            if (color == 2)
            {
                GetTextById(1).color = Microsoft.Xna.Framework.Color.Green;
            }
            await Task.Delay(3000, sourcetitle.Token);
            GetTextById(1).active = false;
            GetTextById(1).text = "";
            GetTextById(1).color = Microsoft.Xna.Framework.Color.Black;
    }
    public async Task PushTitleScene1(string text)
    {
            GetTextById(2).text = text;
            GetTextById(2).active = true;
            await Task.Delay(3000, source.Token);
            GetTextById(2).active = false;
            GetTextById(2).text = "";
    }
    void CreateMatch()
    {
        if (General.server == null)
        {
            try
            {
                General.server = new Server();
            }
            catch(Exception e)
            {
                _ = PushTitleScene1(e.Message);
                General.server = null!;
            }
        }
    }
    void KickedFromMatch(string reason)
    {
        LeaveMatch(true);
        _ = PushTitleScene1(reason);
    }
    void LeaveMatch(bool kicked)
    {
        if (!kicked)
        {
            PushPacket<Protocol.Client.LeaveServerPacket>(me.client, Protocol.Client.SendLeaveServerPacket());
        }
        if (me.client.Connected)
            me.client.Close();
        lock (playerslock)
        {
            players.Clear();
        }
            if (General.server != null)
            {
            Server.createdobjectslock = null!;
            Server.createdobjects = null!;
            General.server.ShutdownServer();
            General.server = null!;
            }
        if (scene != 1)
        {
            StopAllSounds();
            ToScene(1);
            map.ClearObjects();
            if (map.rooms != null)
            {
                map.ClearRooms();
            }
        }
        else
        {
            source.Cancel();
            source = new CancellationTokenSource();
        }
        me = null!;
    }
    public void JoinMatch(string ip)
    {
        TcpClient client = new TcpClient();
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
            _ = PushTitleScene1(e.Message);
            return;
        }
        me = new PlayerMe();
        me.client = client;
        _ = Task.Run(PacketManager);
        PushPacket<Protocol.Client.JoinServerPacket>(me.client, Protocol.Client.SendJoinServerPacket(General.version));
    }
    void ToScene(byte scenenumber)
    {
        loading = true;
        source.Cancel();
        source = new CancellationTokenSource();
        sourcetitle.Cancel();
        sourcetitle = new CancellationTokenSource();
        selectedbutton = null!;
        lock (uilock)
        {
            buttons.Clear();
            texts.Clear();
            inputfield = null!;
        }
        switch (scenenumber)
        {
            case 1:
                if (General.scenecontentmanager.LoadContentScene1())
                {
                    error = true;
                    return;
                }
                lock (uilock)
                {
                    texts.Add(new Text { text = "IP-адрес сервера", position = new Vector2(0f, -150f), size = new Vector2(3f, 3f), id = 1, color = Microsoft.Xna.Framework.Color.White });
                    texts.Add(new Text { position = new Vector2(0f, -250f), size = new Vector2(3f, 3f), id = 2, color = Microsoft.Xna.Framework.Color.Red });
                    buttons.Add(new Button { text = new TextButton { text = "Создать сервер" }, id = 1, position = new Vector2(0f, 400f), size = new Vector2(40f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Зайти на сервер" }, id = 2, position = new Vector2(0f, 150f), size = new Vector2(40f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Выйти из игры" }, id = 3, position = new Vector2(650f, 420f), size = new Vector2(45f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Настройки" }, id = 4, position = new Vector2(-650f, 420f), size = new Vector2(40f, 10f) });
                    inputfield = new InputField { size = new Vector2(3f, 3f), id = 1 };
                }
                GetTextById(2).active = false;
                GetTextById(2).fit = true;
                break;
            case 2:
                if (General.scenecontentmanager.LoadContentScene2(bool.Parse(settings["sound"].ToString()!)))
                {
                    error = true;
                    return;
                }
                map.InitObjects();
                lock (uilock)
                {
                    buttons.Add(new Button { text = new TextButton { text = "Выйти" }, id = 1, position = new Vector2(-750f, -450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Скрыться" }, id = 2, position = new Vector2(750f, 450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Убить" }, id = 3, position = new Vector2(750f, 450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Запустить матч" }, id = 4, position = new Vector2(0f, 200f), size = new Vector2(40f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Камера" }, id = 5, position = new Vector2(750f, 340f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Закрыть" }, id = 6, position = new Vector2(750f, 340f), size = new Vector2(30f, 10f) });
                    texts.Add(new Text { position = new Vector2(0f, -200f), size = new Vector2(3f, 3f), id = 1 });
                    texts.Add(new Text { rightorigin = true, position = new Vector2(870f, -490f), size = new Vector2(3f, 3f), id = 2 });
                    texts.Add(new Text { rightorigin = true, position = new Vector2(870f, -440f), size = new Vector2(3f, 3f), id = 3 });
                }
                GetButtonById(2).active = false;
                GetButtonById(3).active = false;
                GetButtonById(4).active = false;
                GetButtonById(5).active = false;
                GetButtonById(6).active = false;
                GetTextById(1).active = false;
                GetTextById(2).active = false;
                GetTextById(3).active = false;
                break;
            case 3:
                string indicatorfps = settings["indicatorfps"].ToString()!;
                string sound = settings["sound"].ToString()!;
                string fps = settings["fps"].ToString()!;
                lock (uilock)
                {
                    buttons.Add(new Button { text = new TextButton { text = $"Индикатор FPS: {indicatorfps}" }, id = 1, position = new Vector2(-680f, -440f), size = new Vector2(50f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = $"Звук: {sound}" }, id = 2, position = new Vector2(-680f, -340f), size = new Vector2(50f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = $"FPS: {fps}" }, id = 3, position = new Vector2(-680f, -240f), size = new Vector2(50f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Назад" }, id = 4, position = new Vector2(750f, 450f), size = new Vector2(30f, 10f) });
                }
                break;
        }
       scene = scenenumber;
        loading = false;
    }
    void Disguise()
    {
        me.state = me.state == 2 ? (byte)1 : (byte)2;
        bool boolmake = me.state == 2 ? false : true;
        if (boolmake)
        {
            me.color = new Microsoft.Xna.Framework.Color(Microsoft.Xna.Framework.Color.DarkSlateGray.R, Microsoft.Xna.Framework.Color.DarkSlateGray.G, Microsoft.Xna.Framework.Color.DarkSlateGray.B, (byte)5);
            GetButtonById(2).text.text = "Появиться";
            me.oldposition = me.position;
            PushPacket<Protocol.Client.TransformPositionPlayerPacket>(me.client, Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
        }
        else
        {
            me.color = Microsoft.Xna.Framework.Color.White;
            GetButtonById(2).text.text = "Скрыться";
        }
        PushPacket<Protocol.Client.SwitchDisguisePlayerPacket>(me.client, Protocol.Client.SendSwitchDisguisePlayerPacket(boolmake));
    }
    void Kill(Player player)
    {
        if(player != null)
        {
            me.position = player.position;
            me.oldposition = player.position;
            PushPacket<Protocol.Client.TransformPositionPlayerPacket>(me.client, Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, true));
            PushPacket<Protocol.Client.KillPlayerPacket>(me.client, Protocol.Client.SendKillPlayerPacket(player.id));
        }
    }
    Player GetTarget()
    {
        lock (playerslock)
        {
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].state == 1 || (players[i].state == 2 && GetDistance(players[i].position, me.position) <= 200))
                {
                    return players[i];
                }
            }
        }
        return null!;
    }
    Player GetPlayerById(byte id)
    {
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].id == id)
                {
                    return players[i];
                }
            }
        }
        return null!;
    }
    float GetDistance(Vector2 from, Vector2 to)
    {
        return (float)Math.Sqrt(Math.Pow(to.X - from.X, 2) + Math.Pow(to.Y - from.Y, 2));
    }
    Button GetButtonById(byte id)
    {
        lock (uilock)
        {
            for (int i = 0; i < buttons.Count; i++)
            {
                if (buttons[i].id == id)
                {
                    return buttons[i];
                }
            }
        }
        return null!;
    }
    Text GetTextById(byte id)
    {
        lock (uilock)
        {
            for (int i = 0; i < texts.Count; i++)
            {
                if (texts[i].id == id)
                {
                    return texts[i];
                }
            }
        }
        return null!;
    }
    protected override void LoadContent()
    {
        batch = new SpriteBatch(GraphicsDevice);
        General.scenecontentmanager = new SceneContentManager(Services);
        loading = true;
        if (General.scenecontentmanager.LoadContentScene0())
        {
            error = true;
            return;
        }
        loading = false;
        _ = LogoRun();
    }
    async Task LogoRun()
    {
        await Task.Delay(3000, source.Token);
        ToScene(1);
    }
    protected override void Update(GameTime gameTime)
    {
        if (loading) return;
        Matrix newmatrix = Matrix.Invert(GetUIMatrix());
        mouse.position = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), newmatrix);
        float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if (scene == 0)
        {
            if (logosize < 0.8f)
            {
                logosize += 0.3f * deltaTime;
            }
        }
        if (scene == 2)
        {
            if (me.haveplayer)
            {
                if (me.matchstarted)
                {
                    if(me.roleid == 1) 
                    {
                        if (!me.move)
                        {
                            if (timermurderer <= 0)
                            {
                                if (me.rolesubid == 1)
                                {
                                    me.placingcamera = false;
                                    me.camera.position = Vector2.Zero;
                                    if (me.cameraposition != null)
                                    {
                                        GetButtonById(5).active = true;
                                    }
                                }
                                me.move = true;
                                _ = PushTitleScene2("Ты вышел на охоту!", 1);
                            }
                            else
                            {
                                timermurderer -= deltaTime;
                            }
                        }
                    }
                }
            }
        }
        lock (playerslock)
        {
            for(int i = 0; i < players.Count; i++)
            {
                players[i].position = Vector2.Lerp(players[i].position, players[i].newposition, deltaTime * 6f);
                float normalized = MathHelper.WrapAngle(players[i].newrotation - players[i].rotation);
                players[i].rotation = MathHelper.Lerp(players[i].rotation, players[i].rotation + normalized, deltaTime * 6f);
            }
        }
        if (selectedbutton == null)
        {
            lock (uilock)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    if (!buttons[i].active) continue;
                    if (buttons[i].angle.IntersectsWith(mouse.angle))
                    {
                        buttons[i].color = Microsoft.Xna.Framework.Color.Gray;
                        selectedbutton = buttons[i];
                        break;
                    }
                }
            }
        }
        else
        {
            if (!selectedbutton.active)
            {
                selectedbutton.color = Microsoft.Xna.Framework.Color.White;
                selectedbutton = null!;
            }
            else
            {
                if (!selectedbutton.angle.IntersectsWith(mouse.angle))
                {
                    selectedbutton.color = Microsoft.Xna.Framework.Color.White;
                    selectedbutton = null!;
                }
            }
        }
        try
        {
            if(Mouse.GetState().RightButton == ButtonState.Released && state.RightButton == ButtonState.Pressed)
            {
                if(scene == 3)
                {
                    if (selectedbutton != null)
                    {
                        if (selectedbutton.id == 3)
                        {
                            int fps = int.Parse(settings["fps"].ToString()!);
                            fps = fps == -1 ? 30 : fps += 30;
                            GetButtonById(3).text.text = $"FPS: {fps}";
                            ChangeSetting("fps", fps);
                        }
                    }
                }
                if (scene == 2)
                {
                    if (me != null)
                    {
                        if (me.placingcamera)
                        {
                            me.cameraposition = me.camera.position;
                            PushPacket<Protocol.Client.PlaceCameraPacket>(me.client, Protocol.Client.SendPlaceCameraPacket(me.cameraposition.Value.X, me.cameraposition.Value.Y));
                            me.placingcamera = false;
                            me.camera.position = Vector2.Zero;
                        }
                    }
                }
            }
            if (Mouse.GetState().LeftButton == ButtonState.Released && state.LeftButton == ButtonState.Pressed)
            {
                if (selectedbutton != null)
                {
                    if (IsActive)
                    {
                        switch (scene)
                        {
                            case 1:
                                if (selectedbutton.id == 1)
                                {
                                    CreateMatch();
                                    return;
                                }
                                if (selectedbutton.id == 2)
                                {
                                    if (inputfield.text == "") return;
                                    string cashtext = inputfield.text;
                                    inputfield.text = "";
                                    JoinMatch(cashtext);
                                    return;
                                }
                                if (selectedbutton.id == 3)
                                {
                                    Environment.Exit(0);
                                    return;
                                }
                                if(selectedbutton.id == 4)
                                {
                                    ToScene(3);
                                    return;
                                }
                                break;
                            case 2:
                                if (selectedbutton.id == 1)
                                {
                                    LeaveMatch(false);
                                    return;
                                }
                                if (selectedbutton.id == 2)
                                {
                                    Disguise();
                                    return;
                                }
                                if (selectedbutton.id == 3)
                                {
                                    Kill(me!.target);
                                    return;
                                }
                                if (selectedbutton.id == 4)
                                {
                                    GetButtonById(4).active = false;
                                    General.server.StartMatch();
                                    return;
                                }
                                if (selectedbutton.id == 5)
                                {
                                    if (me!.viewingcamera)
                                    {
                                        me!.viewingcamera = false;
                                        me.camera.position = me.position;
                                        PushPacket<Protocol.Client.UseCameraPacket>(me.client, Protocol.Client.SendUseCameraPacket(false));
                                    }
                                    else
                                    {                                   
                                        me!.viewingcamera = true;
                                        me.rotation = 0f;
                                        me.oldrotation = 0f;
                                        PushPacket<Protocol.Client.TransformRotationPlayerPacket>(me.client, Protocol.Client.SendTransformRotationPlayerPacket(me.rotation, true));
                                        PushPacket<Protocol.Client.UseCameraPacket>(me.client, Protocol.Client.SendUseCameraPacket(true));
                                    }
                                    return;
                                }
                                if(selectedbutton.id == 6)
                                {
                                    me!.doorcooldown = true;
                                    GetButtonById(6).active = false;
                                    PushPacket<Protocol.Client.CloseDoorPacket>(me.client, Protocol.Client.SendCloseDoorPacket(me.doorposition!.Value.X, me.doorposition.Value.Y));
                                    return;
                                }
                                break;
                            case 3:
                                if(selectedbutton.id == 1)
                                {
                                    bool indicatorfps = !bool.Parse(settings["indicatorfps"].ToString()!);
                                    GetButtonById(1).text.text = $"Индикатор FPS: {indicatorfps}";
                                    ChangeSetting("indicatorfps", indicatorfps);
                                    return;
                                }
                                if (selectedbutton.id == 2)
                                {
                                    bool sound = !bool.Parse(settings["sound"].ToString()!);
                                    GetButtonById(2).text.text = $"Звук: {sound}";
                                    ChangeSetting("sound", sound);
                                    return;
                                }
                                if (selectedbutton.id == 3)
                                {
                                    int fps = int.Parse(settings["fps"].ToString()!) - 30;
                                    if(fps <= 1)
                                    {
                                        fps = -1;
                                    }
                                    GetButtonById(3).text.text = $"FPS: {fps}";
                                    ChangeSetting("fps", fps);
                                    return;
                                }
                                if (selectedbutton.id == 4)
                                {
                                    ToScene(1);
                                    return;
                                }
                                break;
                        }
                    }
                }
            }
        }
        finally
        {
            state = Mouse.GetState();
        }
        if (scene == 2)
        {
            if (General.server != null)
            {
                if (!General.server.matchstarted)
                {
                    if (General.server.authorizedplayers > 1)
                    {
                        GetButtonById(4).active = true;
                    }
                    else
                    {
                        GetButtonById(4).active = false;
                    }
                }
            }
            if (me.haveplayer && me.IsMurderer())
            {
                if (me.matchstarted && me.move)
                {
                    if (me.viewingcamera)
                    {
                        GetButtonById(3).active = false;
                    }
                    else
                    {
                        me.target = GetTarget();
                        if (me.target != null)
                        {
                            GetButtonById(3).active = true;
                        }
                        else
                        {
                            GetButtonById(3).active = false;
                        }
                    }
                }
                else
                {
                    GetButtonById(3).active = false;
                }
            }
            else
            {
                GetButtonById(3).active = false;
            }
            if (me.haveplayer)
            {
                if(me.state == 2 || me.state == 1)
                {
                    if (!me.IsMurderer() && me.rolesubid == 1)
                    {
                        if (map.rooms != null)
                        {
                            lock (map.lockrooms)
                            {
                                bool collided = false;
                                for (int i = 0; i < map.rooms.Count; i++)
                                {
                                    if (map.rooms[i].angle.IntersectsWith(me.angle))
                                    {
                                        me.doorposition = map.rooms[i].doorposition;
                                        collided = true;
                                        break;
                                    }
                                }
                                if (!collided)
                                {
                                    me.doorposition = null;
                                }
                            }
                        }
                        if (!me.doorcooldown)
                        {
                            if (me.doorposition != null)
                            {
                                GetButtonById(6).active = true;
                            }
                            else
                            {
                                GetButtonById(6).active = false;
                            }
                        }
                    }
                }
                if (me.state == 2)
                {
                    lock (map.lockobjects)
                    {
                        for(int i = 0; i < map.objects.Count; i++)
                        {
                            if (map.objects[i].collide)
                            {
                                if (map.objects[i].angle.IntersectsWith(me.angle))
                                {
                                    RectangleF leftrect = new RectangleF(map.objects[i].angle.Left, map.objects[i].angle.Top, 1, map.objects[i].angle.Height);
                                    RectangleF rightrect = new RectangleF(map.objects[i].angle.Right, map.objects[i].angle.Top, 1, map.objects[i].angle.Height);
                                    RectangleF bottomrect = new RectangleF(map.objects[i].angle.Left, map.objects[i].angle.Bottom, map.objects[i].angle.Width, 1);
                                    RectangleF toprect = new RectangleF(map.objects[i].angle.Left, map.objects[i].angle.Top, map.objects[i].angle.Width, 1);
                                    if (leftrect.IntersectsWith(me.angle))
                                    {
                                        me.position.X -= 300f * deltaTime;
                                    }
                                    if (rightrect.IntersectsWith(me.angle))
                                    {
                                        me.position.X += 300f * deltaTime;
                                    }
                                    if (toprect.IntersectsWith(me.angle))
                                    {
                                        me.position.Y -= 300f * deltaTime;
                                    }
                                    if (bottomrect.IntersectsWith(me.angle))
                                    {
                                        me.position.Y += 300f * deltaTime;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (me.haveplayer)
            {
                if (me.state != 0)
                {
                    if (!me.placingcamera && !me.viewingcamera)
                    {
                        me.camera.position = Vector2.Lerp(me.camera.position, me.position, deltaTime * 6f);
                    }
                    if (me.viewingcamera)
                    {
                        me.camera.position = new Vector2(me.cameraposition!.Value.X, me.cameraposition!.Value.Y);
                    }
                    if (me.matchstarted)
                    {
                        if (me.state != 1)
                        {
                            if (me.move)
                            {
                                if (!me.viewingcamera)
                                {
                                    if (Keyboard.GetState().IsKeyDown(Keys.Up))
                                    {
                                        me.position.Y -= 300f * deltaTime;
                                    }
                                    if (Keyboard.GetState().IsKeyDown(Keys.Down))
                                    {
                                        me.position.Y += 300f * deltaTime;
                                    }
                                    if (Keyboard.GetState().IsKeyDown(Keys.Left))
                                    {
                                        me.position.X -= 300f * deltaTime;
                                    }
                                    if (Keyboard.GetState().IsKeyDown(Keys.Right))
                                    {
                                        me.position.X += 300f * deltaTime;
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.Up))
                    {
                        me.camera.position.Y -= 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Down))
                    {
                        me.camera.position.Y += 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Left))
                    {
                        me.camera.position.X -= 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Right))
                    {
                        me.camera.position.X += 600f * deltaTime;
                    }
                }
            }
            else
            {
                if (me.visitor)
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.Up))
                    {
                        me.camera.position.Y -= 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Down))
                    {
                        me.camera.position.Y += 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Left))
                    {
                        me.camera.position.X -= 600f * deltaTime;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.Right))
                    {
                        me.camera.position.X += 600f * deltaTime;
                    }
                }
            }
            if (me.visitor) return;
            if (me.haveplayer)
            {
                if (me.state == 0) return;
                if (!me.placingcamera && !me.viewingcamera)
                {
                    Vector2 mousenew2 = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), Matrix.Invert(GetWorldMatrix(me.camera)));
                    float newx = mousenew2.X - me.position.X;
                    float newy = mousenew2.Y - me.position.Y;
                    me.rotation = (float)Math.Atan2(newy, newx);
                }
                if (me.placingcamera)
                {
                    if (screen.IntersectsWith(mouse.angle))
                    {
                        Vector2 mousenew3 = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), Matrix.Invert(GetUIMatrix()));
                        float newx2 = mousenew3.X - me.position.X;
                        float newy2 = mousenew3.Y - me.position.Y;
                        me.camera.position = new Vector2(newx2 * 10f, newy2 * 6f);
                    }

                }
            }
        }

    }
    protected override void Draw(GameTime gameTime)
    {
        if (error)
        {
            GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.DarkSlateGray);
            batch.Begin(transformMatrix: GetUIMatrix());
            batch.DrawString(General.scenecontentmanager.font, "Ошибка загрузки контента", Vector2.Zero, Microsoft.Xna.Framework.Color.Red, 0f, new Vector2(General.scenecontentmanager.font.MeasureString("Ошибка загрузки контента").X / 2, General.scenecontentmanager.font.MeasureString("Ошибка загрузки контента").Y / 2), 2f, SpriteEffects.None, 0f);
            batch.End();
            goto fpsindicate;
        }
        if (loading) return;
        GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.Black);
        if (scene == 2)
        {
            batch.Begin(SpriteSortMode.FrontToBack, transformMatrix: GetWorldMatrix(me.camera)); // Мир
            lock (map.lockobjects)
            {
                for (int i = 0; i < map.objects.Count; i++) // Объекты карты
                {
                    if (me.haveplayer) if (map.objects[i].id != 0 && me!.placingcamera) continue;
                    if (me.haveplayer) if (map.objects[i].id == 1 && me!.viewingcamera) continue;
                    if (me.camera.angle.IntersectsWith(map.objects[i].angle))
                    {
                        if (map.objects[i].texture != null)
                            batch.Draw(map.objects[i].texture, map.objects[i].position, null, Microsoft.Xna.Framework.Color.White, map.objects[i].rotation, new Vector2(map.objects[i].texture.Width / 2, map.objects[i].texture.Height / 2), map.objects[i].size, SpriteEffects.None, map.objects[i].sortinglayer);
                    }
                }
            }
            if (me.haveplayer) // Наш силуэт
            {
                if (!me.placingcamera)
                {
                   if(me.texture != null)
                        batch.Draw(me.texture, me.position, null, me.color, me.rotation, new Vector2(me.texture.Width / 2, me.texture.Height / 2), 1f, SpriteEffects.None, me.sortinglayer);
                }
            }
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++) // Чужие силуэты
                {
                    if (me!.camera.angle.IntersectsWith(players[i].angle))
                    {
                        if (me != null) if (me.placingcamera) continue;
                        if (players[i].texture != null)
                            batch.Draw(players[i].texture, players[i].position, null, players[i].color, players[i].rotation, new Vector2(players[i].texture.Width / 2, players[i].texture.Height / 2), 1f, SpriteEffects.None, players[i].sortinglayer);
                    }
                }
            }
            batch.End();
        }
        batch.Begin(transformMatrix: GetUIMatrix()); // Интерфейс
        lock (uilock)
        {
            switch (scene)
            {
                case 0:
                    if(General.scenecontentmanager.logo != null)
                       batch.Draw(General.scenecontentmanager.logo, Vector2.Zero, null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(General.scenecontentmanager.logo.Width / 2, General.scenecontentmanager.logo.Height / 2), logosize, SpriteEffects.None, 0f);
                    break;
                case 2:
                    if(me != null)
                    {
                        if (me.placingcamera)
                        {
                            batch.Draw(General.scenecontentmanager.camera, Vector2.Zero, null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(General.scenecontentmanager.camera.Width / 2, General.scenecontentmanager.camera.Height / 2), 1f, SpriteEffects.None, 0f);
                        }
                        if (me.viewingcamera)
                        {
                            batch.Draw(General.scenecontentmanager.square, new Vector2(-915f, 0f), null, Microsoft.Xna.Framework.Color.Black, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), new Vector2(9f, 108f), SpriteEffects.None, 0f);
                            batch.Draw(General.scenecontentmanager.square, new Vector2(915f, 0f), null, Microsoft.Xna.Framework.Color.Black, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), new Vector2(9f, 108f), SpriteEffects.None, 0f);
                            batch.Draw(General.scenecontentmanager.square, new Vector2(0f, 490f), null, Microsoft.Xna.Framework.Color.Black, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), new Vector2(192f, 10f), SpriteEffects.None, 0f);
                            batch.Draw(General.scenecontentmanager.square, new Vector2(0f, -515f), null, Microsoft.Xna.Framework.Color.Black, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), new Vector2(192f, 5f), SpriteEffects.None, 0f);
                        }
                    }
                    break;
            }
            for(int i = 0; i < buttons.Count; i++)
            {
                if (!buttons[i].active) continue;
                batch.Draw(General.scenecontentmanager.square, buttons[i].position, null, buttons[i].color, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), buttons[i].size, SpriteEffects.None, 1f);
                TextButton textbutton = buttons[i].text;
                if (textbutton != null)
                {
                    batch.DrawString(General.scenecontentmanager.font, textbutton.text, buttons[i].position, textbutton.color, 0f, new Vector2(General.scenecontentmanager.font.MeasureString(textbutton.text).X / 2, General.scenecontentmanager.font.MeasureString(textbutton.text).Y / 2), 3f, SpriteEffects.None, 0f);
                }
            }
            for(int i = 0; i < texts.Count; i++)
            {
                if (!texts[i].active) continue;
                if (texts[i].text == "") continue;
                if (texts[i].fit)
                {
                    Vector2 scaletext = General.scenecontentmanager.font.MeasureString(texts[i].text);
                    float targetscalex = texts[i].size.X;
                    if (scaletext.X > 600)
                    {
                        targetscalex = 1800f / scaletext.X;
                    }
                     batch.DrawString(General.scenecontentmanager.font, texts[i].text, texts[i].position, texts[i].color, 0f, new Vector2(scaletext.X / 2, scaletext.Y / 2), new Vector2(targetscalex, texts[i].size.Y), SpriteEffects.None, 0f);
                }
                else
                {
                    if (texts[i].rightorigin)
                    {
                        batch.DrawString(General.scenecontentmanager.font, texts[i].text, texts[i].position, texts[i].color, 0f, new Vector2(General.scenecontentmanager.font.MeasureString(texts[i].text).X, 0f), texts[i].size, SpriteEffects.None, 0f);
                    }
                    else
                    {
                        batch.DrawString(General.scenecontentmanager.font, texts[i].text, texts[i].position, texts[i].color, 0f, new Vector2(General.scenecontentmanager.font.MeasureString(texts[i].text).X / 2, General.scenecontentmanager.font.MeasureString(texts[i].text).Y / 2), texts[i].size, SpriteEffects.None, 0f);
                    }
                }
            }

            if (inputfield != null)
            {
                if (inputfield.active)
                {
                        batch.Draw(General.scenecontentmanager.square, inputfield.position, null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(General.scenecontentmanager.square.Width / 2, General.scenecontentmanager.square.Height / 2), new Vector2(inputfield.size.X * 30, inputfield.size.Y * 5), SpriteEffects.None, 1f);
                        if (inputfield.text != "")
                        {
                            Vector2 scaletext = General.scenecontentmanager.font.MeasureString(inputfield.text);
                            float targetscalex = inputfield.size.X;
                            if (scaletext.X > 300)
                            {
                                targetscalex = 900f / scaletext.X;
                            }
                            batch.DrawString(General.scenecontentmanager.font, inputfield.text, inputfield.position, Microsoft.Xna.Framework.Color.Black, 0f, new Vector2(scaletext.X / 2, scaletext.Y / 2), new Vector2(targetscalex, inputfield.size.Y), SpriteEffects.None, 0f);
                        }
                }
            }
        }
        batch.End();
    fpsindicate:
        if (bool.Parse(settings["indicatorfps"].ToString()!))
        {
            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (seconds < 1f)
            {
                fps++;
                seconds += deltaTime;
            }
            else
            {
                savedfps = Math.Clamp(fps, 0, int.Parse(settings["fps"].ToString()!) == -1 ? int.MaxValue : int.Parse(settings["fps"].ToString()!));
                fps = 0;
                seconds = 0f;
            }
            batch.Begin(transformMatrix: GetUIMatrix());
            batch.DrawString(General.scenecontentmanager.font, $"{savedfps}", new Vector2(-950f, -530f), Microsoft.Xna.Framework.Color.DarkViolet, 0f, Vector2.Zero, 2f, SpriteEffects.None, 0f);
            batch.End();
        }
    }
    void LoadSettings()
    {
        string userspath = Platform.Global.GetUserPath();
        string folderpath = Platform.Global.GetFolderPath();
        string settingspath = Platform.Global.GetSettingsPath();
        if (!Directory.Exists(folderpath))
        {
            Directory.CreateDirectory(folderpath);
            File.WriteAllText(settingspath, "indicatorfps=False\nsound=True\nfps=60");
        }
        string[][] content = File.ReadAllText(settingspath).Split('\n').Select(item => item.Split('=')).ToArray();
        settings = content.ToDictionary(item => item[0].Trim(), item => int.TryParse(item[1], out int intik) ? (object)intik : bool.Parse(item[1]));
    }
    void ChangeSetting(string setting, object value)
    {
        if (value is int fps)
        {
            if(setting == "fps")
            {
                if(fps == -1)
                {
                    IsFixedTimeStep = false;
                }
                else
                {
                    IsFixedTimeStep = true;
                    TargetElapsedTime = TimeSpan.FromSeconds(1f / fps);
                }
            }
        }
        settings[setting] = value;
        string content = "";
        int index = 0;
        foreach(var item in settings)
        {
            if(index == settings.Count - 1)
            {
                content += $"{item.Key}={item.Value}";
            }
            else
            {
                content += $"{item.Key}={item.Value}\n";
            }
            index++;
        }
        string userspath = Platform.Global.GetUserPath();
        string folderpath = Platform.Global.GetFolderPath();
        string settingspath = Platform.Global.GetSettingsPath();
        File.WriteAllText(settingspath, content);
    }
    Matrix GetUIMatrix()
    {
        return Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
    Matrix GetWorldMatrix(Camera camera)
    {
        return Matrix.CreateTranslation(new Vector3(-camera.position.X, -camera.position.Y, 0f)) * Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
    unsafe void PushPacket<T>(TcpClient client, T t) where T : unmanaged
    {
        ReadOnlySpan<byte> packet = new ReadOnlySpan<byte>(&t, sizeof(T));
        if (client.Connected)
            client.GetStream().Write(packet);
    }
}