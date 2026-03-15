namespace GZip.Huffman;

public readonly record struct HuffmanCode(uint Value, uint Length) {
    public override string ToString() {
        var binStr = Convert.ToString(this.Value, 2);
        if (binStr.Length < this.Length) {
            return new string('0', (int)this.Length - binStr.Length) + binStr;
        }
        return binStr;
    }
}
