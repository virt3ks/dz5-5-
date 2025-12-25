using System;
using System.Threading;

class Program
{
    static SemaphoreSlim semaphore = new SemaphoreSlim(3);

    static Random random = new Random();

    static void ThreadWork()
    {
        semaphore.Wait();

        try
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Потік {threadId} починає роботу.");

            for (int i = 0; i < 5; i++)
            {
                int number;
                lock (random) 
                {
                    number = random.Next(1, 101);
                }
                Console.WriteLine($"Потік {threadId}: {number}");
                Thread.Sleep(200);
            }

            Console.WriteLine($"Потік {threadId} завершив роботу.");
        }
        finally
        {

            semaphore.Release();
        }
    }

    static void Main()
    {
        Thread[] threads = new Thread[10];

        for (int i = 0; i < 10; i++)
        {
            threads[i] = new Thread(ThreadWork);
            threads[i].Start();
        }

        foreach (var t in threads)
        {
            t.Join();
        }

        Console.WriteLine("Всі потоки завершили роботу.");
    }
}
