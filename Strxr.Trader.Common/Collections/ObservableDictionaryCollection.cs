using Strxr.Trader.Common.Interfaces;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Collections
{
    public class ObservableDictionaryCollection<T> : ObservableCollection<T> where T : IKeyProvider
    {
        private readonly Dictionary<string, int> _indexMap; // Maps key to index
        private readonly Dictionary<string, T> _keyValueMap; // Maps key to item
        private readonly Dictionary<int, string> _reverseIndexMap; // Maps index to key
        private readonly object _syncLock = new();

        public ObservableDictionaryCollection()
        {
            _indexMap = [];
            _reverseIndexMap = [];
            _keyValueMap = [];
        }

        protected override void InsertItem(int index, T item)
        {
            lock (_syncLock)
            {
                bool mapUpdateNeeded = index < Count;
                base.InsertItem(index, item);
                var key = item.GetKey();
                _keyValueMap[key] = item;
                if (mapUpdateNeeded)
                {
                    UpdateMaps(index);
                }
                else
                {
                    _indexMap[key] = index;
                    _reverseIndexMap[index] = key;
                }
            }
        }

        private void UpdateMaps(int startIndex)
        {
            lock (_syncLock)
            {
                for (int i = startIndex; i < Count; i++)
                {
                    var item = this[i];
                    var key = item.GetKey();
                    _reverseIndexMap[i] = key;
                    _indexMap[key] = i;
                }
            }
        }


        protected override void SetItem(int index, T item)
        {
            lock (_syncLock)
            {
                var oldItem = this[index];
                var oldKey = oldItem.GetKey();
                _indexMap.Remove(oldKey);
                _keyValueMap.Remove(oldKey);
                _reverseIndexMap.Remove(index);

                base.SetItem(index, item);

                var key = item.GetKey();
                _indexMap[key] = index;
                _keyValueMap[key] = item;
                _reverseIndexMap[index] = key;
            }
        }

        protected override void RemoveItem(int index)
        {
            lock (_syncLock)
            {
                var key = _reverseIndexMap[index];
                _indexMap.Remove(key);
                _keyValueMap.Remove(key);
                _reverseIndexMap.Remove(index);

                base.RemoveItem(index);
                RebuildMaps();
            }
        }

        protected override void ClearItems()
        {
            lock (_syncLock)
            {
                base.ClearItems();
                _indexMap.Clear();
                _keyValueMap.Clear();
                _reverseIndexMap.Clear();
            }
        }

        private void RebuildMaps()
        {
            lock (_syncLock)
            {
                _indexMap.Clear();
                _keyValueMap.Clear();
                _reverseIndexMap.Clear();
                for (int i = 0; i < Count; i++)
                {
                    var item = this[i];
                    var key = item.GetKey();
                    _reverseIndexMap[i] = key;
                    _indexMap[key] = i;
                    _keyValueMap[key] = item;
                }
            }
        }

        public bool TryGetIndex(string key, out int index)
        {
            lock (_syncLock)
            {
                if (_indexMap.ContainsKey(key))
                {
                    index = _indexMap[key];
                    return true;
                } 
                index = -1;
                return false;
            }
        }

        public bool TryGetKey(int index, out string? key)
        {
            lock (_syncLock)
            {
                return _reverseIndexMap.TryGetValue(index, out key);
            }
        }
        public bool TryGetItem(string key, out T? item)
        {
            lock (_syncLock)
            {
                return _keyValueMap.TryGetValue(key, out item);
            }
        }

        public T this[string key]
        {
            set
            {
                lock (_syncLock)
                {
                    if (_indexMap.ContainsKey(key))
                    {
                        var index = _indexMap[key];
                        SetItem(index, value);
                    }
                    else
                    {
                        Add(value);
                    }
                }
            }
        }
    }
}
