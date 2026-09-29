using System.Net;
using System.Net.Sockets;

class Server
{
    public class Player
    {
        public byte id;
        public bool disguised;
        public bool died;
        public bool murderer;
        public TcpClient client = null!;
        public float x;
        public float y;
        public float rotation;
        public bool authorized;
        public short ticks = 300;
    }
    public readonly object playerslock = new object();
    public List<Player> players = [];
    List<byte> murderervision = [];
    Random random = new Random();
    public bool gamestarted;
    const int serverversion = 4;
    public TcpListener servlistener = null!;
    public GameClient clientlink;
    int timer;
    int asyncid;
    public int asyncid2;
    byte holidayid;
    public Server(GameClient gameclient)
    {
        clientlink = gameclient;
        CreateServer();
    }
    void CreateServer()
    {
        servlistener = new TcpListener(IPAddress.Any, 8080);
        servlistener.Start();
        int month = DateTime.Now.Month;
        if (month == 10 || month == 11)
        {
            holidayid = 1;
        }
        if (month == 12 || month == 1)
        {
            holidayid = 2;
        }
        clientlink.JoinGame("127.0.0.1");
        Task.Run(HolidayListener);
        Task.Run(PlayerListener);
        Task.Run(GameListener);
    }
    async Task GameListener()
    {
        try
        {
            while (true)
            {
                if (gamestarted) // Игра
                {
                    // Обработка поля зрения убийцы
                    Player murderer = GetPlayerMurderer();
                    if (murderer != null)
                    {
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                Player thisplayer = players[i];
                                if (thisplayer == murderer) continue;
                                if (thisplayer.disguised)
                                {
                                    if (GetDistance(murderer.x, murderer.y, thisplayer.x, thisplayer.y) <= 200)
                                    {
                                        if (!murderervision.Contains(thisplayer.id))
                                        {
                                            if (murderer.client.Connected) 
                                               murderer.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(thisplayer.id, thisplayer.x, thisplayer.y, thisplayer.rotation, 1));
                                            murderervision.Add(thisplayer.id);
                                        }
                                    }
                                    else
                                    {
                                        if (murderervision.Contains(thisplayer.id))
                                        {
                                            if (murderer.client.Connected)
                                                murderer.client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(thisplayer.id));
                                            murderervision.Remove(thisplayer.id);
                                        }
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        EndGame(false); // Победа невинных;
                        continue;
                    }
                    Player[] aliveinnocents = GetPlayersAlives();
                    if (aliveinnocents.Length == 0)
                    {
                        EndGame(true); // Победа убийцы
                    }
                }
                await Task.Delay(50);
            }
        }
        catch
        {
            return;
        }
    }
    async Task PlayerListener()
    {
            while (true)
            {
                try
                {
                    TcpClient client = await servlistener.AcceptTcpClientAsync();
                    client.NoDelay = true;
                    if (players.Count + 1 > 255)
                    {
                        client.GetStream().Write(Protocol.Server.KickPlayerPacket("Сервер переполнен"));
                        continue;
                    }
                    Player player = new Player { client = client };
                    lock (playerslock)
                    {
                        players.Add(player);
                    }
                    _ = Task.Run(() => PlayerPacketHandler(player));
                }
                catch
                {
                    return;
                }
            }
        
    }
    byte GetPlayerState(Player player)
    {
        byte getstate = 0;
        if (player.murderer)
        {
            getstate = 2;
        }
        else
        {
            if (!player.died)
            {
                getstate = 3;
            }
        }
        return getstate;
    }
    Player GetPlayerById(byte id)
    {
        lock (playerslock)
        {
            return players.FirstOrDefault(item => item.id == id && item.authorized)!;
        }
    }
    Player GetPlayerMurderer()
    {
        lock (playerslock)
        {
            return players.FirstOrDefault(item => item.murderer && item.authorized)!;
        }
    }
    Player[] GetPlayersAlives()
    {
        lock (playerslock)
        {
            return players.Where(item => !item.murderer && item.id != 0 && !item.died && item.authorized).ToArray();
        }
    }
    public byte GetPlayersAuthorized()
    {
        lock (playerslock)
        {
            return (byte)players.Where(item => item.authorized).Count();
        }
    }
    float GetDistance(float x1, float y1, float x2, float y2)
    {
        return (float)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
    public void StartGame()
    {
        timer = 300;
        Player randomplayer = null!;
        while (true)
        {
            randomplayer = players[random.Next(0, players.Count)];
            if (randomplayer.authorized)
            {
                break;
            }
        }
        randomplayer.murderer = true;
        gamestarted = true;
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].client.Connected)
                {
                    players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(randomplayer.id, 2));
                    players[i].client.GetStream().Write(Protocol.Server.StartGamePacket());
                    players[i].client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
                }
            }
        }
        Task.Run(TimeListener);
    }
    async Task HolidayListener()
    {
        try
        {
            int thisid = asyncid2;
            while (true)
            {
                await Task.Delay(5000);
                if (thisid != asyncid2)
                {
                    return;
                }
                int month = DateTime.Now.Month;
                bool changed = false;
                bool haveholiday = false;
                if (month == 10 || month == 11)
                {
                    if (holidayid != 1)
                    {
                        changed = true;
                        holidayid = 1;
                    }
                    haveholiday = true;
                }
                if (month == 12 || month == 1)
                {
                    if (holidayid != 2)
                    {
                        changed = true;
                        holidayid = 2;
                    }
                    haveholiday = true;
                }
                if (!haveholiday)
                {
                    if (holidayid != 0)
                    {
                        holidayid = 0;
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (players[i].client.Connected)
                                   players[i].client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
                            }
                        }
                    }
                }
                if (changed)
                {
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (!players[i].authorized) continue;
                            if (players[i].client.Connected)
                                players[i].client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
                        }
                    }
                }
            }
        }
        catch
        {
            return;
        }
    }
    async Task TimeListener()
    {
        try
        {
            int thisid = asyncid;
            while (gamestarted && timer > 0)
            {
                await Task.Delay(6000);
                if (thisid != asyncid)
                {
                    return;
                }
                timer -= 6;
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (!players[i].authorized) continue;
                        if (players[i].client.Connected)
                            players[i].client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
                    }
                }
            }

            EndGame(false);
        }
        catch
        {
            return;
        }
    }
    void EndGame(bool murdererwin)
    {
        asyncid++;
        if (murdererwin)
        {
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (!players[i].authorized) continue;
                    if (players[i].id == 0)
                    {
                        if (players[i].client.Connected)
                        {
                            players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Убийца выиграл", 1));
                            players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(3));
                        }
                    }
                    else
                    {
                        if (players[i].client.Connected)
                        {
                            if (players[i].murderer)
                            {
                                players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Победа", 2));
                                players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(2));
                            }
                            else
                            {
                                players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Поражение", 0));
                                players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(1));
                            }
                        }
                    }
                }
            }
        }
        else
        {
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (!players[i].authorized) continue;
                    if (players[i].id == 0)
                    {
                        if (players[i].client.Connected)
                        {
                            players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Мирные выиграли", 1));
                            players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(3));
                        }
                    }
                    else
                    {
                        if (players[i].client.Connected)
                        {
                            if (players[i].murderer)
                            {
                                players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Поражение", 0));
                                players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(1));
                            }
                            else
                            {
                                players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Победа", 2));
                                players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(2));
                            }
                        }
                    }
                }
            }
        }
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                if (players[i].client.Connected)
                    players[i].client.GetStream().Write(Protocol.Server.EndGamePacket());
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                players[i].x = 0f;
                players[i].y = 0f;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                if (players[i].id == 0)
                {
                    players[i].id = GenerateNewId(true);
                    if (players[i].client.Connected)
                        players[i].client.GetStream().Write(Protocol.Server.SetPlayerIdPacket(players[i].id));
                }
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                for (int j = 0; j < players.Count; j++)
                {
                    if (!players[j].authorized) continue;
                    if (players[i].id == players[j].id) continue;
                    if (players[i].client.Connected)
                        players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[j].id, 0f, 0f, players[j].rotation, 3));
                }
            }
            for(int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                players[i].died = false;
                players[i].disguised = false;
            }
        }
        if(GetPlayerMurderer() != null)
        {
            GetPlayerMurderer().murderer = false;
        }
        murderervision.Clear();
        gamestarted = false;
    }
    byte GenerateNewId(bool force)
    {
        byte newid = 0;
        if (force)
        {
            lock (playerslock)
            {
            back:
                newid = (byte)random.Next(1, 256);
                for (int i = 0; i < players.Count; i++)
                {
                    if (!players[i].authorized) continue;
                    if (players[i].id == newid)
                    {
                        goto back;
                    }
                }
            }
            return newid;
        }
        if (!gamestarted)
        {
            lock (playerslock)
            {
            back2:
                newid = (byte)random.Next(1, 256);
                for (int i = 0; i < players.Count; i++)
                {
                    if (!players[i].authorized) continue;
                    if (players[i].id == newid)
                    {
                        goto back2;
                    }
                }
            }
        }
        return newid;
    }
    public void KickPlayer(Player player, string reason)
    {
        if (player == null) return;
        if (player.client.Connected)
            player.client.GetStream().Write(Protocol.Server.KickPlayerPacket(reason));
        RemovePlayer(player);
    }
    void RemovePlayer(Player player)
    {
        if (player == null) return;
            if (player.id != 0)
            {
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (!players[i].authorized) continue;
                        if (players[i] != player)
                        {
                            if (player.disguised)
                            {
                                if (players[i].murderer)
                                {
                                    if (murderervision.Contains(player.id))
                                    {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                    }
                                }
                            }
                            else
                            {
                            if (players[i].client.Connected)
                                players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                            }
                        }
                    }
                }
            }
            lock (playerslock)
            {
                players.Remove(player);
            }
        if (player.client.Connected)
            player.client.Close();
    }
    async Task KeepAliveManager(Player player)
    {
        try
        {
            while (players.Contains(player))
            {
                if(player.ticks <= 0)
                {
                    RemovePlayer(player);
                }
                else
                {
                    player.ticks--;
                }
                    await Task.Delay(50);
            }
        }
        catch
        {
            return;
        }
    }
    void JoinPlayer(Player player)
    {
        if (player == null) return;
            player.authorized = true;
        Task.Run(() => KeepAliveManager(player));
        byte newid = GenerateNewId(false);
            player.id = newid;
        if (player.client.Connected)
            player.client.GetStream().Write(Protocol.Server.SetPlayerIdPacket(newid));
            if (holidayid != 0)
            {
            if (player.client.Connected)
                player.client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
            }
            if (gamestarted)
            {
            if (player.client.Connected)
                player.client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (!players[i].authorized) continue;
                if (players[i].id == newid) continue;
                if (players[i].disguised) continue;
                if (player.id == 0 && players[i].id != 0)
                {
                    byte statka = GetPlayerState(players[i]);
                if (player.client.Connected)
                    player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].id, players[i].x, players[i].y, players[i].rotation, statka));
                }
                else
                {
                if (player.client.Connected)
                    player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].id, players[i].x, players[i].y, players[i].rotation, 3));
                }
                if (player.id == 0) continue;
            if (player.client.Connected)
                players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.id, player.x, player.y, player.rotation, 3));
            }
    }
    async Task PacketWaiter(Player player)
    {
        try
        {
            await Task.Delay(10000);
            if (!player.authorized)
            {
                RemovePlayer(player);
            }
        }
        catch
        {
            return;
        }
    }
    void PlayerPacketHandler(Player player)
    {
            NetworkStream stream = player.client.GetStream();
            while (players.Contains(player))
            {
                Task.Run(() => PacketWaiter(player));
                int packetlength = StreamReader.ReadInt(stream);
                if (packetlength == -1)
                {
                    RemovePlayer(player);
                }
                if (packetlength > 13)
                {
                    KickPlayer(player, "Недопустимые пакеты");
                    return;
                }
                byte[] buffer = new byte[packetlength];
                int totalReaded = 0;
                while (totalReaded < packetlength)
                {
                    int bytesReaded = stream.Read(buffer, totalReaded, packetlength - totalReaded);
                    totalReaded += bytesReaded;

                }
                HandledPacket(buffer, player);
            }
        }
    
    void HandledPacket(byte[] packet, Player player)
    {
        using (MemoryStream stream = new MemoryStream(packet))
        {
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 1:
                    if (!player.authorized) break;
                    if (player.died || player.disguised || player.id == 0) break;
                    if (!gamestarted) break;
                    float x = StreamReader.ReadFloat(stream);
                    float y = StreamReader.ReadFloat(stream);
                    player.x = x;
                    player.y = y;
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (!players[i].authorized) continue;
                            if (players[i].id != player.id)
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(player.id, player.x, player.y, false));
                            }
                        }
                    }
                    break;
                case 2:
                    if (!player.authorized) break;
                    if (player.died || player.id == 0) break;
                    float rotation = StreamReader.ReadFloat(stream);
                    player.rotation = rotation;
                    lock (playerslock)
                    {
                        if (player.disguised)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (players[i].murderer)
                                {
                                    if (murderervision.Contains(player.id))
                                    {
                                        if (players[i].client.Connected)
                                            players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(player.id, player.rotation));
                                    }
                                }
                            }
                        }
                        else
                        {
                            for(int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (players[i].id != player.id)
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(player.id, player.rotation));
                                }
                            }
                        }
                    }
                    break;
                case 3:
                    if (!player.authorized) break;
                    if (!gamestarted) break;
                    if (player.died || player.murderer || player.id == 0) break;
                    byte disguise = (byte)stream.ReadByte();
                    bool disguise2 = disguise == 0 ? false : true;
                    if (disguise2 == player.disguised) break;
                    if (!disguise2)
                    {
                        if (murderervision.Contains(player.id))
                        {
                            if (GetPlayerMurderer().client.Connected)
                                GetPlayerMurderer().client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.id, 3));
                            murderervision.Remove(player.id);
                        }
                        else
                        {
                            if (GetPlayerMurderer().client.Connected)
                                GetPlayerMurderer().client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.id, player.x, player.y, player.rotation, 3));
                        }
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (players[i].murderer || players[i].id == player.id) continue;
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.id, player.x, player.y, player.rotation, 3));
                            }
                        }
                    }
                    else
                    {
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (players[i].id == player.id) continue;
                                if (players[i].murderer)
                                {
                                    if (GetDistance(players[i].x, players[i].y, player.x, player.y) <= 200)
                                    {
                                        if (players[i].client.Connected)
                                            players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.id, 1));
                                       murderervision.Add(player.id);
                                    }
                                    else
                                    {
                                        if (players[i].client.Connected)
                                            players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                    }
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                }
                            }
                        }
                    }
                    player.disguised = disguise2;
                    break;
                case 4:
                    if (!player.authorized) break;
                    if (!gamestarted) break;
                    if (!player.murderer) break;
                    byte idplayer = (byte)stream.ReadByte();
                    Player victim = GetPlayerById(idplayer);
                    if (player.client.Connected)
                        player.client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(player.id, victim.x, victim.y));
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (!players[i].authorized) continue;
                            if (players[i].id != player.id)
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(player.id, victim.x, victim.y, true));
                            }
                        }
                    }
                    if(victim != null)
                    {
                        if (player.id == idplayer) break;
                        if (victim.id == 0) break;
                        victim.died = true;
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (!players[i].authorized) continue;
                                if (victim.disguised)
                                {
                                    if (players[i].murderer)
                                    {
                                        if (!murderervision.Contains(victim.id))
                                        {
                                            if (players[i].client.Connected)
                                                players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.id, victim.x, victim.y, victim.rotation, 0));
                                        }
                                        else
                                        {
                                            if (players[i].client.Connected)
                                                players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                        }
                                    }
                                    else
                                    {
                                        if (players[i].id != victim.id)
                                        {
                                            if (players[i].client.Connected)
                                                players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.id, victim.x, victim.y, victim.rotation, 0));
                                        }
                                        else
                                        {
                                            if (players[i].client.Connected)
                                            {
                                                players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                                players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(victim.id, victim.rotation));
                                                players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(victim.id, victim.x, victim.y));
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                }
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(0));
                            }
                        }
                        victim.disguised = false;
                    }
                    break;
                case 19:
                    RemovePlayer(player);
                    break;
                case 13:
                    if (player.authorized) break;
                    int clientversion = StreamReader.ReadInt(stream);
                    if (clientversion < serverversion || clientversion > serverversion)
                    {
                        KickPlayer(player, "Другая версия клиента");
                        break;
                    }
                    lock (playerslock)
                    {
                        JoinPlayer(player);
                    }
                    break;
                case 20:
                    if (!player.authorized) break;
                    player.ticks = 300;
                    if (player.client.Connected)
                        player.client.GetStream().Write(Protocol.Server.SendKeepAlivePacket());
                    break;
            }
        }
    }
}