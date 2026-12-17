using System.Net;
using System.Net.Sockets;
using static Server;

class Server
{
    public struct CreatedObject
    {
        public byte id;
        public byte type;
        public float x;
        public float y;
        public CreatedObject(byte type, float x, float y)
        {
            this.x = x;
            this.y = y;
            this.type = type;
            if(createdobjects.Count == 0)
            {
                id = 1;
            }
            else
            {
                id = (byte)(createdobjects[createdobjects.Count - 1].id + 1);
            }
        }
    }
    public class PlayerInfo
    {
        public byte packets;
        public byte id;
        public float x;
        public float y;
        public float newx;
        public float newy;
        public float rotation;
        public float newrotation;
        public bool died;
        public bool disguised;
        public bool visitor;
        public byte roleid;
        public byte rolesubid;
        public bool doorcooldown;
        public bool keepalived;
        public void SetRandomRoleMurderer()
        {
            roleid = 1;
            rolesubid = (byte)Random.Shared.Next(0, 2);
        }
        public void SetRandomRoleInnocent()
        {
            roleid = 0;
            rolesubid = (byte)Random.Shared.Next(0, 2);
        }
        public void ClearRole()
        {
            roleid = 0;
            rolesubid = 0;
        }

    }
    public class Player
    {
        public TcpClient client = null!;
        public PlayerInfo playerinfo = null!;
    }
    public readonly object playerslock = new object();
    public List<Player> players = [];
    List<byte> murderervision = [];
    public bool matchstarted;
    int timer;
    byte holidayid;
    public TcpListener serverlistener = null!;
    public byte authorizedplayers;
    public byte aliveplayers;
    CancellationTokenSource source;
    CancellationTokenSource sourcetimer = null!;
    CancellationTokenSource sourcedoor = null!;
    public static List<CreatedObject> createdobjects = null!;
    public static object createdobjectslock = null!;
    public object packetpushlock = new object();
    public Player murderer = null!;
    public Server()
    {
        source = new CancellationTokenSource();
        createdobjects = [];
        createdobjectslock = new object();
        CreateMatch();
    }
    public void ShutdownServer()
    {
        lock (playerslock)
        {
            while (players.Count > 0)
            {
                KickPlayer(players[0], "Создатель вышел из сервера");
            }
        }
        serverlistener.Dispose();
        if(sourcetimer != null)
        {
            sourcetimer.Cancel();
        }
        if(sourcedoor != null)
        {
            sourcedoor.Cancel();
        }
        source.Cancel();
    }
    void CreateMatch()
    {
        serverlistener = new TcpListener(IPAddress.Any, 8080);
        serverlistener.Start();
        int month = DateTime.Now.Month;
        if (month == 10 || month == 11)
        {
            holidayid = 1;
        }
        if (month == 12 || month == 1)
        {
            holidayid = 2;
        }
        General.gameclient.JoinMatch("127.0.0.1");
        _ = HolidayListener();
        _ = PlayerJoinListener();
        _ = GameListener();
        _ = TransformPlayersManager();
    }
    async Task GameListener()
    {
            while (true)
            {
                source.Token.ThrowIfCancellationRequested();
                if (matchstarted) // Игра
                {
                    if (murderer != null)
                    {
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].playerinfo == null) continue;
                                Player thisplayer = players[i];
                                if (thisplayer == murderer) continue;
                                if (thisplayer.playerinfo.disguised)
                                {
                                    if (GetDistance(murderer.playerinfo.x, murderer.playerinfo.y, thisplayer.playerinfo.x, thisplayer.playerinfo.y) <= 200)
                                    {
                                        if (!murderervision.Contains(thisplayer.playerinfo.id))
                                        {
                                        PushPacket<Protocol.Server.InstantiatePlayerPacket>(murderer.client, Protocol.Server.SendInstantiatePlayerPacket(thisplayer.playerinfo.id, thisplayer.playerinfo.x, thisplayer.playerinfo.y, thisplayer.playerinfo.rotation, 1));
                                        PushPacket<Protocol.Server.SetRolePlayerPacket>(murderer.client, Protocol.Server.SendSetRolePlayerPacket(thisplayer.playerinfo.roleid, thisplayer.playerinfo.rolesubid, thisplayer.playerinfo.id));
                                            murderervision.Add(thisplayer.playerinfo.id);
                                        }
                                    }
                                    else
                                    {
                                        if (murderervision.Contains(thisplayer.playerinfo.id))
                                        {
                                        PushPacket<Protocol.Server.DestroyPlayerPacket>(murderer.client, Protocol.Server.SendDestroyPlayerPacket(thisplayer.playerinfo.id));
                                        murderervision.Remove(thisplayer.playerinfo.id);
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
                    if (aliveplayers - 1 == 0)
                    {
                        EndGame(true); // Победа убийцы
                    }
                }
                await Task.Delay(50, source.Token);
            }
    }
    async Task PlayerJoinListener()
    {
        while (true)
        {
            source.Token.ThrowIfCancellationRequested();
            TcpClient client = await serverlistener.AcceptTcpClientAsync(source.Token);
            client.NoDelay = true;
            if (authorizedplayers + 1 > 255)
            {

                if (client.Connected)
                {
                    PushPacketWithString<Protocol.Server.KickPlayerPacket>(client, Protocol.Server.SendKickPlayerPacket(), "Сервер переполнен");
                    client.Close();
                }
                await Task.Delay(2000, source.Token); // Ограничу
                continue;
            }
            Player player = new Player { client = client };
            lock (playerslock)
            {
                players.Add(player);
            }
            _ = PacketJoinServerWaiter(player);
            _ = Task.Run(() => PlayerPacketHandler(player));
        }
    }
    byte GetPlayerState(Player player)
    {
        if (player.playerinfo == null) return 2;
        byte getstate = 2;
        if (player.playerinfo.disguised)
        {
            getstate = 1;
        }
        if (player.playerinfo.died)
        {
            getstate = 0;
        }
        return getstate;
    }
    Player GetPlayerById(byte id)
    {
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo != null)
                {
                    if (players[i].playerinfo.id == id)
                    {
                        return players[i];
                    }
                }
            }
        }
        return null!;
    }
    float GetDistance(float x1, float y1, float x2, float y2)
    {
        return (float)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
    public void StartMatch()
    {
        timer = 300;
        sourcedoor = new CancellationTokenSource();
        sourcetimer = new CancellationTokenSource();
        Player randomplayer = null!;
        while (true)
        {
            randomplayer = players[Random.Shared.Next(0, players.Count)];
            if (randomplayer.playerinfo != null)
            {
                randomplayer.playerinfo.SetRandomRoleMurderer();
                murderer = randomplayer;
                break;
            }
        }
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                if (players[i].playerinfo.roleid == 0)
                {
                    players[i].playerinfo.SetRandomRoleInnocent();
                }
            }
        }
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                PushPacket<Protocol.Server.StartMatchPacket>(players[i].client, Protocol.Server.SendStartMatchPacket());
                PushPacket<Protocol.Server.SetMatchTimePacket>(players[i].client, Protocol.Server.SendSetMatchTimePacket(timer));
                PushPacket<Protocol.Server.SetRolePlayerPacket>(players[i].client, Protocol.Server.SendSetRolePlayerPacket(randomplayer.playerinfo.roleid, randomplayer.playerinfo.rolesubid, randomplayer.playerinfo.id));
                aliveplayers++;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                if (players[i].playerinfo.roleid == 1) continue;
                for (int j = 0; j < players.Count; j++)
                {
                    if (players[j].playerinfo == null) continue;
                    PushPacket<Protocol.Server.SetRolePlayerPacket>(players[j].client, Protocol.Server.SendSetRolePlayerPacket(players[i].playerinfo.roleid, players[i].playerinfo.rolesubid, players[i].playerinfo.id));
                }
            }
        }
        matchstarted = true;
        _ = TimeListener();
    }
    async Task HolidayListener()
    {
            while (true)
            {
            source.Token.ThrowIfCancellationRequested();
            await Task.Delay(5000, source.Token);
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
                                if (players[i].playerinfo == null) continue;
                            PushPacket<Protocol.Server.SetHolidayPacket>(players[i].client, Protocol.Server.SendSetHolidayPacket(holidayid));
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
                            if (players[i].playerinfo == null) continue;
                            PushPacket<Protocol.Server.SetHolidayPacket>(players[i].client, Protocol.Server.SendSetHolidayPacket(holidayid));
                        }
                    }
                }
            }
    }
    async Task TimeListener()
    {
            while (timer > 0)
            {
            sourcetimer.Token.ThrowIfCancellationRequested();
            await Task.Delay(6000, sourcetimer.Token);
                timer -= 6;
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        PushPacket<Protocol.Server.SetMatchTimePacket>(players[i].client, Protocol.Server.SendSetMatchTimePacket(timer));
                    }
                }
            }

            EndGame(false);
    }
    void EndGame(bool murdererwin)
    {
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                PushPacket<Protocol.Server.EndMatchPacket>(players[i].client, Protocol.Server.SendEndMatchPacket());
            }
            if (murdererwin)
            {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        if (players[i].playerinfo.visitor)
                        {
                            PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(1), "Убийца выиграл");
                            PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(3));
                        }
                        else
                        {
                                if (players[i].playerinfo.roleid == 1)
                                {
                                PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(2), "Победа");
                                PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(2));
                                }
                                else
                                {
                                PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(0), "Поражение");
                                PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(1));
                            }
                        }
                    }
            }
            else
            {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        if (players[i].playerinfo.visitor)
                        {
                                PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(1), "Мирные выиграли");
                                PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(3));
                        }
                        else
                        {
                                if (players[i].playerinfo.roleid == 1)
                                {
                                    PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(0), "Поражение");
                                    PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(1));
                                }
                                else
                                {
                                    PushPacketWithString<Protocol.Server.TitlePacket>(players[i].client, Protocol.Server.SendTitlePacket(2), "Победа");
                                    PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(2));
                                }
                        }
                    }
                
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                players[i].playerinfo.x = 0f;
                players[i].playerinfo.y = 0f;
                players[i].playerinfo.newx = 0f;
                players[i].playerinfo.newy = 0f;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                players[i].playerinfo.visitor = false;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                players[i].playerinfo.doorcooldown = false;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                for (int j = 0; j < players.Count; j++)
                {
                    if (players[j].playerinfo == null) continue;
                    if (players[i].playerinfo.id == players[j].playerinfo.id) continue;
                    players[j].playerinfo.rotation = players[j].playerinfo.newrotation;
                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(players[j].playerinfo.id, 0f, 0f, players[j].playerinfo.rotation, 2));
                }
            }
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                players[i].playerinfo.died = false;
                players[i].playerinfo.disguised = false;
            }
        }
        if(murderer != null)
        {
            murderer.playerinfo.ClearRole();
            murderer = null!;
        }
        murderervision.Clear();
        sourcetimer.Cancel();
        sourcedoor.Cancel();
        lock (createdobjectslock)
        {
            createdobjects.Clear();
        }
        aliveplayers = 0;
        matchstarted = false;
    }
    byte GetRandomId()
    {
        byte randomid = 0;
        lock (playerslock)
        {
        again:
            randomid = (byte)Random.Shared.Next(1, 256);
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                if (players[i].playerinfo.id == randomid)
                {
                    goto again;
                }
            }
        }
        return randomid;
    }
    public void KickPlayer(Player player, string? reason)
    {
        if (reason != null)
        {
            PushPacketWithString<Protocol.Server.KickPlayerPacket>(player.client, Protocol.Server.SendKickPlayerPacket(), reason);
        }
        if (player.playerinfo != null)
        {
            if (!player.playerinfo.visitor)
            {
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        if (players[i] != player)
                        {
                            if (player.playerinfo.disguised)
                            {
                                if (players[i].playerinfo.roleid == 1)
                                {
                                    if (murderervision.Contains(player.playerinfo.id))
                                    {
                                        PushPacket<Protocol.Server.DestroyPlayerPacket>(players[i].client, Protocol.Server.SendDestroyPlayerPacket(player.playerinfo.id));
                                    }
                                }
                            }
                            else
                            {
                                PushPacket<Protocol.Server.DestroyPlayerPacket>(players[i].client, Protocol.Server.SendDestroyPlayerPacket(player.playerinfo.id));
                            }
                        }
                    }
                }
                if(murderer == player)
                {
                    murderer = null!;
                }
                aliveplayers--;
            }
            authorizedplayers--;
        }
        lock (playerslock)
        {
            players.Remove(player);
        }
    }
    void JoinPlayer(Player player)
    {
        authorizedplayers++;
        player.playerinfo = new PlayerInfo();
        byte newid = GetRandomId();
        player.playerinfo.id = newid;
        player.playerinfo.visitor = matchstarted;
        PushPacket<Protocol.Server.SetFirstDataPacket>(player.client, Protocol.Server.SendSetFirstDataPacket(newid, matchstarted));
        Task.Run(async () =>
        {
            while (players.Contains(player))
            {
                player.playerinfo.keepalived = false;
                PushPacket<Protocol.Server.KeepAlivePacket>(player.client, Protocol.Server.SendKeepAlivePacket(true));
                await Task.Delay(10000, source.Token);
                if (!player.playerinfo.keepalived)
                {
                    KickPlayer(player, "Превышено время ожидания");
                    return;
                }
            }
        });
        Task.Run(async () =>
        {
            while (players.Contains(player))
            {
                await Task.Delay(1000, source.Token);
                if (player.playerinfo.packets > 50)
                {
                    KickPlayer(player, "Вы шлёте слишком много пакетов");
                    return;
                }
                player.playerinfo.packets = 0;
            }
        });
        if (holidayid != 0)
            {
            PushPacket<Protocol.Server.SetHolidayPacket>(player.client, Protocol.Server.SendSetHolidayPacket(holidayid));
            }
            if (matchstarted)
            {
            PushPacket<Protocol.Server.SetMatchTimePacket>(player.client, Protocol.Server.SendSetMatchTimePacket(timer));
            lock (createdobjectslock)
            {
                for(int i = 0; i < createdobjects.Count; i++)
                {
                    if (players[i].playerinfo == null) continue;
                    PushPacket<Protocol.Server.InstantiateCreatedObjectPacket>(player.client, Protocol.Server.SendInstantiateCreatedObjectPacket(createdobjects[i].x, createdobjects[i].y, createdobjects[i].id, createdobjects[i].type));
                }
            }
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.disguised) continue;
                    if (players[i].playerinfo.visitor) continue;
                    byte state = GetPlayerState(players[i]);
                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(player.client, Protocol.Server.SendInstantiatePlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y, players[i].playerinfo.rotation, state));
                    PushPacket<Protocol.Server.SetRolePlayerPacket>(player.client, Protocol.Server.SendSetRolePlayerPacket(players[i].playerinfo.roleid, players[i].playerinfo.rolesubid, players[i].playerinfo.id));
                }
            }
        }
        else
        {
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.id == newid) continue;
                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(player.client, Protocol.Server.SendInstantiatePlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y, players[i].playerinfo.rotation, 2));
                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                }
            }
        }
    }
    async Task TransformPlayersManager()
    {
        while (true)
        {
            source.Token.ThrowIfCancellationRequested();
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.x != players[i].playerinfo.newx || players[i].playerinfo.y != players[i].playerinfo.newy)
                    {
                        players[i].playerinfo.x = players[i].playerinfo.newx;
                        players[i].playerinfo.y = players[i].playerinfo.newy;
                        for(int j = 0; j < players.Count; j++)
                        {
                            if (players[j].playerinfo == null) continue;
                            if (players[i].playerinfo.id == players[j].playerinfo.id) continue;
                            PushPacket<Protocol.Server.InterpolateTransformPositionPlayerPacket>(players[j].client, Protocol.Server.SendInterpolateTransformPositionPlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y));
                        }
                    }
                    if (players[i].playerinfo.rotation != players[i].playerinfo.newrotation)
                    {
                        players[i].playerinfo.rotation = players[i].playerinfo.newrotation;
                        for (int j = 0; j < players.Count; j++)
                        {
                            if (players[j].playerinfo == null) continue;
                            if (players[i].playerinfo.id == players[j].playerinfo.id) continue;
                            PushPacket<Protocol.Server.InterpolateTransformRotationPlayerPacket>(players[j].client, Protocol.Server.SendInterpolateTransformRotationPlayerPacket(players[i].playerinfo.id, players[i].playerinfo.rotation));
                        }
                    }
                }
            }
            await Task.Delay(50, source.Token);
        }
    }
    async Task PacketJoinServerWaiter(Player player)
    {
        await Task.Delay(2000, source.Token);
        if (player.playerinfo == null)
        {
           KickPlayer(player, null);
        }
    }
    void PlayerPacketHandler(Player player)
    {
        using (player.client)
        {
            NetworkStream stream = player.client.GetStream();
            while (players.Contains(player))
            {
                int packetlength = StreamReader.ReadInt(stream);
                if (packetlength == -1)
                {
                    KickPlayer(player, null);
                    return;
                }
                if (packetlength > 13)
                {
                    KickPlayer(player, "Недопустимые пакеты");
                    return;
                }
                ReadPacket(packetlength, stream, player);
            }
        }
    }
    void ReadPacket(int packetlength, NetworkStream stream, Player player)
    {
        Span<byte> buffer = stackalloc byte[packetlength];
        int totalReaded = 0;
        while (totalReaded < packetlength)
        {
            int bytesReaded = stream.Read(buffer.Slice(totalReaded, packetlength - totalReaded));
            totalReaded += bytesReaded;

        }
        HandlePacket(buffer.ToArray(), player);
    }
    void HandlePacket(byte[] packet, Player player)
    {
        if(player.playerinfo != null)
        {
            if(player.playerinfo.packets < 255)
            {
                player.playerinfo.packets++;
            }
        }
        using MemoryStream stream = new MemoryStream(packet);
        
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 1:
                if (!matchstarted)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.died) break;
                if (player.playerinfo.disguised) break;
                if (player.playerinfo.visitor) break;
                float x = StreamReader.ReadFloat(stream);
                float y = StreamReader.ReadFloat(stream);
                bool teleport = StreamReader.ReadBool(stream);
                if (teleport)
                {
                    player.playerinfo.x = x;
                    player.playerinfo.y = y;
                    player.playerinfo.newx = x;
                    player.playerinfo.newy = y;
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].playerinfo == null) continue;
                            PushPacket<Protocol.Server.SetTransformPositionPlayerPacket>(players[i].client, Protocol.Server.SendSetTransformPositionPlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y));
                        }
                    }
                }
                else
                {
                    player.playerinfo.newx = x;
                    player.playerinfo.newy = y;
                }
                break;
                case 2:
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.died) break;
                if (player.playerinfo.visitor) break;
                float rotation = StreamReader.ReadFloat(stream);
                bool teleport2 = StreamReader.ReadBool(stream);
                if (teleport2)
                {
                    player.playerinfo.rotation = rotation;
                    player.playerinfo.newrotation = rotation;
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].playerinfo == null) continue;
                            PushPacket<Protocol.Server.SetTransformRotationPlayerPacket>(players[i].client, Protocol.Server.SendSetTransformRotationPlayerPacket(player.playerinfo.id, player.playerinfo.rotation));
                        }
                    }
                }
                else
                {
                    player.playerinfo.newrotation = rotation;
                }
                break;
                case 3:
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.roleid == 1)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.died) break;
                if (player.playerinfo.visitor) break;
                bool disguise = StreamReader.ReadBool(stream);
                if (player.playerinfo.disguised == disguise)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                lock (playerslock) {
                    if (disguise)
                    {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].playerinfo == null) continue;
                                if (players[i].playerinfo.id == player.playerinfo.id) continue;
                                if (players[i].playerinfo.roleid == 1)
                                {
                                    if (GetDistance(player.playerinfo.x, player.playerinfo.y, players[i].playerinfo.x, players[i].playerinfo.y) <= 200)
                                    {
                                        PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(player.playerinfo.id, 1));
                                        murderervision.Add(player.playerinfo.id);
                                    }
                                    else
                                    {
                                        PushPacket<Protocol.Server.DestroyPlayerPacket>(players[i].client, Protocol.Server.SendDestroyPlayerPacket(player.playerinfo.id));
                                    }
                                }
                                else
                                {
                                    PushPacket<Protocol.Server.DestroyPlayerPacket>(players[i].client, Protocol.Server.SendDestroyPlayerPacket(player.playerinfo.id));
                                }
                            }
                    }
                    else
                    {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].playerinfo == null) continue;
                                if (players[i].playerinfo.id == player.playerinfo.id) continue;
                                if (players[i].playerinfo.roleid == 1)
                                {
                                    if (murderervision.Contains(player.playerinfo.id))
                                    {
                                        PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(player.playerinfo.id, 2));
                                        murderervision.Remove(player.playerinfo.id);
                                    }
                                    else
                                    {
                                        PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                                        PushPacket<Protocol.Server.SetRolePlayerPacket>(players[i].client, Protocol.Server.SendSetRolePlayerPacket(player.playerinfo.roleid, player.playerinfo.rolesubid, player.playerinfo.id));
                                    }
                                }
                                else
                                {
                                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                                    PushPacket<Protocol.Server.SetRolePlayerPacket>(players[i].client, Protocol.Server.SendSetRolePlayerPacket(player.playerinfo.roleid, player.playerinfo.rolesubid, player.playerinfo.id));
                                }
                            }                    
                    }
                }
                player.playerinfo.disguised = disguise;
                    break;
                case 4:
                if (!matchstarted)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.roleid == 0)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                byte idthis43 = (byte)stream.ReadByte();
                Player victim = GetPlayerById(idthis43);
                if (victim == null) break;
                if (victim.playerinfo == null) break;
                if (victim.playerinfo.id == player.playerinfo.id) break;
                if (victim.playerinfo.died) break;
                if (victim.playerinfo.visitor) break;
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        if (players[i].playerinfo.id == victim.playerinfo.id)
                        {
                            PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(victim.playerinfo.id, 0));
                            continue;
                        }
                        if (players[i].playerinfo.roleid == 1)
                        {
                            if (victim.playerinfo.disguised)
                            {
                                if (murderervision.Contains(victim.playerinfo.id))
                                {
                                    PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(victim.playerinfo.id, 0));
                                    murderervision.Remove(victim.playerinfo.id);
                                }
                                else
                                {
                                    PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(victim.playerinfo.id, victim.playerinfo.x, victim.playerinfo.y, victim.playerinfo.rotation, 0));
                                }
                            }
                            else
                            {
                                PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(victim.playerinfo.id, 0));
                            }
                        }
                        else
                        {
                            if (victim.playerinfo.disguised)
                            {
                                PushPacket<Protocol.Server.InstantiatePlayerPacket>(players[i].client, Protocol.Server.SendInstantiatePlayerPacket(victim.playerinfo.id, victim.playerinfo.x, victim.playerinfo.y, victim.playerinfo.rotation, 0));
                            }
                            else
                            {
                                PushPacket<Protocol.Server.SetStatePlayerPacket>(players[i].client, Protocol.Server.SendSetStatePlayerPacket(victim.playerinfo.id, 0));
                            }
                        }
                    }
                }
                victim.playerinfo.disguised = false;
                victim.playerinfo.died = true;
                aliveplayers--;
                break;
                case 5:
                    KickPlayer(player, null);
                    break;
                case 6:
                if (player.playerinfo != null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                    int clientversion = StreamReader.ReadInt(stream);
                    if (clientversion < General.version || clientversion > General.version)
                    {
                        KickPlayer(player, "Другая версия клиента");
                        break;
                    }
                    lock (playerslock)
                    {
                        JoinPlayer(player);
                    }
                    break;
                case 7:
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                bool server = StreamReader.ReadBool(stream);
                if (server)
                {
                    player.playerinfo.keepalived = true;
                }
                else
                {
                    PushPacket<Protocol.Server.KeepAlivePacket>(player.client, Protocol.Server.SendKeepAlivePacket(false));
                }
                break;
            case 26:
                if (!matchstarted)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.roleid == 0)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.rolesubid != 1)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                CreatedObject createdobject;
                float camerax = StreamReader.ReadFloat(stream);
                float cameray = StreamReader.ReadFloat(stream);
                lock (createdobjectslock)
                {
                    for(int i = 0; i < createdobjects.Count; i++)
                    {
                        if (createdobjects[i].type == 1)
                        {
                            KickPlayer(player, "Вы шлёте плохие пакеты");
                            return;
                        }
                    }
                    createdobject = new CreatedObject(1, camerax, cameray);
                    createdobjects.Add(createdobject);
                }
                lock (playerslock)
                {
                    for(int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        PushPacket<Protocol.Server.InstantiateCreatedObjectPacket>(players[i].client, Protocol.Server.SendInstantiateCreatedObjectPacket(createdobject.x, createdobject.y, createdobject.id, createdobject.type));
                    }
                }
                break;
            case 27:
                if (!matchstarted)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.roleid == 0)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.rolesubid != 1)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                bool use = StreamReader.ReadBool(stream);
                if (use)
                {
                    CreatedObject createdobject2;
                    lock (createdobjectslock)
                    {
                        for(int i = 0; i < createdobjects.Count; i++)
                        {
                            if (createdobjects[i].type == 2)
                            {
                                KickPlayer(player, "Вы шлёте плохие пакеты");
                                return;
                            }
                        }
                        createdobject2 = new CreatedObject(2, player.playerinfo.newx + 200f, player.playerinfo.newy);
                        createdobjects.Add(createdobject2);
                    }
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].playerinfo == null) continue;
                            PushPacket<Protocol.Server.InstantiateCreatedObjectPacket>(players[i].client, Protocol.Server.SendInstantiateCreatedObjectPacket(createdobject2.x, createdobject2.y, createdobject2.id, createdobject2.type));
                        }
                    }
                }
                else
                {
                    byte tableid = 0;
                    lock (createdobjectslock)
                    {
                        for(int i = 0; i < createdobjects.Count; i++)
                        {
                            if (createdobjects[i].type == 2)
                            {
                                tableid = createdobjects[i].id;
                                createdobjects.RemoveAt(i);
                                break;
                            }
                        }
                    }
                    if(tableid != 0) {
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].playerinfo == null) continue;
                                PushPacket<Protocol.Server.DestroyCreatedObjectPacket>(players[i].client, Protocol.Server.SendDestroyCreatedObjectPacket(tableid));
                            }
                        }
                    }
                }
                break;
            case 28:
                if (!matchstarted)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo == null)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.roleid == 1)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.rolesubid != 1)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                if (player.playerinfo.doorcooldown)
                {
                    KickPlayer(player, "Вы шлёте плохие пакеты");
                    break;
                }
                player.playerinfo.doorcooldown = true;
                float doorx = StreamReader.ReadFloat(stream);
                float doory = StreamReader.ReadFloat(stream);
                CreatedObject createdobject3 = new CreatedObject(0, doorx, doory);
                lock (createdobjectslock)
                {
                    createdobjects.Add(createdobject3);
                }
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(5));
                    }
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].playerinfo == null) continue;
                        PushPacket<Protocol.Server.InstantiateCreatedObjectPacket>(players[i].client, Protocol.Server.SendInstantiateCreatedObjectPacket(createdobject3.x, createdobject3.y, createdobject3.id, createdobject3.type));
                    }
                }
                _ = UnCloseDoor(player, createdobject3.id);
                break;
            default:
                KickPlayer(player, "Вы шлёте плохие пакеты");
                break;
            }
        }
    async Task UnCloseDoor(Player sender, byte doorid)
    {
        await Task.Delay(10000, sourcedoor.Token);
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                PushPacket<Protocol.Server.DestroyCreatedObjectPacket>(players[i].client, Protocol.Server.SendDestroyCreatedObjectPacket(doorid));
                PushPacket<Protocol.Server.SoundPacket>(players[i].client, Protocol.Server.SendSoundPacket(6));
            }
        }
        lock (createdobjectslock)
        {
            for(int i = 0; i < createdobjects.Count; i++)
            {
                if (createdobjects[i].id == doorid)
                {
                    createdobjects.RemoveAt(i);
                }
            }
        }
        await Task.Delay(10000, sourcedoor.Token);
        sender.playerinfo.doorcooldown = false;
        PushPacket<Protocol.Server.ClearCloseDoorCooldownPacket>(sender.client, Protocol.Server.SendClearCloseDoorCooldownPacket());
    }
    unsafe void PushPacket<T>(TcpClient client, T t) where T : unmanaged
    {
        ReadOnlySpan<byte> packet = new ReadOnlySpan<byte>(&t, sizeof(T));
        if (client.Connected)
            client.GetStream().Write(packet);
    }
    unsafe void PushPacketWithString<T>(TcpClient client, T t, string text) where T : unmanaged
    {
        if(t is Protocol.Server.KickPlayerPacket packet)
        {
            packet.length += text.Length * 2;
            packet.symbolslength = (byte)(text.Length * 2);
            ReadOnlySpan<byte> packetspan = new ReadOnlySpan<byte>(&packet, sizeof(T));
            fixed (char* chars = text)
            {
                ReadOnlySpan<byte> packetspan2 = new ReadOnlySpan<byte>(chars, text.Length * 2);
                if (client.Connected)
                {
                    lock (packetpushlock)
                    {
                        client.GetStream().Write(packetspan);
                        client.GetStream().Write(packetspan2);
                    }
                }
            }
        }
        if (t is Protocol.Server.TitlePacket packet2)
        {
            packet2.length += text.Length * 2;
            packet2.symbolslength = (byte)(text.Length * 2);
            ReadOnlySpan<byte> packetspan = new ReadOnlySpan<byte>(&packet2, sizeof(T));
            fixed (char* chars = text)
            {
                ReadOnlySpan<byte> packetspan2 = new ReadOnlySpan<byte>(chars, text.Length * 2);
                if (client.Connected)
                {
                    lock (packetpushlock)
                    {
                        client.GetStream().Write(packetspan);
                        client.GetStream().Write(packetspan2);
                    }
                }
            }
        }
    }
}