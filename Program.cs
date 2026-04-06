using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace Concurrent_SystemProgramming
{
    internal class Program
    {
        static async Task QueuClientsTask1()
        {
            ConcurrentQueue<Client> queue = new ConcurrentQueue<Client>();
            bool isAddingCompleted = false;

            var task1 = Task.Run(async () =>
            {
                for (int i = 1; i <= 5; i++)
                {
                    var client = new Client()
                    {
                        Name = $"Іван{i}",
                        Purpose = $"тестовий візит {i}"
                    };

                    queue.Enqueue(client);
                    Console.WriteLine($"Клієнт {client.Name} прийшов в чергу з метою: {client.Purpose}");
                    isAddingCompleted = true;

                    await Task.Delay(1000);
                }

            });

            var task2 = Task.Run(async () =>
            {
                while (!queue.IsEmpty || !isAddingCompleted)
                {
                    if (queue.TryDequeue(out var person1))
                    {
                        Console.WriteLine($"Обслуговується {person1.Name}");
                        await Task.Delay(3000);
                        Console.WriteLine($"Клієнт {person1.Name} вийшовв з черги");
                    }
                    else
                    {
                        await Task.Delay(500);
                    }
                }

            });

            await Task.WhenAll(task1, task2);

            Console.WriteLine("Усі клієнти обслужені");
        }

        static async Task StackTask2()
        {
            ConcurrentStack<string> actions = new ConcurrentStack<string>();
            bool isAddingCompleted = false;


            var task1 = Task.Run(async() =>
            {
                for (int i = 0; i < 5; i++)
                {
                    string act = $"відкрив документ {i}";

                    actions.Push(act);
                    Console.WriteLine($"Користувач {act}");
                    await Task.Delay(1000);

                }

            });

            var task2 = Task.Run(async() =>
            {
                for (int i = 0; i < 4; i++)
                {
                    string act = $"зберіг {i}";

                    actions.Push(act);
                    Console.WriteLine($"Користувач {act}");
                    await Task.Delay(1000);

                }

            });

            var task3 = Task.Run(async() =>
            {
                for (int i = 0; i < 3; i++)
                {
                    string act = $"закрив {i}";

                    actions.Push(act);
                    Console.WriteLine($"Користувач {act}");
                    await Task.Delay(1000);

                }

            });

            var task4 = Task.Run(async () =>
            {
                while (!actions.IsEmpty || !isAddingCompleted)
                {
                    if (actions.TryPop(out string task))
                    {
                        Console.WriteLine($"Обробляється: {task}");
                        await Task.Delay(1000);

                    }
                    else
                    {
                        await Task.Delay(500);
                    }
                }
            });
            await Task.WhenAll(task1, task2, task3);
            isAddingCompleted = true;

            await task4;

            Console.WriteLine("Усі дії виконані");

        }
        static async Task Main(string[] args)
        {
            //await QueuClientsTask1();
            await StackTask2();
        }
    }
}
