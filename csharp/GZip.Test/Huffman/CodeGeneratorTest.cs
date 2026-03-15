using GZip.Huffman;

namespace GZip.Test.Huffman;

public class CodeGeneratorTest {
    [Test]
    public async Task Generate() {
        var freqs = new Dictionary<char, uint> {
            {'A', 3},
            {'B', 4},
            {'C', 2},
            {'D', 1},
        };

        var result = CodeGenerator.Generate(freqs);

        await Assert.That(result.Count).IsEqualTo(freqs.Count);

        /*
         * A: 10
         * B: 0
         * C: 110
         * D: 111
         */
        using var _ = Assert.Multiple();
        await Assert.That(result['A'])
            .Member(c => c.Value, v => v.IsEqualTo(0b10U))
            .And.Member(c => c.Length, l => l.IsEqualTo(2U));
        await Assert.That(result['B'])
            .Member(c => c.Value, v => v.IsEqualTo(0U))
            .And.Member(c => c.Length, l => l.IsEqualTo(1U));
        await Assert.That(result['C'])
            .Member(c => c.Value, v => v.IsEqualTo(0b110U))
            .And.Member(c => c.Length, l => l.IsEqualTo(3U));
        await Assert.That(result['D'])
            .Member(c => c.Value, v => v.IsEqualTo(0b111U))
            .And.Member(c => c.Length, l => l.IsEqualTo(3U));
    }
}
