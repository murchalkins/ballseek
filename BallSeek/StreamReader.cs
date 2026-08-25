using System.Net.Sockets;
using System.Text;

class StreamReader
{
    public static int ReadInt(NetworkStream stream)
    {
        byte[] buffer = new byte[4];
        int totalReaded = 0;
        while (totalReaded < 4)
        {
            try
            {
                int bytesReaded = stream.Read(buffer, totalReaded, 4 - totalReaded);
                if(bytesReaded == 0)
                {
                    return 0;
                }
                totalReaded += bytesReaded;
            }
            catch
            {
                return 0;
            }
        }
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(buffer);
        }
        return BitConverter.ToInt32(buffer);
    }
    public static string ReadString(MemoryStream stream)
    {
        int length = ReadInt(stream);
        if(length > 29)
        {
            return "";
        }
        byte[] bytes = new byte[length];
        for(int i = 0; i < length; i++)
        {
            bytes[i] = (byte)stream.ReadByte();
        }
        return Encoding.UTF8.GetString(bytes);
    }
    public static int ReadInt(MemoryStream stream)
    {
        byte[] buffer = new byte[4];
        stream.Read(buffer, 0, 4);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(buffer);
        }
        return BitConverter.ToInt32(buffer);
    }
    public static float ReadFloat(MemoryStream stream)
    {
        byte[] buffer = new byte[4];
        stream.Read(buffer, 0, 4);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(buffer);
        }
        return BitConverter.ToSingle(buffer);
    }
}