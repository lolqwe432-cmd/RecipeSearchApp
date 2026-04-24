using System;
using System.Collections;

namespace RecipeSearchApp.Core.Services
{
    public class BloomFilter
    {
        private readonly BitArray _bits;
        private readonly int _hashFunctionCount;

        // Конструктор по умолчанию (целые числа)
        public BloomFilter(int size = 10000, int hashFunctionCount = 3)
        {
            int safeSize = size > 0 ? size : 10000;
            _bits = new BitArray(safeSize);
            _hashFunctionCount = hashFunctionCount;
        }

        // ДОБАВЛЕНО: Конструктор, принимающий вероятность (double), 
        // чтобы не было ошибки при вызове new BloomFilter(1000, 0.01)
        public BloomFilter(int capacity, double errorRate)
        {
            // Формулы для оптимального размера фильтра Блума
            int size = (int)(-capacity * Math.Log(errorRate) / Math.Pow(Math.Log(2), 2));
            int hashCount = (int)(size / capacity * Math.Log(2));

            int safeSize = size > 0 ? size : 10000;
            _bits = new BitArray(safeSize);
            _hashFunctionCount = hashCount > 0 ? hashCount : 3;
        }

        public void Add(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) return;
            var lowerItem = item.ToLowerInvariant();
            foreach (var hash in GetHashes(lowerItem))
            {
                _bits[hash] = true;
            }
        }

        public bool Contains(string item)
        {
            if (string.IsNullOrWhiteSpace(item)) return false;
            var lowerItem = item.ToLowerInvariant();
            foreach (var hash in GetHashes(lowerItem))
            {
                if (!_bits[hash]) return false;
            }
            return true;
        }

        private int[] GetHashes(string item)
        {
            var hashes = new int[_hashFunctionCount];
            var baseHash = item.GetHashCode();

            for (var i = 0; i < _hashFunctionCount; i++)
            {
                // Побитовая операция для генерации разных хешей
                long hash = (long)(baseHash ^ (i * 0x9E3779B9)) & 0x7FFFFFFF;
                hashes[i] = (int)(hash % _bits.Length);
            }
            return hashes;
        }

        public void Clear()
        {
            _bits.SetAll(false);
        }
    }
}