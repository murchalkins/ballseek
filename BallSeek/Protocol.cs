using static Protocol;

class Protocol
{
    public class Client
    {
        public static byte[] SendTransformPositionPlayerPacket(float x, float y, bool teleport)
        {
            byte[] packet = new byte[13];
            Converter.IntToBytes(1).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            packet[12] = Converter.BoolToByte(teleport);
            return BuildPacket(packet);
        }
        public static byte[] SendTransformRotationPlayerPacket(float rotation, bool teleport)
        {
            byte[] packet = new byte[9];
            Converter.IntToBytes(2).CopyTo(packet, 0);
            Converter.FloatToBytes(rotation).CopyTo(packet, 4);
            packet[8] = Converter.BoolToByte(teleport);
            return BuildPacket(packet);
        }
        public static byte[] SwitchDisguisePlayerPacket(bool switcher)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(3).CopyTo(packet, 0);
            packet[4] = Converter.BoolToByte(switcher);
            return BuildPacket(packet);
        }
        public static byte[] KillPlayerPacket(byte id)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(4).CopyTo(packet, 0);
            packet[4] = id;
            return BuildPacket(packet);
        }
        public static byte[] LeaveServerPacket()
        {
            byte[] packet = new byte[4];
            Converter.IntToBytes(5).CopyTo(packet, 0);
            return BuildPacket(packet);
        }
        public static byte[] JoinServerPacket(int version)
        {
            byte[] packet = new byte[8];
            Converter.IntToBytes(6).CopyTo(packet, 0);
            Converter.IntToBytes(version).CopyTo(packet, 4);
            return BuildPacket(packet);
        }
        public static byte[] PlaceCameraPacket(float x, float y)
        {
            byte[] packet = new byte[12];
            Converter.IntToBytes(26).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            return BuildPacket(packet);
        }
        public static byte[] UseCameraPacket(bool use)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(27).CopyTo(packet, 0);
            packet[4] = Converter.BoolToByte(use);
            return BuildPacket(packet);
        }
        public static byte[] CloseDoorPacket(float x, float y)
        {
            byte[] packet = new byte[12];
            Converter.IntToBytes(28).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            return BuildPacket(packet);
        }
        public static byte[] SendKeepAlivePacket(bool server)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(7).CopyTo(packet, 0);
            packet[4] = Converter.BoolToByte(server);
            return BuildPacket(packet);
        }
    }
    public class Server
    {
        public static byte[] InterpolateTransformPositionPlayerPacket(byte id, float x, float y)
        {
            byte[] packet = new byte[13];
            Converter.IntToBytes(8).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            packet[12] = id;
            return BuildPacket(packet);
        }
        public static byte[] SetTransformPositionPlayerPacket(byte id, float x, float y)
        {
            byte[] packet = new byte[13];
            Converter.IntToBytes(23).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            packet[12] = id;
            return BuildPacket(packet);
        }
        public static byte[] InterpolateTransformRotationPlayerPacket(byte id, float rotation)
        {
            byte[] packet = new byte[9];
            Converter.IntToBytes(9).CopyTo(packet, 0);
            Converter.FloatToBytes(rotation).CopyTo(packet, 4);
            packet[8] = id;
            return BuildPacket(packet);
        }
        public static byte[] SetTransformRotationPlayerPacket(byte id, float rotation)
        {
            byte[] packet = new byte[9];
            Converter.IntToBytes(26).CopyTo(packet, 0);
            Converter.FloatToBytes(rotation).CopyTo(packet, 4);
            packet[8] = id;
            return BuildPacket(packet);
        }
        public static byte[] DestroyPlayerPacket(byte id)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(10).CopyTo(packet, 0);
            packet[4] = id;
            return BuildPacket(packet);
        }
        public static byte[] InstantiatePlayerPacket(byte id, float x, float y, float rotation, byte state)
        {
            byte[] packet = new byte[18];
            Converter.IntToBytes(11).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            Converter.FloatToBytes(rotation).CopyTo(packet, 12);
            packet[16] = state;
            packet[17] = id;
            return BuildPacket(packet);
        }
        public static byte[] SetStatePlayerPacket(byte id, byte state)
        {
            byte[] packet = new byte[6];
            Converter.IntToBytes(12).CopyTo(packet, 0);
            packet[4] = state;
            packet[5] = id;
            return BuildPacket(packet);
        }
        public static byte[] StartMatchPacket()
        {
            byte[] packet = new byte[4];
            Converter.IntToBytes(13).CopyTo(packet, 0);
            return BuildPacket(packet);
        }
        public static byte[] SetFirstDataPacket(byte id, bool startedmatch)
        {
            byte[] packet = new byte[6];
            Converter.IntToBytes(14).CopyTo(packet, 0);
            packet[4] = id;
            packet[5] = Converter.BoolToByte(startedmatch);
            return BuildPacket(packet);
        }
        public static byte[] EndMatchPacket()
        {
            byte[] packet = new byte[4];
            Converter.IntToBytes(15).CopyTo(packet, 0);
            return BuildPacket(packet);
        }
        public static byte[] SendTitlePacket(string title, byte colorid)
        {
            byte[] stringarray = BuildStringForPacket(title);
            byte[] packet = new byte[5 + stringarray.Length];
            Converter.IntToBytes(16).CopyTo(packet, 0);
            packet[4] = colorid;
            stringarray.CopyTo(packet, 5);
            return BuildPacket(packet);
        }
        public static byte[] SetMatchTimePacket(int time)
        {
            byte[] packet = new byte[8];
            Converter.IntToBytes(17).CopyTo(packet, 0);
            Converter.IntToBytes(time).CopyTo(packet, 4);
            return BuildPacket(packet);
        }
        public static byte[] SendSoundPacket(byte id)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(18).CopyTo(packet, 0);
            packet[4] = id;
            return BuildPacket(packet);
        }
        public static byte[] SetHolidayPacket(byte id)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(19).CopyTo(packet, 0);
            packet[4] = id;
            return BuildPacket(packet);
        }
        public static byte[] KickPlayerPacket(string reason)
        {
            byte[] stringarray = BuildStringForPacket(reason);
            byte[] packet = new byte[4 + stringarray.Length];
            Converter.IntToBytes(20).CopyTo(packet, 0);
            stringarray.CopyTo(packet, 4);
            return BuildPacket(packet);
        }
        public static byte[] SetRolePlayerPacket(byte roleid, byte subroleid, byte playerid)
        {
            byte[] packet = new byte[7];
            Converter.IntToBytes(22).CopyTo(packet, 0);
            packet[4] = roleid;
            packet[5] = subroleid;
            packet[6] = playerid;
            return BuildPacket(packet);
        }
        public static byte[] InstantiateCreatedObjectPacket(float x, float y, byte id, byte type)
        {
            byte[] packet = new byte[14];
            Converter.IntToBytes(24).CopyTo(packet, 0);
            Converter.FloatToBytes(x).CopyTo(packet, 4);
            Converter.FloatToBytes(y).CopyTo(packet, 8);
            packet[12] = id;
            packet[13] = type;
            return BuildPacket(packet);
        }
        public static byte[] DestroyCreatedObjectPacket(byte id)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(25).CopyTo(packet, 0);
            packet[4] = id;
            return BuildPacket(packet);
        }
        public static byte[] ClearCloseDoorCooldownPacket()
        {
            byte[] packet = new byte[4];
            Converter.IntToBytes(29).CopyTo(packet, 0);
            return BuildPacket(packet);
        }
        public static byte[] SendKeepAlivePacket(bool server)
        {
            byte[] packet = new byte[5];
            Converter.IntToBytes(21).CopyTo(packet, 0);
            packet[4] = Converter.BoolToByte(server);
            return BuildPacket(packet);
        }
    }
    static byte[] BuildPacket(byte[] packet)
    {
        byte[] packets = new byte[packet.Length + 4];
        Converter.IntToBytes(packet.Length).CopyTo(packets, 0);
        packet.CopyTo(packets, 4);
        return packets;
    }
    static byte[] BuildStringForPacket(string value)
    {
        byte[] byteschars = Converter.StringToBytes(value);
        byte[] packets = new byte[byteschars.Length + 4];
        Converter.IntToBytes(byteschars.Length).CopyTo(packets, 0);
        byteschars.CopyTo(packets, 4);
        return packets;
    }
}