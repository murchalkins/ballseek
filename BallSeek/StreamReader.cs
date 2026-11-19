using System.Net.Sockets;
using System.Text;

class StreamReader
{
    public static int ReadInt(NetworkStream stream)
    {
        Span<byte> buffer = stackalloc byte[4];
        int totalReaded = 0;
        while (totalReaded < 4)
        {
           int bytesReaded = stream.Read(buffer.Slice(totalReaded, 4 - totalReaded));
            if (bytesReaded == 0) return -1;
           totalReaded += bytesReaded;
        }
        return BitConverter.ToInt32(buffer);
    }
    public static string ReadString(MemoryStream stream, int length)
    {
        if(length > 100) // Думаю, 50 символов
        {
            return "";
        }
        Span<byte> bytes = stackalloc byte[length];
        for(int i = 0; i < length; i++)
        {
            bytes[i] = (byte)stream.ReadByte();
        }
        return Encoding.Unicode.GetString(bytes);
    }
    public static int ReadInt(MemoryStream stream)
    {
        Span<byte> buffer = stackalloc byte[4];
        stream.Read(buffer);
        return BitConverter.ToInt32(buffer);
    }
    public static float ReadFloat(MemoryStream stream)
    {
        Span<byte> buffer = stackalloc byte[4];
        stream.Read(buffer);
        return BitConverter.ToSingle(buffer);
    }
    public static bool ReadBool(MemoryStream stream)
    {
        return stream.ReadByte() == 1;
    }
}