
using System.Runtime.InteropServices;

class Protocol
{
    public class Client
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct TransformPositionPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
            public bool teleport;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct TransformRotationPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float rotation;
            public bool teleport;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SwitchDisguisePlayerPacket
        {
            public int length; // Длина
            public int id;
            public bool switcher;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct KillPlayerPacket
        {
            public int length; // Длина
            public int id;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct LeaveServerPacket
        {
            public int length; // Длина
            public int id;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct JoinServerPacket
        {
            public int length; // Длина
            public int id;
            public int protocolversion;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct PlaceCameraPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct UseCameraPacket
        {
            public int length; // Длина
            public int id;
            public bool use;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct CloseDoorPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct KeepAlivePacket
        {
            public int length; // Длина
            public int id;
            public bool server;
        }
        public static TransformPositionPlayerPacket SendTransformPositionPlayerPacket(float x, float y, bool teleport)
        {
            TransformPositionPlayerPacket packet = new TransformPositionPlayerPacket();
            packet.length = 13;
            packet.id = 1;
            packet.x = x;
            packet.y = y;
            packet.teleport = teleport;
            return packet;
        }
        public static TransformRotationPlayerPacket SendTransformRotationPlayerPacket(float rotation, bool teleport)
        {
            TransformRotationPlayerPacket packet = new TransformRotationPlayerPacket();
            packet.length = 9;
            packet.id = 2;
            packet.rotation = rotation;
            packet.teleport = teleport;
            return packet;
        }
        public static SwitchDisguisePlayerPacket SendSwitchDisguisePlayerPacket(bool switcher)
        {
            SwitchDisguisePlayerPacket packet = new SwitchDisguisePlayerPacket();
            packet.length = 5;
            packet.id = 3;
            packet.switcher = switcher;
            return packet;
        }
        public static KillPlayerPacket SendKillPlayerPacket(byte id)
        {
            KillPlayerPacket packet = new KillPlayerPacket();
            packet.length = 5;
            packet.id = 4;
            packet.playerid = id;
            return packet;
        }
        public static LeaveServerPacket SendLeaveServerPacket()
        {
            LeaveServerPacket packet = new LeaveServerPacket();
            packet.length = 4;
            packet.id = 5;
            return packet;
        }
        public static JoinServerPacket SendJoinServerPacket(int version)
        {
            JoinServerPacket packet = new JoinServerPacket();
            packet.length = 8;
            packet.id = 6;
            packet.protocolversion = version;
            return packet;
        }
        public static PlaceCameraPacket SendPlaceCameraPacket(float x, float y)
        {
            PlaceCameraPacket packet = new PlaceCameraPacket();
            packet.length = 12;
            packet.id = 26;
            packet.x = x;
            packet.y = y;
            return packet;
        }
        public static UseCameraPacket SendUseCameraPacket(bool use)
        {
            UseCameraPacket packet = new UseCameraPacket();
            packet.length = 5;
            packet.id = 27;
            packet.use = use;
            return packet;
        }
        public static CloseDoorPacket SendCloseDoorPacket(float x, float y)
        {
            CloseDoorPacket packet = new CloseDoorPacket();
            packet.length = 12;
            packet.id = 28;
            packet.x = x;
            packet.y = y;
            return packet;
        }
        public static KeepAlivePacket SendKeepAlivePacket(bool server)
        {
            KeepAlivePacket packet = new KeepAlivePacket();
            packet.length = 5;
            packet.id = 7;
            packet.server = server;
            return packet;
        }
    }
    public class Server
    {
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InterpolateTransformPositionPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetTransformPositionPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InterpolateTransformRotationPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float rotation;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetTransformRotationPlayerPacket
        {
            public int length; // Длина
            public int id;
            public float rotation;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct DestroyPlayerPacket
        {
            public int length; // Длина
            public int id;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InstantiatePlayerPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
            public float rotation;
            public byte stateid;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetStatePlayerPacket
        {
            public int length; // Длина
            public int id;
            public byte stateid;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct StartMatchPacket
        {
            public int length; // Длина
            public int id;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetFirstDataPacket
        {
            public int length; // Длина
            public int id;
            public byte playerid;
            public bool matchstarted;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct EndMatchPacket
        {
            public int length; // Длина
            public int id;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct TitlePacket
        {
            public int length; // Длина
            public int id;
            public byte colorid;
            public byte symbolslength;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetMatchTimePacket
        {
            public int length; // Длина
            public int id;
            public int seconds;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SoundPacket
        {
            public int length; // Длина
            public int id;
            public byte soundid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetHolidayPacket
        {
            public int length; // Длина
            public int id;
            public byte holidayid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct KickPlayerPacket
        {
            public int length; // Длина
            public int id;
            public byte symbolslength;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct KeepAlivePacket
        {
            public int length; // Длина
            public int id;
            public bool server;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct SetRolePlayerPacket
        {
            public int length; // Длина
            public int id;
            public byte roleid;
            public byte rolesubid;
            public byte playerid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct InstantiateCreatedObjectPacket
        {
            public int length; // Длина
            public int id;
            public float x;
            public float y;
            public byte objectid;
            public byte objecttype;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct DestroyCreatedObjectPacket
        {
            public int length; // Длина
            public int id;
            public byte objectid;
        }
        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        public struct ClearCloseDoorCooldownPacket
        {
            public int length; // Длина
            public int id;
        }
        public static InterpolateTransformPositionPlayerPacket SendInterpolateTransformPositionPlayerPacket(byte id, float x, float y)
        {
            InterpolateTransformPositionPlayerPacket packet = new InterpolateTransformPositionPlayerPacket();
            packet.length = 13;
            packet.id = 8;
            packet.x = x;
            packet.y = y;
            packet.playerid = id;
            return packet;
        }
        public static SetTransformPositionPlayerPacket SendSetTransformPositionPlayerPacket(byte id, float x, float y)
        {
            SetTransformPositionPlayerPacket packet = new SetTransformPositionPlayerPacket();
            packet.length = 13;
            packet.id = 23;
            packet.x = x;
            packet.y = y;
            packet.playerid = id;
            return packet;
        }
        public static InterpolateTransformRotationPlayerPacket SendInterpolateTransformRotationPlayerPacket(byte id, float rotation)
        {
            InterpolateTransformRotationPlayerPacket packet = new InterpolateTransformRotationPlayerPacket();
            packet.length = 9;
            packet.id = 9;
            packet.rotation = rotation;
            packet.playerid = id;
            return packet;
        }
        public static SetTransformRotationPlayerPacket SendSetTransformRotationPlayerPacket(byte id, float rotation)
        {
            SetTransformRotationPlayerPacket packet = new SetTransformRotationPlayerPacket();
            packet.length = 9;
            packet.id = 26;
            packet.rotation = rotation;
            packet.playerid = id;
            return packet;
        }
        public static DestroyPlayerPacket SendDestroyPlayerPacket(byte id)
        {
            DestroyPlayerPacket packet = new DestroyPlayerPacket();
            packet.length = 5;
            packet.id = 10;
            packet.playerid = id;
            return packet;
        }
        public static InstantiatePlayerPacket SendInstantiatePlayerPacket(byte id, float x, float y, float rotation, byte state)
        {
            InstantiatePlayerPacket packet = new InstantiatePlayerPacket();
            packet.length = 18;
            packet.id = 11;
            packet.x = x;
            packet.y = y;
            packet.rotation = rotation;
            packet.stateid = state;
            packet.playerid = id;
            return packet;
        }
        public static SetStatePlayerPacket SendSetStatePlayerPacket(byte id, byte state)
        {
            SetStatePlayerPacket packet = new SetStatePlayerPacket();
            packet.length = 6;
            packet.id = 12;
            packet.stateid = state;
            packet.playerid = id;
            return packet;
        }
        public static StartMatchPacket SendStartMatchPacket()
        {
            StartMatchPacket packet = new StartMatchPacket();
            packet.length = 4;
            packet.id = 13;
            return packet;
        }
        public static SetFirstDataPacket SendSetFirstDataPacket(byte id, bool startedmatch)
        {
            SetFirstDataPacket packet = new SetFirstDataPacket();
            packet.length = 6;
            packet.id = 14;
            packet.playerid = id;
            packet.matchstarted = startedmatch;
            return packet;
        }
        public static EndMatchPacket SendEndMatchPacket()
        {
            EndMatchPacket packet = new EndMatchPacket();
            packet.length = 4;
            packet.id = 15;
            return packet;
        }
        public static TitlePacket SendTitlePacket(byte colorid)
        {
            TitlePacket packet = new TitlePacket();
            packet.length = 6;
            packet.id = 16;
            packet.colorid = colorid;
            return packet;
        }
        public static SetMatchTimePacket SendSetMatchTimePacket(int time)
        {
            SetMatchTimePacket packet = new SetMatchTimePacket();
            packet.length = 8;
            packet.id = 17;
            packet.seconds = time;
            return packet;
        }
        public static SoundPacket SendSoundPacket(byte id)
        {
            SoundPacket packet = new SoundPacket();
            packet.length = 5;
            packet.id = 18;
            packet.soundid = id;
            return packet;
        }
        public static SetHolidayPacket SendSetHolidayPacket(byte id)
        {
            SetHolidayPacket packet = new SetHolidayPacket();
            packet.length = 5;
            packet.id = 19;
            packet.holidayid = id;
            return packet;
        }
        public static KickPlayerPacket SendKickPlayerPacket()
        {
            KickPlayerPacket packet = new KickPlayerPacket();
            packet.length = 5;
            packet.id = 20;
            return packet;
        }
        public static SetRolePlayerPacket SendSetRolePlayerPacket(byte roleid, byte subroleid, byte playerid)
        {
            SetRolePlayerPacket packet = new SetRolePlayerPacket();
            packet.length = 7;
            packet.id = 22;
            packet.roleid = roleid;
            packet.rolesubid = subroleid;
            packet.playerid = playerid;
            return packet;
        }
        public static InstantiateCreatedObjectPacket SendInstantiateCreatedObjectPacket(float x, float y, byte id, byte type)
        {
            InstantiateCreatedObjectPacket packet = new InstantiateCreatedObjectPacket();
            packet.length = 14;
            packet.id = 24;
            packet.x = x;
            packet.y = y;
            packet.objectid = id;
            packet.objecttype = type;
            return packet;
        }
        public static DestroyCreatedObjectPacket SendDestroyCreatedObjectPacket(byte id)
        {
            DestroyCreatedObjectPacket packet = new DestroyCreatedObjectPacket();
            packet.length = 5;
            packet.id = 25;
            packet.objectid = id;
            return packet;
        }
        public static ClearCloseDoorCooldownPacket SendClearCloseDoorCooldownPacket()
        {
            ClearCloseDoorCooldownPacket packet = new ClearCloseDoorCooldownPacket();
            packet.length = 4;
            packet.id = 29;
            return packet;
        }
        public static KeepAlivePacket SendKeepAlivePacket(bool server)
        {
            KeepAlivePacket packet = new KeepAlivePacket();
            packet.length = 5;
            packet.id = 21;
            packet.server = server;
            return packet;
        }
    }
}