using System.Net;
using System.Net.Sockets;

class Server
{
    public class PlayerInfo
    {
        public byte id;
        public float x;
        public float y;
        public float newx;
        public float newy;
        public float rotation;
        public float newrotation;
        public short ticks = 400;
        public bool died;
        public bool disguised;
        public bool visitor;
        public byte roleid;
        public byte rolesubid;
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
    int asyncid;
    public int asyncid2;
    byte holidayid;
    public TcpListener serverlistener = null!;
    public Server()
    {
        CreateMatch();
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
        Task.Run(() => General.gameclient.JoinMatch("127.0.0.1"));
        Task.Run(HolidayListener);
        Task.Run(PlayerJoinListener);
        Task.Run(GameListener);
        Task.Run(TransformPlayersManager);
    }
    async Task GameListener()
    {
        try
        {
            while (true)
            {
                if (matchstarted) // Игра
                {
                    Player murderer = GetPlayerMurderer();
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
                                            if (murderer.client.Connected) 
                                               murderer.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(thisplayer.playerinfo.id, thisplayer.playerinfo.x, thisplayer.playerinfo.y, thisplayer.playerinfo.rotation, 1));
                                            murderervision.Add(thisplayer.playerinfo.id);
                                        }
                                    }
                                    else
                                    {
                                        if (murderervision.Contains(thisplayer.playerinfo.id))
                                        {
                                            if (murderer.client.Connected)
                                                murderer.client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(thisplayer.playerinfo.id));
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
    async Task PlayerJoinListener()
    {
            while (true)
            {
                try
                {
                    TcpClient client = await serverlistener.AcceptTcpClientAsync();
                    client.NoDelay = true;
                    if (GetPlayersAuthorized() + 1 > 255)
                    {
                        client.GetStream().Write(Protocol.Server.KickPlayerPacket("Сервер переполнен"));
                        continue;
                    }
                    Player player = new Player { client = client };
                    lock (playerslock)
                    {
                        players.Add(player);
                    }
                _ = Task.Run(() => PacketJoinServerWaiter(player));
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
    Player GetPlayerMurderer()
    {
        lock (playerslock)
        {
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo != null)
                {
                    if (players[i].playerinfo.roleid == 1)
                    {
                        return players[i];
                    }
                }
            }
        }
        return null!;
    }
    Player[] GetPlayersAlives()
    {
        lock (playerslock)
        {
            return players.Where(item => item.playerinfo != null).Where(item => item.playerinfo.roleid == 0 && !item.playerinfo.visitor && !item.playerinfo.died).ToArray();
        }
    }
    public byte GetPlayersAuthorized()
    {
        byte count = 0;
        lock (playerslock)
        {
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo != null)
                {
                    count++;
                }
            }
        }
        return count;
    }
    float GetDistance(float x1, float y1, float x2, float y2)
    {
        return (float)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
    public void StartMatch()
    {
        timer = 300;
        Player randomplayer = null!;
        while (true)
        {
            randomplayer = players[Random.Shared.Next(0, players.Count)];
            if (randomplayer.playerinfo != null)
            {
                randomplayer.playerinfo.SetRandomRoleMurderer();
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
                if (players[i].client.Connected)
                {
                    players[i].client.GetStream().Write(Protocol.Server.StartMatchPacket());
                    players[i].client.GetStream().Write(Protocol.Server.SetMatchTimePacket(timer));
                    players[i].client.GetStream().Write(Protocol.Server.SetRolePlayerPacket(randomplayer.playerinfo.roleid, randomplayer.playerinfo.rolesubid, randomplayer.playerinfo.id));
                }
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                if (players[i].playerinfo.roleid == 1) continue;
                for (int j = 0; j < players.Count; j++)
                {
                    if (players[j].playerinfo == null) continue;
                    if (players[j].client.Connected)
                       players[j].client.GetStream().Write(Protocol.Server.SetRolePlayerPacket(players[i].playerinfo.roleid, players[i].playerinfo.rolesubid, players[i].playerinfo.id));
                }
            }
        }
        matchstarted = true;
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
                                if (players[i].playerinfo == null) continue;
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
                            if (players[i].playerinfo == null) continue;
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
            while (matchstarted && timer > 0)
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
                        if (players[i].playerinfo == null) continue;
                        if (players[i].client.Connected)
                            players[i].client.GetStream().Write(Protocol.Server.SetMatchTimePacket(timer));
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
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.visitor)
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
                            if (players[i].playerinfo.roleid == 1)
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
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.visitor)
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
                            if (players[i].playerinfo.roleid == 1)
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
                if (players[i].playerinfo == null) continue;
                if (players[i].client.Connected)
                    players[i].client.GetStream().Write(Protocol.Server.EndMatchPacket());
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
                if (players[i].playerinfo.visitor)
                {
                    players[i].playerinfo.visitor = false;
                }
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                for (int j = 0; j < players.Count; j++)
                {
                    if (players[j].playerinfo == null) continue;
                    if (players[i].playerinfo.id == players[j].playerinfo.id) continue;
                    players[j].playerinfo.rotation = players[j].playerinfo.newrotation;
                    if (players[i].client.Connected)
                        players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[j].playerinfo.id, 0f, 0f, players[j].playerinfo.rotation, 2));
                }
            }
            for(int i = 0; i < players.Count; i++)
            {
                if (players[i].playerinfo == null) continue;
                players[i].playerinfo.died = false;
                players[i].playerinfo.disguised = false;
            }
        }
        if(GetPlayerMurderer() != null)
        {
            GetPlayerMurderer().playerinfo.ClearRole();
        }
        murderervision.Clear();
        matchstarted = false;
    }
    byte GenerateNewId()
    {
        byte randomkin = 0;
        while (true)
        {
            randomkin = (byte)Random.Shared.Next(0, 256);
            if(GetPlayerById(randomkin) == null)
            {
                break;
            }
        }
        return randomkin;
    }
    public void KickPlayer(Player player, string reason, bool withlist)
    {
        if (player.client.Connected)
            player.client.GetStream().Write(Protocol.Server.KickPlayerPacket(reason));
        if (withlist)
        {
            RemovePlayer(player);
        }
        else
        {
            if (player.client.Connected)
                player.client.Close();
        }
    }
    void RemovePlayer(Player player)
    {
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
                                            if (players[i].client.Connected)
                                                players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.playerinfo.id));
                                        }
                                    }
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.playerinfo.id));
                                }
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
                if(player.playerinfo.ticks <= 0)
                {
                    RemovePlayer(player);
                }
                else
                {
                    player.playerinfo.ticks--;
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
        player.playerinfo = new PlayerInfo();
        Task.Run(() => KeepAliveManager(player));
        byte newid = GenerateNewId();
        player.playerinfo.id = newid;
        player.playerinfo.visitor = matchstarted;
        if (player.client.Connected)
            player.client.GetStream().Write(Protocol.Server.SetFirstDataPacket(newid, matchstarted));
            if (holidayid != 0)
            {
            if (player.client.Connected)
                player.client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
            }
            if (matchstarted)
            {
            if (player.client.Connected)
                player.client.GetStream().Write(Protocol.Server.SetMatchTimePacket(timer));
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].playerinfo == null) continue;
                    if (players[i].playerinfo.disguised) continue;
                    if (players[i].playerinfo.visitor) continue;
                    byte state = GetPlayerState(players[i]);
                    player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y, players[i].playerinfo.rotation, state));
                    player.client.GetStream().Write(Protocol.Server.SetRolePlayerPacket(players[i].playerinfo.roleid, players[i].playerinfo.rolesubid, players[i].playerinfo.id));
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
                    player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y, players[i].playerinfo.rotation, 2));
                    players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                }
            }
        }
    }
    async Task TransformPlayersManager()
    {
        while (true)
        {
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
                            if (players[j].client.Connected)
                               players[j].client.GetStream().Write(Protocol.Server.InterpolateTransformPositionPlayerPacket(players[i].playerinfo.id, players[i].playerinfo.x, players[i].playerinfo.y));
                        }
                    }
                    if (players[i].playerinfo.rotation != players[i].playerinfo.newrotation)
                    {
                        players[i].playerinfo.rotation = players[i].playerinfo.newrotation;
                        for (int j = 0; j < players.Count; j++)
                        {
                            if (players[j].playerinfo == null) continue;
                            if (players[i].playerinfo.id == players[j].playerinfo.id) continue;
                            if (players[j].client.Connected)
                                players[j].client.GetStream().Write(Protocol.Server.InterpolateTransformRotationPlayerPacket(players[i].playerinfo.id, players[i].playerinfo.rotation));
                        }
                    }
                }
            }
            await Task.Delay(50);
        }
    }
    async Task PacketJoinServerWaiter(Player player)
    {
        try
        {
            await Task.Delay(2000);
            if (player.playerinfo == null)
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
                int packetlength = StreamReader.ReadInt(stream);
                if (packetlength == -1)
                {
                    RemovePlayer(player);
                    return;
                }
                if (packetlength > 13)
                {
                    KickPlayer(player, "Недопустимые пакеты", true);
                    return;
                }
               ReadPacket(packetlength, stream, player);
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
        using MemoryStream stream = new MemoryStream(packet);
        
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 1:
                if (!matchstarted) break;
                if (player.playerinfo == null) break;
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
                            if (players[i].client.Connected)
                                players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y));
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
                if (player.playerinfo == null) break;
                if (player.playerinfo.died) break;
                if (player.playerinfo.visitor) break;
                float rotation = StreamReader.ReadFloat(stream);
                player.playerinfo.newrotation = rotation;
                break;
                case 3:
                if (player.playerinfo == null) break;
                if (player.playerinfo.roleid == 1) break;
                if (player.playerinfo.died) break;
                if (player.playerinfo.visitor) break;
                bool disguise = StreamReader.ReadBool(stream);
                if (player.playerinfo.disguised == disguise) break;
                if (disguise)
                {
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].playerinfo == null) continue;
                            if (players[i].playerinfo.id == player.playerinfo.id) continue;
                            if (players[i].playerinfo.roleid == 1)
                            {
                                if (GetDistance(player.playerinfo.x, player.playerinfo.y, players[i].playerinfo.x, players[i].playerinfo.y) <= 200)
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.playerinfo.id, 1));
                                    murderervision.Add(player.playerinfo.id);
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                       players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.playerinfo.id));
                                }
                            }
                            else
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.playerinfo.id));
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
                            if (players[i].playerinfo == null) continue;
                            if (players[i].playerinfo.id == player.playerinfo.id) continue;
                            if (players[i].playerinfo.roleid == 1)
                            {
                                if (murderervision.Contains(player.playerinfo.id))
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.playerinfo.id, 2));
                                    murderervision.Remove(player.playerinfo.id);
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                                }
                            }
                            else
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.playerinfo.id, player.playerinfo.x, player.playerinfo.y, player.playerinfo.rotation, 2));
                            }
                        }
                    }
                }
                player.playerinfo.disguised = disguise;
                    break;
                case 4:
                if (player.playerinfo == null) break;
                if (player.playerinfo.roleid == 0) break;
                if (player.playerinfo.visitor) break;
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
                            if (players[i].client.Connected)
                                players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.playerinfo.id, 0));
                            continue;
                        }
                        if (players[i].playerinfo.roleid == 1)
                        {
                            if (victim.playerinfo.disguised)
                            {
                                if (murderervision.Contains(victim.playerinfo.id))
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.playerinfo.id, 0));
                                    murderervision.Remove(victim.playerinfo.id);
                                }
                                else
                                {
                                    if (players[i].client.Connected)
                                        players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.playerinfo.id, victim.playerinfo.x, victim.playerinfo.y, victim.playerinfo.rotation, 0));
                                }
                            }
                            else
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.playerinfo.id, 0));
                            }
                        }
                        else
                        {
                            if (victim.playerinfo.disguised)
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.playerinfo.id, victim.playerinfo.x, victim.playerinfo.y, victim.playerinfo.rotation, 0));
                            }
                            else
                            {
                                if (players[i].client.Connected)
                                    players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.playerinfo.id, 0));
                            }
                        }
                    }
                }
                victim.playerinfo.disguised = false;
                victim.playerinfo.died = true;
                break;
                case 5:
                    RemovePlayer(player);
                    break;
                case 6:
                if (player.playerinfo != null) break;
                    int clientversion = StreamReader.ReadInt(stream);
                    if (clientversion < General.version || clientversion > General.version)
                    {
                        KickPlayer(player, "Другая версия клиента", false);
                        break;
                    }
                    lock (playerslock)
                    {
                        JoinPlayer(player);
                    }
                    break;
                case 7:
                if (player.playerinfo == null) break;
                player.playerinfo.ticks = 400;
                    if (player.client.Connected)
                        player.client.GetStream().Write(Protocol.Server.SendKeepAlivePacket());
                    break;
            }
        }
}