using GZip.Crc;

namespace GZip.Test;

public class Crc32Test {
    [Test]
    public async Task Compute_CheckValue() {
        var data = "123456789"u8;
        var crc = Crc32.Compute(data);
        await Assert.That(crc).IsEqualTo(0xCBF43926u);
    }

    [Test]
    public async Task Compute_Empty() {
        var crc = Crc32.Compute([]);
        await Assert.That(crc).IsEqualTo(0x00000000u);
    }

    [Test]
    public async Task Update_Incremental_MatchesBulk() {
        var data = "Hello, world!"u8;
        var expected = Crc32.Compute(data);

        var crc32 = new Crc32();
        foreach (byte b in data) {
            crc32.Update(b);
        }

        await Assert.That(crc32.Value).IsEqualTo(expected);
    }
}
