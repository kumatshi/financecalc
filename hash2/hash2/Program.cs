using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace hash2
{
    internal class HashNode<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }
        public HashNode<TKey, TValue> Next { get; set; }
        public HashNode(TKey key, TValue value)
        {
            Key = key;
            Value = value;
            Next = null;
        }
    }

    internal class ShashTable<TKey, TValue>
    {
        private HashNode<TKey, TValue>[] buckets;
        private int capacity;

        public ShashTable(int size)
        {
            capacity = size;
            buckets = new HashNode<TKey, TValue>[capacity];
        }

        private int GetHash(TKey key)
        {
            return Math.Abs(key.GetHashCode()) % capacity;
        }

        public void Insert(TKey key, TValue value)
        {
            int index = GetHash(key);
            HashNode<TKey, TValue> newNode = new HashNode<TKey, TValue>(key, value);
            if (buckets[index] == null)
            {
                buckets[index] = newNode;
            }
            else
            {
                HashNode<TKey, TValue> current = buckets[index];
                while (current.Next != null && !current.Key.Equals(key))
                {
                    current = current.Next;
                }
                if (current.Key.Equals(key))
                {
                    current.Value = value;
                }
                else
                {
                    current.Next = newNode;
                }
            }
        }

        public TValue Get(TKey key)
        {
            int index = GetHash(key);
            HashNode<TKey, TValue> current = buckets[index];
            while (current != null)
            {
                if (current.Key.Equals(key))
                {
                    return current.Value;
                }
                current = current.Next;
            }
            throw new KeyNotFoundException("Ключ не найден");
        }
    }

    internal class Program
    {
        private static void Main(string[] args)
        {
            const int dataSize = 100000; 
            const int hashTableSize = 100000; 

            
            var array = new KeyValuePair<string, int>[dataSize];
            var hashTable = new ShashTable<string, int>(hashTableSize);

            
            Random random = new Random();
            for (int i = 0; i < dataSize; i++)
            {
                string key = $"Key{i}";
                int value = random.Next(1, 100000);
                array[i] = new KeyValuePair<string, int>(key, value);
                hashTable.Insert(key, value);
            }

            
            string[] uniqueKeys = { "UniKey1", "UniKey2", "UniKey3", "UniKey4", "UniKey5" };
            for (int i = 0; i < uniqueKeys.Length; i++)
            {
                array[i] = new KeyValuePair<string, int>(uniqueKeys[i], i + 1);
                hashTable.Insert(uniqueKeys[i], i + 1);
            }

            string notExistKey = "NotExistKey";

            Console.WriteLine("Поиск существующих ключей...");
            Stopwatch stopwatch = Stopwatch.StartNew();
            foreach (string key in uniqueKeys)
            {
                foreach (var pair in array)
                {
                    if (pair.Key == key)
                    {
                        break;
                    }
                }
            }
            stopwatch.Stop();
            Console.WriteLine($"Время поиска в массиве: {stopwatch.Elapsed.TotalMilliseconds} ms");

            stopwatch.Restart();
            foreach (string key in uniqueKeys)
            {
                hashTable.Get(key);
            }
            stopwatch.Stop();
            Console.WriteLine($"Время поиска в хэш-таблице: {stopwatch.Elapsed.TotalMilliseconds} ms");

            Console.WriteLine("Поиск отсутствующего ключа...");
            stopwatch.Restart();
            try
            {
                foreach (var pair in array)
                {
                    if (pair.Key == notExistKey)
                    {
                        break;
                    }
                }
            }
            catch { }
            stopwatch.Stop();
            Console.WriteLine($"Время поиска отсутствующего ключа в массиве: {stopwatch.Elapsed.TotalMilliseconds} ms");

            stopwatch.Restart();
            try
            {
                hashTable.Get(notExistKey);
            }
            catch (KeyNotFoundException) { }
            stopwatch.Stop();
            Console.WriteLine($"Время поиска отсутствующего ключа в хэш-таблице: {stopwatch.Elapsed.TotalMilliseconds} ms");
        }
    }
}
