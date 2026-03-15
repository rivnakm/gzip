namespace GZip.Deflate;

public class BitWriter {
    private readonly Stream _stream;
    private uint _bitPosition;
    private byte _buffer;

    public BitWriter(Stream stream) {
        this._stream = stream;
    }

    public void Flush() {
        this._stream.WriteByte(this._buffer);
    }
}
