namespace GZip;

public static class BitConverter {
    private static readonly Endianness NativeEndianness = System.BitConverter.IsLittleEndian ? Endianness.LittleEndian : Endianness.BigEndian;

    public static byte[] GetBytes(uint value, Endianness endianness) {
        if (endianness is Endianness.NativeEndian) {
            endianness = NativeEndianness;
        }

        var result = new byte[sizeof(uint)];
        if (endianness is Endianness.LittleEndian) {
            for (var i = 0; i < sizeof(uint); i++) {
                result[i] = (byte)(value & 0xFF);
                value >>= 8;
            }
        }
        else {
            for (var i = sizeof(uint) - 1; i >= 0; i--) {
                result[i] = (byte)(value & 0xFF);
                value >>= 8;
            }
        }
        return result;
    }
}
