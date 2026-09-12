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
    }
    public readonly object playerslock = new object();
    public List<Player> players = [];
    List<byte> murderervision = [];
    Random random = new Random();
    public bool gamestarted;
    const int serverversion = 3;
    public TcpListener servlistener;
    public bool closing;
    public GameClient clientlink;
    int timer;
    public int asyncid;
    public int asyncid2;
    byte holidayid;
    public Server(GameClient gameclient)
    {
        clientlink = gameclient;
        CreateServer();
        Task.Run(ProcessServer);
    }
    async void ProcessServer()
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
                            Player thisplayer = players[i];
                            if (thisplayer == murderer) continue;
                            if (thisplayer.disguised)
                            {
                                if (GetDistance(murderer.x, murderer.y, thisplayer.x, thisplayer.y) <= 200)
                                {
                                    if (!murderervision.Contains(thisplayer.id))
                                    {
                                        murderer.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(thisplayer.id, thisplayer.x, thisplayer.y, thisplayer.rotation, 1));
                                        murderervision.Add(thisplayer.id);
                                    }
                                }
                                else
                                {
                                    if (murderervision.Contains(thisplayer.id))
                                    {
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
                    EndGame(false); // Победа невинных
                    continue;
                }
                Player[] aliveinnocents = GetPlayersAlives();
                if(aliveinnocents.Length == 0)
                {
                    EndGame(true); // Победа убийцы
                }
            }
        await Task.Delay(50);
        }
    }
    async void CreateServer()
    {
        servlistener = new TcpListener(IPAddress.Any, 8080);
        try
        {
            servlistener.Start();
        }
        catch(Exception e)
        {
            clientlink.PushTitleUI(e.Message);
            closing = true;
            return;
        }
        int day = DateTime.Now.Day;
        int month = DateTime.Now.Month;
        if (day == 31 && month == 10)
        {
            holidayid = 1;
        }
        if ((day == 25 && month == 12) || (day == 26 && month == 12) || (day == 27 && month == 12) || (day == 28 && month == 12) || (day == 29 && month == 12) || (day == 30 && month == 12) || (day == 31 && month == 12) || (day == 1 && month == 1))
        {
            holidayid = 2;
        }
        Task.Run(Ticking);
        clientlink.JoinGame("127.0.0.1");
        while (true)
        {
            try
            {
                TcpClient client = await servlistener.AcceptTcpClientAsync();
                if (players.Count + 1 > 255) continue;
                client.NoDelay = true;
                byte newid = GenerateNewId(false);
                Player player = new Player { client = client, id = newid };
                JoinPlayer(player);
                Task.Run(() => PlayerHandler(newid));
                player.client.GetStream().Write(Protocol.Server.SendVersionProtocolPacket(serverversion));
                player.client.GetStream().Write(Protocol.Server.SetPlayerIdPacket(newid));
                if (holidayid != 0)
                {
                    player.client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
                }
                if (gamestarted)
                {
                    player.client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
                }
                lock (playerslock)
                {
                    for (int i = 0; i < players.Count; i++)
                    {
                        if (players[i].id == newid) continue;
                        if (players[i].disguised) continue;
                        if (player.id == 0 && players[i].id != 0)
                        {
                            byte statka = GetPlayerState(players[i]);
                            player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].id, players[i].x, players[i].y, players[i].rotation, statka));
                        }
                        else
                        {
                            player.client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[i].id, players[i].x, players[i].y, players[i].rotation, 3));
                        }
                        if (player.id == 0) continue;
                        players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.id, player.x, player.y, player.rotation, 3));
                    }
                }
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
            return players.FirstOrDefault(item => item.id == id);
        }
    }
    Player GetPlayerMurderer()
    {
        lock (playerslock)
        {
            return players.FirstOrDefault(item => item.murderer);
        }
    }
    Player[] GetPlayersAlives()
    {
        lock (playerslock)
        {
            return players.Where(item => !item.murderer && item.id != 0 && !item.died).ToArray();
        }
    }
    float GetDistance(float x1, float y1, float x2, float y2)
    {
        return (float)Math.Sqrt(Math.Pow(x2 - x1, 2) + Math.Pow(y2 - y1, 2));
    }
    public void StartGame()
    {
        timer = 300;
        Player randomplayer = players[random.Next(0, players.Count)];
        randomplayer.murderer = true;
        gamestarted = true;
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(randomplayer.id, 2));
                players[i].client.GetStream().Write(Protocol.Server.StartGamePacket());
                players[i].client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
            }
        }
        Task.Run(TimeHandler);
    }
    async void Ticking()
    {
        int thisid = asyncid2;
        while (true)
        {
            await Task.Delay(5000);
            if (thisid != asyncid2)
            {
                return;
            }
            int day = DateTime.Now.Day;
            int month = DateTime.Now.Month;
            bool changed = false;
            bool haveholiday = false;
             if (day == 31 && month == 10)
             {
                if (holidayid != 1)
                {
                   changed = true;
                   holidayid = 1;
                }
                haveholiday = true;
             }
            if ((day == 25 && month == 12) || (day == 26 && month == 12) || (day == 27 && month == 12) || (day == 28 && month == 12) || (day == 29 && month == 12) || (day == 30 && month == 12) || (day == 31 && month == 12) || (day == 1 && month == 1))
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
                        players[i].client.GetStream().Write(Protocol.Server.SetHolidayPacket(holidayid));
                    }
                }
            }
        }
    }
    async void TimeHandler()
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
                     players[i].client.GetStream().Write(Protocol.Server.SetTimePacket(timer));
                 }
            }
        }
        EndGame(false);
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
                    if (players[i].id == 0)
                    {
                        players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Убийца выиграл", 1));
                        players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(3));
                    }
                    else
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
        else
        {
            lock (playerslock)
            {
                for (int i = 0; i < players.Count; i++)
                {
                    if (players[i].id == 0)
                    {
                        players[i].client.GetStream().Write(Protocol.Server.SendTitlePacket("Мирные выиграли", 1));
                        players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(3));
                    }
                    else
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
        lock (playerslock)
        {
            for (int i = 0; i < players.Count; i++)
            {
                players[i].client.GetStream().Write(Protocol.Server.EndGamePacket());
            }
            for (int i = 0; i < players.Count; i++)
            {
                players[i].x = 0f;
                players[i].y = 0f;
            }
            for (int i = 0; i < players.Count; i++)
            {
                if (players[i].id == 0)
                {
                    players[i].id = GenerateNewId(true);
                    players[i].client.GetStream().Write(Protocol.Server.SetPlayerIdPacket(players[i].id));
                }
            }
            for (int i = 0; i < players.Count; i++)
            {
                for (int j = 0; j < players.Count; j++)
                {
                    if (players[i].id == players[j].id) continue;
                    players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(players[j].id, 0f, 0f, players[j].rotation, 3));
                }
            }
            for(int i = 0; i < players.Count; i++)
            {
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
                    if (players[i].id == newid)
                    {
                        goto back2;
                    }
                }
            }
        }
        return newid;
    }
    void LeavePlayer(Player player)
    {
        if (player.id != 0)
        {
            lock (playerslock) {
                for (int i = 0; i < players.Count; i++)
                {
                    if (closing) return;
                    if (players[i] != player)
                    {
                        if (player.disguised)
                        {
                            if (players[i].murderer)
                            {
                                if (murderervision.Contains(player.id))
                                {
                                    players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                }
                            }
                        }
                        else
                        {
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
    }
    void JoinPlayer(Player player)
    {
        lock (playerslock)
        {
            players.Add(player);
        }
    }
    void PlayerHandler(byte id)
    {
        Player player = GetPlayerById(id);
        NetworkStream stream = player.client.GetStream();
        while (true)
        {
                int packetlength = StreamReader.ReadInt(stream);
                if(packetlength == 0)
            {
                LeavePlayer(player);
                return;
            }
                if(packetlength > 13)
            {
                LeavePlayer(player);
                return;
            }
                byte[] buffer = new byte[packetlength];
                int totalReaded = 0;
                while (totalReaded < packetlength)
                {
                try
                {
                    int bytesReaded = stream.Read(buffer, totalReaded, packetlength - totalReaded);
                    if (bytesReaded == 0)
                    {
                        LeavePlayer(player);
                        return;
                    }
                    totalReaded += bytesReaded;
                }
                catch
                {
                    LeavePlayer(player);
                    return;
                }
                }
                HandlePacket(buffer, player);
        }
    }
    void HandlePacket(byte[] packet, Player player)
    {
        using (MemoryStream stream = new MemoryStream(packet))
        {
            int packetid = StreamReader.ReadInt(stream);
            switch (packetid)
            {
                case 1:
                    if (player.died || player.disguised || player.id == 0) break;
                    if (!gamestarted) break;
                    float x = StreamReader.ReadFloat(stream);
                    float y = StreamReader.ReadFloat(stream);
                    bool teleport = (byte)stream.ReadByte() == 1 ? true : false;
                    player.x = x;
                    player.y = y;
                    lock (playerslock)
                    {
                        for (int i = 0; i < players.Count; i++)
                        {
                            if (players[i].id != player.id)
                            {
                                players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(player.id, player.x, player.y, teleport));
                            }
                        }
                    }
                    break;
                case 2:
                    if (player.died || player.id == 0) break;
                    float rotation = StreamReader.ReadFloat(stream);
                    player.rotation = rotation;
                    lock (playerslock)
                    {
                        if (player.disguised)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].murderer)
                                {
                                    if (murderervision.Contains(player.id))
                                    {
                                        players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(player.id, player.rotation));
                                    }
                                }
                            }
                        }
                        else
                        {
                            for(int i = 0; i < players.Count; i++)
                            {
                                if (players[i].id != player.id)
                                {
                                    players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(player.id, player.rotation));
                                }
                            }
                        }
                    }
                    break;
                case 3:
                    if (!gamestarted) break;
                    if (player.died || player.murderer || player.id == 0) break;
                    byte disguise = (byte)stream.ReadByte();
                    bool disguise2 = disguise == 0 ? false : true;
                    if (disguise2 == player.disguised) break;
                    if (!disguise2)
                    {
                        if (murderervision.Contains(player.id))
                        {
                            GetPlayerMurderer().client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.id, 3));
                            murderervision.Remove(player.id);
                        }
                        else
                        {
                            GetPlayerMurderer().client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(player.id, player.x, player.y, player.rotation, 3));
                        }
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (players[i].murderer || players[i].id == player.id) continue;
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
                                if (players[i].id == player.id) continue;
                                if (players[i].murderer)
                                {
                                    if (GetDistance(players[i].x, players[i].y, player.x, player.y) <= 200)
                                    {
                                       players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(player.id, 1));
                                       murderervision.Add(player.id);
                                    }
                                    else
                                    {
                                        players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                    }
                                }
                                else
                                {
                                    players[i].client.GetStream().Write(Protocol.Server.DestroyPlayerPacket(player.id));
                                }
                            }
                        }
                    }
                    player.disguised = disguise2;
                    break;
                case 4:
                    if (!gamestarted) break;
                    if (!player.murderer) break;
                    byte idplayer = (byte)stream.ReadByte();
                    Player victim = GetPlayerById(idplayer);
                    if(victim != null)
                    {
                        if (player.id == idplayer) break;
                        if (victim.id == 0) break;
                        victim.died = true;
                        lock (playerslock)
                        {
                            for (int i = 0; i < players.Count; i++)
                            {
                                if (victim.disguised)
                                {
                                    if (players[i].murderer)
                                    {
                                        if (!murderervision.Contains(victim.id))
                                        {
                                            players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.id, victim.x, victim.y, victim.rotation, 0));
                                        }
                                        else
                                        {
                                            players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                        }
                                    }
                                    else
                                    {
                                        if (players[i].id != victim.id)
                                        {
                                            players[i].client.GetStream().Write(Protocol.Server.InstantiatePlayerPacket(victim.id, victim.x, victim.y, victim.rotation, 0));
                                        }
                                        else
                                        {
                                            players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                        }
                                    }
                                }
                                else
                                {
                                    players[i].client.GetStream().Write(Protocol.Server.SetStatePlayerPacket(victim.id, 0));
                                }
                                players[i].client.GetStream().Write(Protocol.Server.SendSoundPacket(0));
                                if (players[i].id == victim.id)
                                {
                                    players[i].client.GetStream().Write(Protocol.Server.SetTransformRotationPlayerPacket(players[i].id, players[i].rotation));
                                    players[i].client.GetStream().Write(Protocol.Server.SetTransformPositionPlayerPacket(players[i].id, players[i].x, players[i].y, true));
                                }
                            }
                        }
                        victim.disguised = false;
                    }
                    break;
            }
        }
    }
}