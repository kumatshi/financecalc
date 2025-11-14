using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TextProcessingLegacy
{
    public class UltraTextHelper
    {

        public Dictionary<string, int> DoAll(string p1)
        {
            var res = new Dictionary<string, int>();

            // Подсчет слов (примитивный, без учета пунктуации)
            string[] w = p1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            res.Add("words", w.Length);

            // Поиск самого длинного слова
            string lw = "";
            for (int i = 0; i < w.Length; i++)
            {
                if (w[i].Length > lw.Length)
                {
                    lw = w[i];
                }
            }
            res.Add("longest", lw.Length); // Сохраняем только длину - запутанно!

            // Частота символов (неполная реализация)
            var freq = new Dictionary<char, int>();
            foreach (char c in p1.ToLower()) // Магическое действие .ToLower()
            {
                if (char.IsWhiteSpace(c)) continue; // Скрытое бизнес-правило
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq.Add(c, 1);
            }
            // freq нигде не используется - мертвый код!

            return res; // Возвращает непонятный словарь
        }

        // Дублирующий метод для частоты символов
        // Нарушение: Копипаста программирование
        public void CharCount(string text)
        {
            var d = new Dictionary<char, int>();
            foreach (char c in text.ToLower())
            {
                if (char.IsWhiteSpace(c)) continue;
                if (d.ContainsKey(c))
                    d[c]++;
                else
                    d.Add(c, 1);
            }

            // Просто выводит в консоль - бесполезно для библиотеки!
            foreach (var kvp in d)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
            }
        }

        // ========== МОДУЛЬ 2: ФОРМАТИРОВЩИК ТЕКСТА ==========

        // Нарушение: Дублирование кода с FixSpaces
        // Нарушение: "Ментальное отображение" (s, b, i)
        public string RemoveExtraSpaces(string s)
        {
            StringBuilder b = new StringBuilder();
            bool lastWasSpace = false;
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] == ' ')
                {
                    if (!lastWasSpace)
                    {
                        b.Append(s[i]);
                        lastWasSpace = true;
                    }
                }
                else
                {
                    b.Append(s[i]);
                    lastWasSpace = false;
                }
            }
            return b.ToString().Trim(); // Trim - скрытое поведение
        }

        // Тот же функционал, но по-другому - еще одно дублирование!
        public string FixSpaces(string input)
        {
            return string.Join(" ", input.Split(new char[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries));
        }

        // Нарушение: Магические числа (0, 1, 2)
        // Нарушение: Слишком простые имена параметров
        public string ChangeCase(string t, int m)
        {
            switch (m)
            {
                case 0: return t.ToLower();
                case 1: return t.ToUpper();
                case 2: return "not implemented"; // Внезапно не реализовано!
                default: return t;
            }
        }

        // Нарушение: Слишком длинный метод (более 50 строк)
        // Нарушение: Сложная логика с магическими числами
        // Нарушение: Плохие имена переменных
        public string AlignText(string input, int width)
        {
            if (string.IsNullOrEmpty(input)) return input;

            // Дублирование логики разбивки на слова
            string[] words = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0) return string.Empty;

            StringBuilder result = new StringBuilder();
            StringBuilder line = new StringBuilder();
            int currentLineLength = 0;

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];

                // Сложное условие с магической логикой
                if (currentLineLength + word.Length + (currentLineLength > 0 ? 1 : 0) <= width)
                {
                    if (currentLineLength > 0)
                    {
                        line.Append(' ');
                        currentLineLength++;
                    }
                    line.Append(word);
                    currentLineLength += word.Length;
                }
                else
                {
                    if (line.Length > 0)
                    {
                        // Примитивное выравнивание (только пробелы в конце)
                        while (line.Length < width)
                        {
                            line.Append(' ');
                        }
                        result.AppendLine(line.ToString());
                    }
                    line.Clear();
                    line.Append(word);
                    currentLineLength = word.Length;
                }
            }

            if (line.Length > 0)
            {
                // Последняя строка не выравнивается - неконсистентно!
                result.Append(line);
            }
            return result.ToString();
        }

        // "Божественная функция" - пытается делать всё
        public string ProcessEverything(string text, int operation)
        {
            string result = text;

            // Магические числа вместо enum
            if (operation == 1) result = RemoveExtraSpaces(text);
            else if (operation == 2) result = ChangeCase(text, 0);
            else if (operation == 3) result = ChangeCase(text, 1);
            else if (operation == 4) result = AlignText(text, 50); // Магическое число 50

            // Непонятный побочный эффект
            DoAll(text);

            return result;
        }

        // Нарушение: Цепочка вызовов (Train Wreck)
        public string GetFirstWordUpper(string text)
        {
            if (text != null && text.Length > 0 && text.Split(' ').Length > 0)
            {
                return text.Split(' ')[0].ToUpper();
            }
            return "";
        }
    }

    // Нарушение SRP: Класс делает слишком много
    public class TextManager
    {
        private UltraTextHelper helper = new UltraTextHelper();

        public void ProcessText(string text)
        {
            // Смешивание ответственностей
            helper.DoAll(text);
            helper.CharCount(text);
            var cleaned = helper.RemoveExtraSpaces(text);
            var aligned = helper.AlignText(cleaned, 80); // Магическое число
            Console.WriteLine(aligned);
        }

        // Жесткая связность
        public void SaveAndProcess(string text)
        {
            // Предположим, что это сохранение в базу
            Console.WriteLine("Saving to database...");

            // И обработка - нарушение SRP
            ProcessText(text);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Text Processing Legacy Demo ===");
            Console.WriteLine();

            var processor = new UltraTextHelper();
            var manager = new TextManager();

            string testText = "   Hello    world   this    is   a   test     ";

            Console.WriteLine("Original text: '" + testText + "'");
            Console.WriteLine();

            // Демонстрация работы методов
            Console.WriteLine("1. Testing RemoveExtraSpaces:");
            string cleanText = processor.RemoveExtraSpaces(testText);
            Console.WriteLine("Result: '" + cleanText + "'");
            Console.WriteLine();

            Console.WriteLine("2. Testing ChangeCase:");
            string upperText = processor.ChangeCase(testText, 1);
            Console.WriteLine("Upper case: '" + upperText + "'");
            Console.WriteLine();

            Console.WriteLine("3. Testing DoAll analysis:");
            var analysis = processor.DoAll(testText);
            Console.WriteLine($"Word count: {analysis["words"]}");
            Console.WriteLine($"Longest word length: {analysis["longest"]}");
            Console.WriteLine();

            Console.WriteLine("4. Testing character frequency:");
            processor.CharCount("hello world");
            Console.WriteLine();

            Console.WriteLine("5. Testing TextManager:");
            manager.ProcessText("   another   test   string   ");
            Console.WriteLine();

            Console.WriteLine("6. Testing alignment:");
            string aligned = processor.AlignText("This is a longer text that needs alignment", 20);
            Console.WriteLine("Aligned text:");
            Console.WriteLine(aligned);
            Console.WriteLine();

            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}