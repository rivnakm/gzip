using GZip.Huffman;

namespace GZip.Test.Huffman;

public class HuffmanCodeTest {
    [Test]
    [Arguments(0, 1, "0")]
    [Arguments(0b10, 3, "010")]
    public async Task ToString(uint value, uint length, string expected) {
        var actual = new HuffmanCode(value, length).ToString();
        await Assert.That(actual).IsEqualTo(expected);
    }
}
