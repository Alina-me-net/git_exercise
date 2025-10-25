// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Threading;

public class ProducerConsumerExample
{
    private static Queue<int> buffer = new Queue<int>();// Создайте очередь(Queue<int>) для хранения данных
    private static object syncLock = new object();//объект-маркер syncLock для блокировки доступа к очереди.

    static void Producer()
    {
        Random random = new Random();//Создайте поток, который генерирует случайные числа и добавляет их в очередь.
        for (int i = 0; i < 10; i++)
        {
            lock (syncLock)
            {
                int number = random.Next(100); // Генерация случайного числа
                buffer.Enqueue(number);
                Console.WriteLine($"Producer added: {number}");
                Monitor.Pulse(syncLock); // Уведомляем потребителя
            }
            Thread.Sleep(random.Next(500, 1000)); // Пауза между производством
        }
        Console.WriteLine("Producer finished.");
    }

    static void Consumer()//Создайте поток, который извлекает числа из очереди и выводит их на консоль.
    {
        try
        {
            while (true)
            {
                lock (syncLock)
                {
                    while (buffer.Count == 0)
                    {
                        Console.WriteLine("Consumer is waiting...");
                        Monitor.Wait(syncLock); // Ждем, пока производитель добавит данные
                    }

                    int number = buffer.Dequeue();
                    Console.WriteLine($"Consumer consumed: {number}");
                }
                Thread.Sleep(500); // Пауза между потреблением
            }
        }
        catch (ThreadInterruptedException)
        {
            Console.WriteLine("Consumer interrupted.");
        }

    }

    public static void Main(string[] args)
    {
        Thread producerThread = new Thread(Producer);//запускаем потоки
        Thread consumerThread = new Thread(Consumer);

        producerThread.Start();
        consumerThread.Start();

        // Дождемся завершения производителя, затем остановим потребителя (это упрощенный пример)
        producerThread.Join();
        consumerThread.Interrupt(); // Не лучший способ, но для примера достаточно
        Console.WriteLine("Main thread finished.");
    }
}
