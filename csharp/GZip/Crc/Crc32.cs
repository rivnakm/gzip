namespace GZip.Crc;

public class Crc32 {
    private const uint Generator = 0xEDB88320;

    private static readonly uint[] Table = CreateTable();

    private static uint[] CreateTable() {
        var table = new uint[256];
        for (uint i = 0; i < 256; i++) {
            uint crc = i;
            for (int j = 0; j < 8; j++) {
                crc = (crc & 1) != 0 ? (crc >> 1) ^ Generator : crc >> 1;
            }
            table[i] = crc;
        }
        return table;
    }

    private uint _crc = 0xFFFFFFFF;

    public uint Value => _crc ^ 0xFFFFFFFF;

    public void Update(byte b) {
        _crc = (_crc >> 8) ^ Table[(_crc ^ b) & 0xFF];
    }

    public void Update(ReadOnlySpan<byte> data) {
        foreach (byte b in data) {
            _crc = (_crc >> 8) ^ Table[(_crc ^ b) & 0xFF];
        }
    }

    public void Reset() {
        _crc = 0xFFFFFFFF;
    }

    public static uint Compute(ReadOnlySpan<byte> data) {
        var crc32 = new Crc32();
        crc32.Update(data);
        return crc32.Value;
    }
}
