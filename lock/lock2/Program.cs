// See https://aka.ms/new-console-template for more information
using System;
using System.Threading;
public class CounterExample
{
    private static int counter = 0;
    private static object lockObj = new object();


    Thread thread1 = new Thread(IncrementCounterUnsafe);//создание потоков
    Thread thread2 = new Thread(IncrementCounterUnsafe);
    static void IncrementCounterUnsafe()
    {
        for (int i = 0; i < 1000; i++)
        {
            counter++;
        }
    }

    public static void Main(string[] args)
    {
        Thread thread1, thread2;

       

        // Без синхронизации
        counter = 0;
        thread1 = new Thread(IncrementCounterUnsafe);
        thread2 = new Thread(IncrementCounterUnsafe);
        thread1.Start();
        thread2.Start();
        thread1.Join();
        thread2.Join();
        Console.WriteLine($"Counter without lock: {counter}");
    }
}
