namespace GZip.Test;

public class BitConverterTest {
    [Test]
    [Arguments(0xDEADBEEFu, Endianness.LittleEndian, 0xEF, 0xBE, 0xAD, 0xDE)]
    [Arguments(0xDEADBEEFu, Endianness.BigEndian, 0xDE, 0xAD, 0xBE, 0xEF)]
    public async Task GetBytes_UInt32(uint value, Endianness endianness, byte d0, byte d1, byte d2, byte d3) {
        var bytes = BitConverter.GetBytes(value, endianness);

        using (Assert.Multiple()) {
            await Assert.That(bytes[0]).IsEqualTo(d0);
            await Assert.That(bytes[1]).IsEqualTo(d1);
            await Assert.That(bytes[2]).IsEqualTo(d2);
            await Assert.That(bytes[3]).IsEqualTo(d3);
        }
    }
}
