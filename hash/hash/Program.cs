namespace hash;
public class Program
{
    public static void Main(string[] args)
    {
        int dataSize = 100000;
        var random = new Random();
        var hashTable = new HashTable<string, int>(dataSize);
        var array = new (string Key, int Value)[dataSize];

        // Генерация данных
        for (int i = 0; i < dataSize; i++)
        {
            string key = $"Key{i}";
            int value = random.Next(1, 1000000);
            array[i] = (key, value);
            hashTable.Insert(key, value);
        }

        // Уникальные ключи для поиска
        string[] uniqueKeys = { "UniKey1", "UniKey2", "UniKey3", "UniKey4", "UniKey5" };
        foreach (var uniqueKey in uniqueKeys)
        {
            hashTable.Insert(uniqueKey, random.Next(1, 1000000));
        }

        string notExistKey = "NotExistKey";

        // Поиск в массиве
        var watchArray = System.Diagnostics.Stopwatch.StartNew();
        foreach (var uniqueKey in uniqueKeys)
        {
            foreach (var item in array)
            {
                if (item.Key == uniqueKey)
                {
                    break;
                }
            }
        }
        watchArray.Stop();

        // Поиск в хеш-таблице
        var watchHashTable = System.Diagnostics.Stopwatch.StartNew();
        foreach (var uniqueKey in uniqueKeys)
        {
            hashTable.Search(uniqueKey);
        }
        watchHashTable.Stop();

        // Проверка отсутствующего ключа
        watchArray.Restart();
        foreach (var item in array)
        {
            if (item.Key == notExistKey)
            {
                break;
            }
        }
        watchArray.Stop();

        watchHashTable.Restart();
        hashTable.Search(notExistKey);
        watchHashTable.Stop();

        // Вывод результатов
        Console.WriteLine($"Время поиска в массиве (существующие ключи): {watchArray.ElapsedMilliseconds} ms");
        Console.WriteLine($"Время поиска в хеш-таблице (существующие ключи): {watchHashTable.ElapsedMilliseconds} ms");

        Console.WriteLine($"Время поиска в массиве (отсутствующий ключ): {watchArray.ElapsedMilliseconds} ms");
        Console.WriteLine($"Время поиска в хеш-таблице (отсутствующий ключ): {watchHashTable.ElapsedMilliseconds} ms");
    }
    // Узел хеш-таблицы
    public class HashNode<K, V>
    {
        public K Key { get; set; }
        public V Value { get; set; }
        public HashNode<K, V>? Next { get; set; } // Для обработки коллизий методом цепочек

        public HashNode(K key, V value)
        {
            Key = key;
            Value = value;
            Next = null;
        }
    }

    // Хеш-таблица
    public class HashTable<K, V>
    {
        private readonly int _capacity;
        private readonly LinkedList<HashNode<K, V>>[] _buckets;

        public HashTable(int capacity)
        {
            _capacity = capacity;
            _buckets = new LinkedList<HashNode<K, V>>[capacity];
        }

        // Хеш-функция
        private int GetBucketIndex(K key)
        {
            return Math.Abs(key.GetHashCode()) % _capacity;
        }

        // Метод вставки элемента
        public void Insert(K key, V value)
        {
            int bucketIndex = GetBucketIndex(key);
            if (_buckets[bucketIndex] == null)
            {
                _buckets[bucketIndex] = new LinkedList<HashNode<K, V>>();
            }

            foreach (var node in _buckets[bucketIndex])
            {
                if (node.Key.Equals(key))
                {
                    node.Value = value; // Обновление значения
                    return;
                }
            }

            _buckets[bucketIndex].AddLast(new HashNode<K, V>(key, value));
        }

        // Метод поиска элемента
        public V? Search(K key)
        {
            int bucketIndex = GetBucketIndex(key);
            if (_buckets[bucketIndex] == null)
            {
                return default;
            }

            foreach (var node in _buckets[bucketIndex])
            {
                if (node.Key.Equals(key))
                {
                    return node.Value;
                }
            }

            return default;
        }

        // Метод удаления элемента
        public bool Delete(K key)
        {
            int bucketIndex = GetBucketIndex(key);
            if (_buckets[bucketIndex] == null)
            {
                return false;
            }

            var node = _buckets[bucketIndex].First;
            while (node != null)
            {
                if (node.Value.Key.Equals(key))
                {
                    _buckets[bucketIndex].Remove(node);
                    return true;
                }
                node = node.Next;
            }

            return false;
        }
    }

}
