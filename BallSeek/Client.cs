using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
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
    }
    class Empty
    {
        public Vector2 position;
        public RectangleF angle
        {
            get
            {
                return new RectangleF(position.X - (1f / 2), position.Y - (1f / 2), 1f, 1f);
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
                return new RectangleF(position.X - (1920f / 2f), position.Y - (1080f / 2f), 1920f, 1080f);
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
    TcpClient client = null!;
    bool matchstarted;
    List<Player> players = [];
    PlayerMe me = null!;
    byte myid;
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
    int asyncid;
    int asyncid2;
    int asyncid3;
    bool visitor;
    Camera camera = null!;
    readonly Map map = new Map();
    List<Sound> instancesounds = [];
    readonly object instancesoundslock = new object();
    readonly object uilock = new object();
    readonly object playerslock = new object();
    float keepalivetimer = 10f;
    bool pushedkeepalive;
    bool keepalived;
    bool pressedctrl;
    bool pressedv;
    Dictionary<string, bool> settings = [];
    bool error;

    public GameClient()
    {
        General.gameclient = this;
        devicemanager = new GraphicsDeviceManager(this);
        IsMouseVisible = true;
        Window.Title = "BallSeek 1.1";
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
            if(pressedctrl && pressedv && scene == 1)
            {
                if (inputfield != null)
                {
                    string text = Paste();
                    if (text != null)
                    {
                        string allowedchars = "qwertyuiopasdfghjklzxcvbnm1234567890.:-";
                        for(int i = 0; i < text.Length; i++)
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
                    if (inputfield.text.Trim() == "") return;
                    Task.Run(() => JoinMatch(inputfield.text));
                    return;
                }
                string allowedchars = "qwertyuiopasdfghjklzxcvbnm1234567890.:-";
                if (allowedchars.Contains(s.Character))
                {
                    inputfield.text += s.Character;
                }
            }
        };
        LoadSettings();
        devicemanager.HardwareModeSwitch = false;
        devicemanager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width / 2;
        devicemanager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height / 2;
        devicemanager.ApplyChanges();
    }
    [DllImport("user32.dll", SetLastError = true)]
    static extern bool OpenClipboard(IntPtr hWndNewOwner);

    [DllImport("user32.dll", SetLastError = true)]
    static extern IntPtr GetClipboardData(uint uFormat);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern IntPtr GlobalLock(IntPtr hMem);

    [DllImport("kernel32.dll", SetLastError = true)]
    static extern bool GlobalUnlock(IntPtr handle);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool CloseClipboard();
    async Task PlaySound(SoundEffectInstance instance, byte seconds, byte id)
    {
        try
        {
            Sound createdsound = new Sound { id = id, instance = instance };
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
        catch
        {
            return;
        }
    }
    void StopSoundsById(byte id)
    {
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
    string Paste()
    {
        if (!OpenClipboard(IntPtr.Zero))
        {
            return null!;
        }
        try
        {
            IntPtr address = GetClipboardData(13);
            IntPtr lockedaddress = GlobalLock(address);
            if(lockedaddress == IntPtr.Zero)
            {
                return null!;
            }
            try
            {
                return Marshal.PtrToStringUni(lockedaddress)!;
            }
            finally
            {
                GlobalUnlock(address);
            }
        }
        finally
        {
            CloseClipboard();
        }
    }
    async Task MovementPacketsPlayer()
    {
        while (scene == 2)
        {
            if(me != null)
            {
                if(me.roleid == 1)
                {
                    if (matchstarted)
                    {
                        if (me.move)
                        {
                            if (me.oldposition != me.position)
                            {
                                if (client.Connected)
                                    client.GetStream().Write(Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
                                me.oldposition = me.position;
                            }
                        }
                    }
                    if (me.oldrotation != me.rotation)
                    {
                        if (client.Connected)
                            client.GetStream().Write(Protocol.Client.SendTransformRotationPlayerPacket(me.rotation));
                        me.oldrotation = me.rotation;
                    }
                }
                else
                {
                    if (!visitor && me.state != 0)
                    {
                        if (matchstarted)
                        {
                            if (me.state == 2)
                            {
                                if (me.oldposition != me.position)
                                {
                                    if (client.Connected)
                                        client.GetStream().Write(Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
                                    me.oldposition = me.position;
                                }
                            }
                        }
                        if (me.oldrotation != me.rotation)
                        {
                            if (client.Connected)
                                client.GetStream().Write(Protocol.Client.SendTransformRotationPlayerPacket(me.rotation));
                            me.oldrotation = me.rotation;
                        }
                    }
                }
            }
            await Task.Delay(50);
        }
    }
    void PacketManager()
    {
            NetworkStream stream = client.GetStream();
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
                if(me != null)
                {
                    if(myid == idthis22)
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
                case 9:
                    float rotation = StreamReader.ReadFloat(stream);
                    byte idthis2 = (byte)stream.ReadByte();
                    if (me != null)
                    {
                        if (idthis2 == myid)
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
                    float rotation2 = StreamReader.ReadFloat(stream);
                    byte stateid = (byte)stream.ReadByte();
                    byte idthis4 = (byte)stream.ReadByte();
                    Player newplayer = new Player();
                    newplayer.position = new Vector2(x2, y2);
                    newplayer.newposition = new Vector2(x2, y2);
                    newplayer.rotation = rotation2;
                    newplayer.newrotation = rotation2;
                    newplayer.id = idthis4;
                    newplayer.state = stateid;
                    lock (playerslock)
                    {
                        players.Add(newplayer);
                    }
                    break;
                case 12:
                    byte state = (byte)stream.ReadByte();
                    byte idthis5 = (byte)stream.ReadByte();
                    if (me != null)
                    {
                        if (idthis5 == myid)
                        {
                            me.state = state;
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
                case 13:
                 GetTextById(3).active = true;
                if (General.scenecontentmanager.countdownbeforehunt != null)
                {
                    SoundEffectInstance countdownbeforehuntinstance = General.scenecontentmanager.countdownbeforehunt.CreateInstance();
                    _ = PlaySound(countdownbeforehuntinstance, 36, 4);
                }
                    matchstarted = true;
                    break;
                case 14:
                    byte idthis6 = (byte)stream.ReadByte();
                    bool data2 = StreamReader.ReadBool(stream);
                myid = idthis6;
                matchstarted = data2;
                if (matchstarted)
                {
                    visitor = true;
                }
                else
                {
                    me = new PlayerMe();
                }
                    break;
                case 15:
                    StopSoundsById(4);
                    if (me == null)
                    {
                        me = new PlayerMe();
                    }
                    else
                    {
                    me.state = 2;
                    me.roleid = 0;
                    me.rolesubid = 0;
                    me.position = Vector2.Zero;
                    me.oldposition = Vector2.Zero;
                    me.move = false;
                    }
                    camera.position = Vector2.Zero;
                    visitor = false;
                    matchstarted = false;
                    asyncid++;
                    GetButtonById(2).active = false;
                    GetButtonById(2).text.text = "Скрыться";
                    GetTextById(2).active = false;
                    GetTextById(3).active = false;
                    lock (playerslock)
                    {
                        players.Clear();
                    }
                    break;
                case 16:
                    byte colorid = (byte)stream.ReadByte();
                    string title = StreamReader.ReadString(stream);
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
                            SoundEffectInstance instance2 = General.scenecontentmanager.losematch.CreateInstance();
                            _ = PlaySound(instance2, 4, 1);
                        }
                            break;
                        case 2:
                        if (General.scenecontentmanager.winmatch != null)
                        {
                            SoundEffectInstance instance3 = General.scenecontentmanager.winmatch.CreateInstance();
                            _ = PlaySound(instance3, 2, 2);
                        }
                            break;
                        case 3:
                        if (General.scenecontentmanager.spectatorendmatch != null)
                        {
                            SoundEffectInstance instance4 = General.scenecontentmanager.spectatorendmatch.CreateInstance();
                            _ = PlaySound(instance4, 5, 3);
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
                    string reason = StreamReader.ReadString(stream);
                    KickedFromMatch(reason);
                    break;
                case 21:
                    keepalived = true;
                    break;
                case 22:
                byte roleid = (byte)stream.ReadByte();
                byte rolesubid = (byte)stream.ReadByte();
                byte playerid = (byte)stream.ReadByte();
                if (me != null)
                {
                    if (playerid == myid)
                    {
                        if(roleid == 0)
                        {
                            GetButtonById(2).active = true;
                            GetTextById(3).color = Microsoft.Xna.Framework.Color.Lime;
                            me.move = true;
                            _ = PushTitleScene2("Матч начался, прячься!", 1);
                            switch (rolesubid)
                            {
                                case 0:
                                    GetTextById(3).text = "Роль: Мирный";
                                    break;
                                case 1:
                                    GetTextById(3).text = "Роль: Механик";
                                    break;
                            }
                        }
                        else
                        {
                            GetTextById(3).color = Microsoft.Xna.Framework.Color.Red;
                            Task.Run(AllowingMove);
                            _ = PushTitleScene2("Ты выйдешь на охоту через 30 секунд", 1);
                            switch (rolesubid)
                            {
                                case 0:
                                    GetTextById(3).text = "Роль: Убийца";
                                    break;
                                case 1:
                                    GetTextById(3).text = "Роль: Наблюдатель";
                                    break;
                            }
                        }
                        me.roleid = roleid;
                        me.rolesubid = rolesubid;
                    }
                    else
                    {
                        GetPlayerById(playerid).roleid = roleid;
                        GetPlayerById(playerid).rolesubid = rolesubid;
                    }
                }
                else
                {
                    GetPlayerById(playerid).roleid = roleid;
                    GetPlayerById(playerid).rolesubid = rolesubid;
                }
                    break;
            }
    }
    async Task AllowingMove()
    {
        try
        {
            asyncid++;
            int thisid = asyncid;
            await Task.Delay(30000);
            if (thisid != asyncid)
            {
                return;
            }
            me.move = true;
            _ = PushTitleScene2("Ты вышел на охоту!", 1);
        }
        catch
        {
            return;
        }
    }
    async Task PushTitleScene2(string text, byte color)
    {
        try
        {
            asyncid2++;
            int thisid = asyncid2;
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
            await Task.Delay(3000);
            if (thisid != asyncid2)
            {
                return;
            }
            GetTextById(1).active = false;
            GetTextById(1).text = "";
            GetTextById(1).color = Microsoft.Xna.Framework.Color.Black;
        }
        catch
        {
            return;
        }
    }
    public async Task PushTitleScene1(string text)
    {
        try
        {
            asyncid3++;
            int thisid = asyncid3;
            GetTextById(2).text = text;
            GetTextById(2).active = true;
            await Task.Delay(3000);
            if (thisid != asyncid3)
            {
                return;
            }
            GetTextById(2).active = false;
            GetTextById(2).text = "";
        }
        catch
        {
            return;
        }
    }
    void CreateMatch()
    {
        if (General.gamestatus == General.GameStatus.joiningmatch) return;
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
        if (General.gamestatus == General.GameStatus.leavingmatch) return;
        General.gamestatus = General.GameStatus.leavingmatch;
        if (!kicked)
        {
            if (client.Connected)
                client.GetStream().Write(Protocol.Client.LeaveServerPacket());
        }
        matchstarted = false;
        visitor = false;
        if (client.Connected)
            client.Close();
        client = null!;
        me = null!;
        myid = 0;
        camera = null!;
        keepalivetimer = 10f;
        keepalived = false;
        pushedkeepalive = false;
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
            if (General.server != null)
            {
                lock (General.server.playerslock)
                {
                for(int i = 0; i < General.server.players.Count; i++)
                {
                    Server.Player player = General.server.players[i];
                    if (player.playerinfo != null)
                    {
                        General.server.KickPlayer(General.server.players[i], "Создатель вышел из сервера", false);
                    }
                }
                }
                General.server.asyncid2++;
                General.server.serverlistener.Dispose();
                General.server = null!;
            }
        
        StopAllSounds();
        ToScene(1);
        General.gamestatus = General.GameStatus.done;
    }
    public void JoinMatch(string ip)
    {
        if (General.gamestatus == General.GameStatus.joiningmatch) return;
        General.gamestatus = General.GameStatus.joiningmatch;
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
            inputfield.text = "";
            _ = PushTitleScene1(e.Message);
            General.gamestatus = General.GameStatus.done;
            return;
        }
        this.client = client;
        ToScene(2);
        Task.Run(PacketManager);
        Task.Run(MovementPacketsPlayer);
        if (client.Connected)
            client.GetStream().Write(Protocol.Client.JoinServerPacket(General.version));
        General.gamestatus = General.GameStatus.done;
    }
    void ToScene(byte scenenumber)
    {
        if (General.gamestatus == General.GameStatus.loadingscene) return;
        General.gamestatus = General.GameStatus.loadingscene;
        asyncid3++;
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
                if (General.scenecontentmanager.LoadContentScene2())
                {
                    error = true;
                    return;
                }
                camera = new Camera();
                map.DefaultMapTheme();
                lock (uilock)
                {
                    buttons.Add(new Button { text = new TextButton { text = "Выйти" }, id = 1, position = new Vector2(-750f, -450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Скрыться" }, id = 2, position = new Vector2(750f, 450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Убить" }, id = 3, position = new Vector2(750f, 450f), size = new Vector2(30f, 10f) });
                    buttons.Add(new Button { text = new TextButton { text = "Запустить матч" }, id = 4, position = new Vector2(0f, 200f), size = new Vector2(40f, 10f) });
                    texts.Add(new Text { position = new Vector2(0f, -200f), size = new Vector2(3f, 3f), id = 1 });
                    texts.Add(new Text { position = new Vector2(600f, -450f), size = new Vector2(3f, 3f), id = 2 });
                    texts.Add(new Text { position = new Vector2(600f, -400f), size = new Vector2(3f, 3f), id = 3 });
                }
                GetButtonById(2).active = false;
                GetButtonById(3).active = false;
                GetButtonById(4).active = false;
                GetTextById(1).active = false;
                GetTextById(2).active = false;
                GetTextById(3).active = false;
                break;
        }
        scene = scenenumber;
        General.gamestatus = General.GameStatus.done;
    }
    void Disguise()
    {
        me.state = me.state == 2 ? (byte)1 : (byte)2;
        bool boolmake = me.state == 2 ? false : true;
        if (boolmake)
        {
            GetButtonById(2).text.text = "Появиться";
            me.oldposition = me.position;
            if (client.Connected)
               client.GetStream().Write(Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, false));
        }
        else
        {
            GetButtonById(2).text.text = "Скрыться";
        }
        if (client.Connected)
            client.GetStream().Write(Protocol.Client.SwitchDisguisePlayerPacket(boolmake));
    }
    void Kill(Player player)
    {
        if(player != null)
        {
            me.position = player.position;
            me.oldposition = player.position;
            if (client.Connected)
            {
                client.GetStream().Write(Protocol.Client.SendTransformPositionPlayerPacket(me.position.X, me.position.Y, true));
                client.GetStream().Write(Protocol.Client.KillPlayerPacket(player.id));
            }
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
        if (General.scenecontentmanager.LoadContentScene0())
        {
            General.gamestatus = General.GameStatus.loadingscene;
            error = true;
            return;
        }
        Task.Run(LogoRun);
    }
    async Task LogoRun()
    {
        try
        {
            await Task.Delay(3000);
            ToScene(1);
        }
        catch
        {
            return;
        }
    }
    protected override void Update(GameTime gameTime)
    {
        if (General.gamestatus == General.GameStatus.loadingscene) return;
        Matrix newmatrix = Matrix.Invert(GetUIMatrix());
        mouse.position = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), newmatrix);
        if(scene == 0)
        {
            if (logosize < 0.8f)
            {
                logosize += 0.005f;
            }
        }
        float amount = (float)gameTime.ElapsedGameTime.TotalSeconds;
        if(client != null)
        {
            if (pushedkeepalive)
            {
                if (keepalivetimer <= 0f)
                {
                    if (keepalived)
                    {
                        pushedkeepalive = false;
                        keepalived = false;
                    }
                    else
                    {
                        KickedFromMatch("Превышено время ожидания");
                    }
                }
                else
                {
                    keepalivetimer -= amount;
                }
            }
            else
            {
                keepalivetimer = 10f;
                if (client.Connected)
                    client.GetStream().Write(Protocol.Client.SendKeepAlivePacket());
                pushedkeepalive = true;
            }
        }
        lock (playerslock)
        {
            for(int i = 0; i < players.Count; i++)
            {
                players[i].position = Vector2.Lerp(players[i].position, players[i].newposition, amount * 6f);
                float normalized = MathHelper.WrapAngle(players[i].newrotation - players[i].rotation);
                players[i].rotation = MathHelper.Lerp(players[i].rotation, players[i].rotation + normalized, amount * 6f);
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
            if (Mouse.GetState().LeftButton == ButtonState.Released && state.LeftButton == ButtonState.Pressed)
            {
                if (selectedbutton != null)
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
                                if (inputfield.text.Trim() == "") return;
                                Task.Run(() => JoinMatch(inputfield.text.Trim()));
                                return;
                            }
                            if (selectedbutton.id == 3)
                            {
                                Environment.Exit(0);
                                return;
                            }
                            break;
                        case 2:
                            if (selectedbutton.id == 1)
                            {
                                Task.Run(() => LeaveMatch(false));
                                return;
                            }
                            if (selectedbutton.id == 2)
                            {
                                Disguise();
                                return;
                            }
                            if (selectedbutton.id == 3)
                            {
                                Kill(me.target);
                                return;
                            }
                            if (selectedbutton.id == 4)
                            {
                                GetButtonById(4).active = false;
                                General.server.StartMatch();
                                return;
                            }
                            break;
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
                    if (General.server.GetPlayersAuthorized() > 1)
                    {
                        GetButtonById(4).active = true;
                    }
                    else
                    {
                        GetButtonById(4).active = false;
                    }
                }
            }
            if (me != null && me.IsMurderer())
            {
                if (matchstarted && me.move)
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
                else
                {
                    GetButtonById(3).active = false;
                }
            }
            else
            {
                GetButtonById(3).active = false;
            }
            if (me != null)
            {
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
                                        me.position.X -= 6f;
                                    }
                                    if (rightrect.IntersectsWith(me.angle))
                                    {
                                        me.position.X += 6f;
                                    }
                                    if (toprect.IntersectsWith(me.angle))
                                    {
                                        me.position.Y -= 6f;
                                    }
                                    if (bottomrect.IntersectsWith(me.angle))
                                    {
                                        me.position.Y += 6f;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            if (me != null)
            {
                if (me.state != 0)
                {
                    camera.position = Vector2.Lerp(camera.position, me.position, amount * 6f);
                    if (matchstarted)
                    {
                        if (me.state != 1)
                        {
                            if (me.move)
                            {
                                if (Keyboard.GetState().IsKeyDown(Keys.W))
                                {
                                    me.position.Y -= 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.S))
                                {
                                    me.position.Y += 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.A))
                                {
                                    me.position.X -= 6f;
                                }
                                if (Keyboard.GetState().IsKeyDown(Keys.D))
                                {
                                    me.position.X += 6f;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.W))
                    {
                        camera.position.Y -= 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.S))
                    {
                        camera.position.Y += 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.A))
                    {
                        camera.position.X -= 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.D))
                    {
                        camera.position.X += 12f;
                    }
                }
            }
            else
            {
                if (visitor)
                {
                    if (Keyboard.GetState().IsKeyDown(Keys.W))
                    {
                        camera.position.Y -= 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.S))
                    {
                        camera.position.Y += 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.A))
                    {
                        camera.position.X -= 12f;
                    }
                    if (Keyboard.GetState().IsKeyDown(Keys.D))
                    {
                        camera.position.X += 12f;
                    }
                }
            }
            if (visitor) return;
            if (me != null) if (me.state == 0) return;
            Matrix newmatrix2 = Matrix.Invert(GetWorldMatrix());
            Vector2 mousenew2 = Vector2.Transform(new Vector2(Mouse.GetState().X, Mouse.GetState().Y), newmatrix2);
            if (me != null)
            {
                float newx = mousenew2.X - me.position.X;
                float newy = mousenew2.Y - me.position.Y;
                me.rotation = (float)Math.Atan2(newy, newx);
            }
        }

    }
    protected override void Draw(GameTime gameTime)
    {
        if (General.gamestatus == General.GameStatus.loadingscene)
        {
            GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.DarkSlateGray);
            batch.Begin(transformMatrix: GetUIMatrix());          
            if (error)
            {
                batch.DrawString(General.scenecontentmanager.font, "Ошибка загрузки контента", Vector2.Zero, Microsoft.Xna.Framework.Color.Red, 0f, new Vector2(General.scenecontentmanager.font.MeasureString("Ошибка загрузки контента").X / 2, General.scenecontentmanager.font.MeasureString("Ошибка загрузки контента").Y / 2), 2f, SpriteEffects.None, 0f);
            }
            else
            {
                batch.DrawString(General.scenecontentmanager.font, "Загрузка сцены...", Vector2.Zero, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(General.scenecontentmanager.font.MeasureString("Загрузка сцены...").X / 2, General.scenecontentmanager.font.MeasureString("Загрузка сцены...").Y / 2), 2f, SpriteEffects.None, 0f);
            }
                batch.End();
            return;
        }
        GraphicsDevice.Clear(Microsoft.Xna.Framework.Color.Black);
        if (scene == 2)
        {
            batch.Begin(SpriteSortMode.FrontToBack, transformMatrix: GetWorldMatrix()); // Мир
            lock (map.lockobjects)
            {
                for(int i = 0; i < map.objects.Count; i++) // Объекты карты
                {
                    if (camera.angle.IntersectsWith(map.objects[i].angle))
                    {
                        if (map.objects[i].texture != null)
                            batch.Draw(map.objects[i].texture, map.objects[i].position, null, Microsoft.Xna.Framework.Color.White, map.objects[i].rotation, new Vector2(map.objects[i].texture.Width / 2, map.objects[i].texture.Height / 2), map.objects[i].size, SpriteEffects.None, map.objects[i].sortinglayer);
                    }
                }
            }
            if (me != null) // Наш силуэт
            {
                    switch (me.state)
                    {
                        case 2:
                            if (me.roleid == 0)
                            {
                                switch (me.rolesubid)
                                {
                                    case 0:
                                        batch.Draw(General.scenecontentmanager.ball, me.position, null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 0.3f);
                                        break;
                                    case 1:
                                        batch.Draw(General.scenecontentmanager.ball, me.position, null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 0.3f);
                                        break;
                                }
                            }
                            else
                            {
                                switch (me.rolesubid)
                                {
                                    case 0:
                                        batch.Draw(General.scenecontentmanager.ballmurderer, me.position, null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(General.scenecontentmanager.ballmurderer.Width / 2, General.scenecontentmanager.ballmurderer.Height / 2), 1f, SpriteEffects.None, 0.4f);
                                        break;
                                    case 1:
                                        batch.Draw(General.scenecontentmanager.ballmurderer, me.position, null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(General.scenecontentmanager.ballmurderer.Width / 2, General.scenecontentmanager.ballmurderer.Height / 2), 1f, SpriteEffects.None, 0.4f);
                                        break;
                                }
                            }
                            break;
                        case 1:
                            batch.Draw(General.scenecontentmanager.ball, me.position, null, new Microsoft.Xna.Framework.Color(Microsoft.Xna.Framework.Color.DarkSlateGray.R, Microsoft.Xna.Framework.Color.DarkSlateGray.G, Microsoft.Xna.Framework.Color.DarkSlateGray.B, (byte)1), me.rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 1f);
                            break;
                        case 0:
                            batch.Draw(General.scenecontentmanager.balldied, me.position, null, Microsoft.Xna.Framework.Color.White, me.rotation, new Vector2(General.scenecontentmanager.balldied.Width / 2, General.scenecontentmanager.balldied.Height / 2), 1f, SpriteEffects.None, 0.2f);
                            break;
                    }
                
            }
            lock (playerslock)
            {
                for(int i = 0; i < players.Count; i++) // Чужие силуэты
                {
                    if (camera.angle.IntersectsWith(players[i].angle))
                    {
                        switch (players[i].state)
                        {
                            case 2:
                                if (players[i].roleid == 0)
                                {
                                    switch (players[i].rolesubid)
                                    {
                                        case 0:
                                            batch.Draw(General.scenecontentmanager.ball, players[i].position, null, Microsoft.Xna.Framework.Color.White, players[i].rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 0.3f);
                                            break;
                                        case 1:
                                            batch.Draw(General.scenecontentmanager.ball, players[i].position, null, Microsoft.Xna.Framework.Color.White, players[i].rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 0.3f);
                                            break;
                                    }
                                }
                                else
                                {
                                    switch (players[i].rolesubid)
                                    {
                                        case 0:
                                            batch.Draw(General.scenecontentmanager.ballmurderer, players[i].position, null, Microsoft.Xna.Framework.Color.White, players[i].rotation, new Vector2(General.scenecontentmanager.ballmurderer.Width / 2, General.scenecontentmanager.ballmurderer.Height / 2), 1f, SpriteEffects.None, 0.4f);
                                            break;
                                        case 1:
                                            batch.Draw(General.scenecontentmanager.ballmurderer, players[i].position, null, Microsoft.Xna.Framework.Color.White, players[i].rotation, new Vector2(General.scenecontentmanager.ballmurderer.Width / 2, General.scenecontentmanager.ballmurderer.Height / 2), 1f, SpriteEffects.None, 0.4f);
                                            break;
                                    }
                                }
                                break;
                            case 1:
                                batch.Draw(General.scenecontentmanager.ball, players[i].position, null, new Microsoft.Xna.Framework.Color(Microsoft.Xna.Framework.Color.DarkSlateGray.R, Microsoft.Xna.Framework.Color.DarkSlateGray.G, Microsoft.Xna.Framework.Color.DarkSlateGray.B, (byte)1), players[i].rotation, new Vector2(General.scenecontentmanager.ball.Width / 2, General.scenecontentmanager.ball.Height / 2), 1f, SpriteEffects.None, 1f);
                                break;
                            case 0:
                                batch.Draw(General.scenecontentmanager.balldied, players[i].position, null, Microsoft.Xna.Framework.Color.White, players[i].rotation, new Vector2(General.scenecontentmanager.balldied.Width / 2, General.scenecontentmanager.balldied.Height / 2), 1f, SpriteEffects.None, 0.2f);
                                break;
                        }
                    }
                }
            }
            batch.End();
        }
        batch.Begin(transformMatrix: GetUIMatrix()); // Интерфейс
        lock (uilock)
        {
            if (scene == 0)
            {
               batch.Draw(General.scenecontentmanager.logo, Vector2.Zero, null, Microsoft.Xna.Framework.Color.White, 0f, new Vector2(General.scenecontentmanager.logo.Width / 2, General.scenecontentmanager.logo.Height / 2), logosize, SpriteEffects.None, 0f);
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
                    batch.DrawString(General.scenecontentmanager.font, texts[i].text, texts[i].position, texts[i].color, 0f, new Vector2(General.scenecontentmanager.font.MeasureString(texts[i].text).X / 2, General.scenecontentmanager.font.MeasureString(texts[i].text).Y / 2), texts[i].size, SpriteEffects.None, 0f);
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
    }
    void LoadSettings()
    {
        string userspath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        string folderpath = Path.Combine(userspath + @"\AppData\Local\BallSeek");
        string settingspath = Path.Combine(folderpath + @"\settings.txt");
        if (!Directory.Exists(folderpath))
        {
            Directory.CreateDirectory(folderpath);
            File.WriteAllText(settingspath, "sound=true");
        }
        string[][] content = File.ReadAllText(settingspath).Split('\n').Select(item => item.Split('=')).ToArray();
        Dictionary<string, bool> dictionarycontent = content.ToDictionary(item => item[0].Trim(), item => bool.Parse(item[1].Trim()));
    }
    Matrix GetUIMatrix()
    {
        return Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
    Matrix GetWorldMatrix()
    {
        return Matrix.CreateTranslation(new Vector3(-camera.position.X, -camera.position.Y, 0f)) * Matrix.CreateScale(new Vector3(GraphicsDevice.Viewport.Width / 1920f, GraphicsDevice.Viewport.Height / 1080f, 1f)) * Matrix.CreateTranslation(GraphicsDevice.Viewport.Width / 2, GraphicsDevice.Viewport.Height / 2, 0f);
    }
}