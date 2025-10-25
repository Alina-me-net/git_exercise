// See https://aka.ms/new-console-template for more information
using System;
using System.Threading;
public class CounterExample
{
    private static int counter = 0;//объявляем статическую переменную и инициализируем ее
    private static object lockObj = new object();//создаем объект-маркер, который будет использоваться для блокировки

    Thread thread1 = new Thread(IncrementCounter);//создание потоков
    Thread thread2 = new Thread(IncrementCounter);

    static void IncrementCounter()//используем метод IncrementCounter 
    {
      for(int i=0; i<1000;i++)
        {
            lock(lockObj)//используем блок, чтобы обеспечить монопольный доступ к переменной counter
            { 
                counter++;
                Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId}: {counter}");
            }
        }
    }
    public static void Main(string[] args)
    {
        Thread thread1, thread2;
        //с синхронизацией
        counter = 0;
        thread1 = new Thread(IncrementCounter);
        thread2 = new Thread(IncrementCounter);
        thread1.Start();
        thread2.Start();
        thread1.Join();
        thread2.Join();
        Console.WriteLine($"Counter with lock: {counter}");
        
    }
}
