using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Linq;

namespace FileProcessingLab
{
    class Program
    {
        static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА: РОБОТА З ФАЙЛАМИ ===");
                Console.WriteLine("1. Пошук, підрахунок та заміна підтекстів (email)");
                Console.WriteLine("2. Заміна шістнадцяткових цифр на '+'");
                Console.WriteLine("3. Вилучення середньої літери у словах непарної довжини");
                Console.WriteLine("4. Двійковий файл: фільтрація чисел за індексом та значенням");
                Console.WriteLine("5. Операції з файлами та директоріями");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть завдання: ");

                switch (Console.ReadLine())
                {
                    case "1": Task1(); break;
                    case "2": Task2(); break;
                    case "3": Task3(); break;
                    case "4": Task4(); break;
                    case "5": Task5(); break;
                    case "0": return;
                    default: Console.WriteLine("Невірний вибір."); break;
                }
                Console.WriteLine("\nНатисніть будь-яку клавішу для продовження...");
                Console.ReadKey();
            }
        }

        static void Task1()
        {
            string inputFile = "input1.txt";
            string foundFile = "found_substrings.txt";
            string resultFile = "result1.txt";

            if (!File.Exists(inputFile))
            {
                Console.WriteLine($"Файл '{inputFile}' не знайдено.");
                return;
            }

            Console.Write("Введіть регулярний вираз (Enter для email): ");
            string pattern = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(pattern))
                pattern = @"\b[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}\b";

            string text = File.ReadAllText(inputFile);
            var matches = Regex.Matches(text, pattern);

            File.WriteAllLines(foundFile, matches.Cast<Match>().Select(m => m.Value));
            Console.WriteLine($"\nЗнайдено: {matches.Count} підрядків. Записано у '{foundFile}'.");

            if (matches.Count == 0) return;

            Console.Write($"\nВведіть номер підтексту для заміни (1..{matches.Count}, 0 - пропуск): ");
            if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= matches.Count)
            {
                Console.Write("Введіть заміну (порожньо для видалення): ");
                string replacement = Console.ReadLine() ?? "";

                Match targetMatch = matches[idx - 1];
                text = text.Remove(targetMatch.Index, targetMatch.Length).Insert(targetMatch.Index, replacement);

                File.WriteAllText(resultFile, text);
                Console.WriteLine($"✅ Замінено: '{targetMatch.Value}' → '{replacement}'");
            }
        }

        static void Task2()
        {
            string inputFile = "input2.txt";
            string outputFile = "result2.txt";
            if (!File.Exists(inputFile)) { Console.WriteLine("Файл відсутній."); return; }

            string text = File.ReadAllText(inputFile);
            string result = Regex.Replace(text, "[0-9a-fA-F]", "+");
            File.WriteAllText(outputFile, result);
            Console.WriteLine("Готово. Результат у 'result2.txt'");
        }

        static void Task3()
        {
            string inputFile = "input3.txt";
            string outputFile = "result3.txt";
            if (!File.Exists(inputFile)) { Console.WriteLine("Файл відсутній."); return; }

            string text = File.ReadAllText(inputFile);
            string result = Regex.Replace(text, @"\b\p{L}+\b", m =>
            {
                string word = m.Value;
                if (word.Length % 2 == 1)
                {
                    int mid = word.Length / 2;
                    return word.Remove(mid, 1);
                }
                return word;
            });

            File.WriteAllText(outputFile, result);
            Console.WriteLine("Готово. Результат у 'result3.txt'");
        }

        static void Task4()
        {
            string binFile = "data.bin";
            string resultFile = "result4.txt";

            if (File.Exists(binFile)) File.Delete(binFile);

            Console.Write("Введіть кількість чисел (n): ");
            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0) return;

            Console.Write("Введіть порогове значення: ");
            if (!double.TryParse(Console.ReadLine(), out double threshold)) return;

            Random rnd = new Random();
            using (var fs = new FileStream(binFile, FileMode.Create, FileAccess.Write))
            using (var bw = new BinaryWriter(fs))
            {
                for (int i = 0; i < n; i++)
                    bw.Write(rnd.NextDouble() * 200 - 50);
            }

            using (var writer = new StreamWriter(resultFile, false, Encoding.UTF8))
            using (var fs = new FileStream(binFile, FileMode.Open, FileAccess.Read))
            using (var br = new BinaryReader(fs))
            {
                bool found = false;
                for (int i = 0; i < n; i++)
                {
                    double val = br.ReadDouble();
                    if ((i + 1) % 2 != 0 && val > threshold)
                    {
                        Console.WriteLine($"#{i + 1,3}: {val:F2}");
                        writer.WriteLine($"#{i + 1,3}: {val:F2}");
                        found = true;
                    }
                }
                if (!found) writer.WriteLine("Немає відповідних компонентів.");
            }
            Console.WriteLine($"\n📄 Результат збережено у '{resultFile}'");
        }

        static void Task5()
        {
            string baseDir = Path.Combine(Directory.Exists(@"D:\") ? @"D:\temp" : Path.Combine(Path.GetPathRoot(Environment.CurrentDirectory), "temp"));
            string surname = "Student";
            string dir1 = Path.Combine(baseDir, $"{surname}1");
            string dir2 = Path.Combine(baseDir, $"{surname}2");

            if (Directory.Exists(dir1)) Directory.Delete(dir1, true);
            if (Directory.Exists(dir2)) Directory.Delete(dir2, true);
            string allDir = Path.Combine(baseDir, "ALL");
            if (Directory.Exists(allDir)) Directory.Delete(allDir, true);

            Directory.CreateDirectory(baseDir);
            Directory.CreateDirectory(dir1);
            Directory.CreateDirectory(dir2);

            string t1Path = Path.Combine(dir1, "t1.txt");
            string t1Text = "Лабораторні роботи. Мова програмування C#.\r\nІванов Іван, 2000 рік, м. Київ";
            File.WriteAllText(t1Path, t1Text);

            string t2Path = Path.Combine(dir1, "t2.txt");
            string t2Text = "Петров Петро, 2001 рік, м. Львів";
            File.WriteAllText(t2Path, t2Text);

            string t3Path = Path.Combine(dir2, "t3.txt");
            File.WriteAllText(t3Path, t1Text + "\r\n\r\n" + t2Text);

            Console.WriteLine("=== Інформація про створені файли ===");
            PrintInfo(t1Path, "t1.txt");
            PrintInfo(t2Path, "t2.txt");
            PrintInfo(t3Path, "t3.txt");

            File.Move(t2Path, Path.Combine(dir2, "t2.txt"));
            File.Copy(t1Path, Path.Combine(dir2, "t1.txt"));

            Directory.Move(dir2, allDir);
            Directory.Delete(dir1, true);

            Console.WriteLine("\n=== Повна інформація про файли в ALL ===");
            foreach (var file in Directory.GetFiles(allDir))
                PrintInfo(file, Path.GetFileName(file));
        }

        static void PrintInfo(string path, string name)
        {
            FileInfo fi = new FileInfo(path);
            Console.WriteLine($"📄 {name} | Розмір: {fi.Length} Б | Змінено: {fi.LastWriteTime}");
        }
    }
}