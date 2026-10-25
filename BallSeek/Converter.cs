using System.Text;

class Converter
{
    public static byte[] IntToBytes(int value)
    {
        byte[] array = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(array);
        }
        return array;
    }
    public static byte[] FloatToBytes(float value)
    {
        byte[] array = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(array);
        }
        return array;
    }
    public static byte[] UIntToBytes(uint value)
    {
        byte[] array = BitConverter.GetBytes(value);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(array);
        }
        return array;
    }
    public static byte[] StringToBytes(string value)
    {
        return Encoding.UTF8.GetBytes(value);
    }
    public static byte BoolToByte(bool value)
    {
        return value ? (byte)1 : (byte)0;
    }
}