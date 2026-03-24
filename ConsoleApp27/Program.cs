namespace ConsoleApp27
{
    public class Program
    {
        static List<int> numbers = new List<int>();
        static ManualResetEvent dataReady = new ManualResetEvent(false);

        static void Main()
        {
            Thread generator = new Thread(GenerateNumbers);
            Thread maxThread = new Thread(FindMax);
            Thread minThread = new Thread(FindMin);
            Thread avgThread = new Thread(FindAverage);

            // запуск потоків
            generator.Start();
            maxThread.Start();
            minThread.Start();
            avgThread.Start();

            generator.Join();
            maxThread.Join();
            minThread.Join();
            avgThread.Join();

            Console.WriteLine("\nУсі обчислення завершено.");
        }

        // 🔹 Потік генерації
        static void GenerateNumbers()
        {
            Console.WriteLine("Генерація чисел почалась...");

            Random rand = new Random();

            for (int i = 0; i < 1000; i++)
            {
                numbers.Add(rand.Next(0, 5001));
            }

            Console.WriteLine("Генерація завершена!");

            dataReady.Set(); // 🔥 сигнал усім потокам
        }

        // 🔹 Пошук максимуму
        static void FindMax()
        {
            dataReady.WaitOne(); // ⛔ чекаємо

            int max = numbers.Max();
            Console.WriteLine($"[Max Thread] Максимум: {max}");
        }

        // 🔹 Пошук мінімуму
        static void FindMin()
        {
            dataReady.WaitOne();

            int min = numbers.Min();
            Console.WriteLine($"[Min Thread] Мінімум: {min}");
        }

        // 🔹 Середнє
        static void FindAverage()
        {
            dataReady.WaitOne();

            double avg = numbers.Average();
            Console.WriteLine($"[Avg Thread] Середнє: {avg:F2}");
        }
    }
}
