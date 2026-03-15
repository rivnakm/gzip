namespace GZip;

[Flags]
public enum GZipFlags : byte {
    Text = 1,
    HeaderCrc = 2,
    Extra = 4,
    Name = 8,
    Comment = 16
}
