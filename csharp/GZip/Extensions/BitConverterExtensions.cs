namespace GZip.Extensions;

public static class BitConverterExtensions {
    public static byte[] ToLEBytes(this uint value) {
        return BitConverter.GetBytes(value, Endianness.LittleEndian);
    }
}
