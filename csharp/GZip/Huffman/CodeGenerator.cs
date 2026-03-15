namespace GZip.Huffman;

public static class CodeGenerator {
    public static Dictionary<T, HuffmanCode> Generate<T>(Dictionary<T, uint> frequencies) where T : notnull {
        if (frequencies.Count() == 0) {
            // TODO: should this throw?
            return new Dictionary<T, HuffmanCode>();
        }

        var work = new GZip.Collections.SortedList<uint, Node<T>>(frequencies.Select(pair => new KeyValuePair<uint, Node<T>>(pair.Value, new Node<T>(pair.Key))).ToList());

        while (work.Count() > 1) {
            var right = work.RemoveAt(0);
            var left = work.RemoveAt(0);

            var weight = left.Key + right.Key;
            var node = new Node<T>(left.Value, right.Value);
            work.Insert(new KeyValuePair<uint, Node<T>>(weight, node));
        }

        var root = work.Single().Value;
        var depths = CalcDepths(root).ToList();

        var blCount = depths
            .Select(tup => tup.Item2)
            .CountBy(len => len)
            .OrderBy(pair => pair.Key)
            .Select(pair => pair.Value)
            .Prepend(0)
            .Select(Convert.ToUInt32)
            .ToList();

        var code = 0U;
        var nextCode = new List<uint>(Enumerable.Repeat(0U, blCount.Count));
        for (var bits = 1; bits < blCount.Count; bits++) {
            code = (code + blCount[bits - 1]) << 1;
            nextCode[bits] = code;
        }

        var result = new Dictionary<T, HuffmanCode>();
        foreach (var (sym, len) in depths) {
            if (len != 0) {
                result[sym] = new HuffmanCode(nextCode[(int)len], len);
                nextCode[(int)len]++;
            }
        }

        return result;
    }

    private static IEnumerable<(T, uint)> CalcDepths<T>(Node<T> node, uint depth = 0U) {
        if (node.Kind == Node<T>.NodeKind.Branch) {
            return CalcDepths(node.Left!, depth + 1)
            .Concat(CalcDepths(node.Right!, depth + 1));
        }
        else {
            return new List<(T, uint)>(1) { (node.Symbol!, depth) };
        }
    }
}
