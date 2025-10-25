// See https://aka.ms/new-console-template for more information
using System.Threading;

public class CancellationExample
{
    public static void Main(string[] args)
    {
        var cts = new CancellationTokenSource();
        CancellationToken token = cts.Token;//создали экземпляр класса, позволяет инициировать отмену и для проверки

        Thread thread = new Thread(() =>//создаем новый поток, который выполняет длительную операцию
        {
            for (int i = 1; i <= 100; i++)
            {
                if (token.IsCancellationRequested)//Внутри цикла потока регулярно проверяйте свойство IsCancellationRequested объекта CancellationToken
                {
                    Console.WriteLine("Operation cancelled.");
                    return; // Завершаем поток
                }

                Console.WriteLine(i);
                Thread.Sleep(100); // Задержка 100 мс
            }
            Console.WriteLine("Operation completed.");
        });
        thread.Start();

        Console.WriteLine("Press any key to cancel...");//возможность отмены операций
        Console.ReadKey();
        cts.Cancel();
        thread.Join(); // Дождемся завершения потока
        Console.WriteLine("Main thread finished.");
    }
}
