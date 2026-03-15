using System.Collections;

namespace GZip.Collections;

public class SortedList<TKey, TValue> : IEnumerable<KeyValuePair<TKey, TValue>> {
    private List<KeyValuePair<TKey, TValue>> _items;
    private Comparer<TKey> _comparer;

    public SortedList(List<KeyValuePair<TKey, TValue>> items) {
        this._comparer = Comparer<TKey>.Default;
        this._items = items;
        this._items.Sort((a, b) => this._comparer.Compare(a.Key, b.Key));
    }

    public int Count => this._items.Count;

    public bool IsReadOnly => false;

    public void Insert(KeyValuePair<TKey, TValue> item) {
        for (var i = 0; i < this._items.Count(); i++) {
            if (this._comparer.Compare(item.Key, this._items[i].Key) >= 0) {
                this._items.Insert(i, item);
                return;
            }
        }

        this._items.Add(item);
    }

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator() {
        return this._items.GetEnumerator();
    }

    public KeyValuePair<TKey, TValue> RemoveAt(int index) {
        var item = this._items[index];
        this._items.RemoveAt(index);

        return item;
    }

    IEnumerator IEnumerable.GetEnumerator() {
        return _items.GetEnumerator();
    }
}
