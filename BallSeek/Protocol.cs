class Protocol
{
    public class Client 
    {
        public static byte[] SetTransformPositionPlayerPacket(float x, float y)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(1));
            packet.AddRange(Converter.FloatToBytes(x));
            packet.AddRange(Converter.FloatToBytes(y));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetTransformRotationPlayerPacket(float rotation)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(2));
            packet.AddRange(Converter.FloatToBytes(rotation));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SwitchDisguisePlayerPacket(bool switcher)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(3));
            packet.Add(Converter.BoolToByte(switcher));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] KillPlayerPacket(byte id)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(4));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] LeaveServerPacket()
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(5));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] JoinServerPacket(int version)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(6));
            packet.AddRange(Converter.IntToBytes(version));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SendKeepAlivePacket()
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(7));
            return BuildPacket(packet.ToArray());
        }
    }
    public class Server
    {
        public static byte[] SetTransformPositionPlayerPacket(byte id, float x, float y, bool teleport)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(8));
            packet.AddRange(Converter.FloatToBytes(x));
            packet.AddRange(Converter.FloatToBytes(y));
            packet.Add(id);
            packet.Add(Converter.BoolToByte(teleport));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetTransformPositionPlayerPacket(byte id, float x, float y)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(8));
            packet.AddRange(Converter.FloatToBytes(x));
            packet.AddRange(Converter.FloatToBytes(y));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetTransformRotationPlayerPacket(byte id, float rotation)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(9));
            packet.AddRange(Converter.FloatToBytes(rotation));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] DestroyPlayerPacket(byte id)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(10));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] InstantiatePlayerPacket(byte id, float x, float y, float rotation, byte state)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(11));
            packet.AddRange(Converter.FloatToBytes(x));
            packet.AddRange(Converter.FloatToBytes(y));
            packet.AddRange(Converter.FloatToBytes(rotation));
            packet.Add(state);
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetStatePlayerPacket(byte id, byte state)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(12));
            packet.Add(state);
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] StartMatchPacket()
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(13));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetPlayerIdPacket(byte id)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(14));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] EndMatchPacket()
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(15));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SendTitlePacket(string title, byte colorid)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(16));
            packet.Add(colorid);
            packet.AddRange(BuildStringForPacket(title));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetMatchTimePacket(int time)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(17));
            packet.AddRange(Converter.IntToBytes(time));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SendSoundPacket(byte id)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(18));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetHolidayPacket(byte id)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(19));
            packet.Add(id);
            return BuildPacket(packet.ToArray());
        }
        public static byte[] KickPlayerPacket(string reason)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(20));
            packet.AddRange(BuildStringForPacket(reason));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SendKeepAlivePacket()
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(21));
            return BuildPacket(packet.ToArray());
        }
        public static byte[] SetRolePlayerPacket(byte roleid, byte subroleid, byte playerid)
        {
            List<byte> packet = [];
            packet.AddRange(Converter.IntToBytes(22));
            packet.Add(roleid);
            packet.Add(subroleid);
            packet.Add(playerid);
            return BuildPacket(packet.ToArray());
        }
    }
    static byte[] BuildPacket(byte[] packet)
    {
        List<byte> packetbuild = [];
        packetbuild.AddRange(Converter.IntToBytes(packet.Length));
        packetbuild.AddRange(packet);
        return packetbuild.ToArray();
    }
    static byte[] BuildStringForPacket(string value)
    {
        byte[] bytes = Converter.StringToBytes(value);
        List<byte> stringdone = [];
        stringdone.AddRange(Converter.IntToBytes(bytes.Length));
        stringdone.AddRange(bytes);
        return stringdone.ToArray();
    }
}