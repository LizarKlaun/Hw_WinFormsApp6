using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

namespace async_dz
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.Write("Вкажіть шлях до папки: ");
            string folder = Console.ReadLine() ?? ".";

            if (!Directory.Exists(folder))
            {
                Console.WriteLine("Папка не існує!");
                return;
            }

            var files = Directory.GetFiles(folder, "*.txt", SearchOption.AllDirectories);
            Console.WriteLine($"Знайдено {files.Length} файлів");

            Stopwatch sw = Stopwatch.StartNew();

            int processed = 0;
            List<Task> tasks = new();

            foreach (var file in files)
            {
                var tcs = new TaskCompletionSource();

                ThreadPool.QueueUserWorkItem(async state =>
                {
                    string path = (string)state!;
                    try
                    {
                        Console.WriteLine($"Починаємо шифрувати: {Path.GetFileName(path)}");

                        string text = File.ReadAllText(path);
                        string encrypted = CaesarEncrypt(text, 3);

                        await File.WriteAllTextAsync(path + ".enc.txt", encrypted);

                        Interlocked.Increment(ref processed);
                        tcs.SetResult();
                    }
                    catch (Exception ex)
                    {
                        tcs.SetException(ex);
                    }
                }, file);

                tasks.Add(tcs.Task);
            }

            await Task.WhenAll(tasks);

            sw.Stop();

            Console.WriteLine();
            Console.WriteLine("Статистика:");
            Console.WriteLine($"Файлів опрацьовано: {processed}");
            Console.WriteLine($"Час: {sw.ElapsedMilliseconds} мс");
        }

        static string CaesarEncrypt(string input, int shift)
        {
            var sb = new StringBuilder(input.Length);
            foreach (char c in input)
            {
                if (char.IsLetter(c))
                {
                    char offset = char.IsUpper(c) ? 'A' : 'a';
                    sb.Append((char)(((c + shift - offset) % 26) + offset));
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }
    }

}