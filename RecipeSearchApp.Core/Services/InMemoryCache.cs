using System;
using System.Collections.Generic;
using System.Linq;
using RecipeSearchApp.Core.Models;

namespace RecipeSearchApp.Core.Services
{
    public class InMemoryCache
    {
        private readonly Dictionary<int, CacheEntry> _cache = new();
        private readonly int _maxSize;
        private readonly object _lock = new();

        public InMemoryCache(int maxSize = 100) => _maxSize = maxSize;

        public void Set(int key, Recipe value)
        {
            lock (_lock)
            {
                if (_cache.Count >= _maxSize && !_cache.ContainsKey(key))
                {
                    var oldest = _cache.OrderBy(x => x.Value.LastAccessTime).FirstOrDefault();
                    if (oldest.Value != null) _cache.Remove(oldest.Key);
                }
                _cache[key] = new CacheEntry { Value = value, LastAccessTime = DateTime.Now };
            }
        }

        public Recipe? Get(int key)
        {
            lock (_lock)
            {
                if (!_cache.TryGetValue(key, out var entry)) return null;
                entry.LastAccessTime = DateTime.Now;
                entry.HitCount++;
                return entry.Value;
            }
        }

        public void Clear() { lock (_lock) _cache.Clear(); }

        public Dictionary<string, object> GetStatistics()
        {
            lock (_lock) return new Dictionary<string, object> {
                { "CachedItems", _cache.Count },
                { "TotalHits", _cache.Values.Sum(v => v.HitCount) }
            };
        }

        private class CacheEntry
        {
            public Recipe Value { get; set; } = null!;
            public DateTime LastAccessTime { get; set; }
            public int HitCount { get; set; }
        }
    }
}