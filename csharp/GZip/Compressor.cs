using GZip.Crc;
using GZip.Extensions;

namespace GZip;

public class Compressor {
    public class Metadata {
        public DateTime? Modified { get; set; }
    }

    private const byte CompressionMethodDeflate = 8;
    private readonly Stream _input;
    private readonly Stream _output;
    private readonly Metadata _metadata;
    private GZipFlags _flags;
    private GZipExtraFlags _extraFlags;
    private GZipOSId _osId;
    private Crc32 _crc;
    private uint _size;

    private Compressor(Stream input, Stream output, Metadata metadata) {
        this._input = input;
        this._output = output;
        this._metadata = metadata;
        this._crc = new Crc32();

#if _UNIX
        this._osId = GZipOSId.Unix;
#elif _WINDOWS
        this._osId = GZipOSId.Ntfs;
#endif
    }

    public static void Compress(Stream input, Stream output, Metadata metadata) {
        (new Compressor(input, output, metadata)).Compress();
    }

    private void Compress() {
        this.WriteHeader();
        this.WriteData();
        this.WriteTrailer();
    }

    private void WriteHeader() {
        // gzip header
        this.WriteMagic();

        // compression method
        this.Write(CompressionMethodDeflate);

        // flags
        this.Write((byte)this._flags);

        // mtime
        if (this._metadata.Modified is { } mtime) {
            this.Write(((uint)new DateTimeOffset(mtime).ToUnixTimeSeconds()).ToLEBytes());
        }
        else {
            this.Write(0);
        }

        // extra flags
        this.Write((byte)this._extraFlags);

        this.WriteExtra();
        this.WriteName();
        this.WriteComment();
        this.WriteCrc();
    }

    private void WriteData() {
        throw new NotImplementedException();
    }

    private void WriteTrailer() {
        this.Write(this._crc.Value.ToLEBytes());
        this.Write(this._size.ToLEBytes());
    }


    // Q: do these simple write methods get inlined?
    private void WriteMagic() {
        this.Write([0x1F, 0x8B]);
    }

    private void WriteExtra() {
        if (!this._flags.HasFlag(GZipFlags.Extra)) {
            return;
        }

        throw new NotImplementedException("Implement WriteExtra()");
    }

    private void WriteName() {
        if (!this._flags.HasFlag(GZipFlags.Name)) {
            return;
        }

        throw new NotImplementedException("Implement WriteName()");
    }

    private void WriteComment() {
        if (!this._flags.HasFlag(GZipFlags.Comment)) {
            return;
        }

        throw new NotImplementedException("Implement WriteComment()");
    }

    private void WriteCrc() {
        if (!this._flags.HasFlag(GZipFlags.HeaderCrc)) {
            return;
        }

        throw new NotImplementedException("Implement WriteCrc()");
    }

    private void Write(byte b) {
        this._output.WriteByte(b);
    }

    private void Write(ReadOnlySpan<byte> span) {
        this._output.Write(span);
    }

    private void Write(byte[] buffer, int offset, int count) {
        this._output.Write(buffer, offset, count);
    }
}
