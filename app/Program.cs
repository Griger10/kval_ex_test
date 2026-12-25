// Точка входа в приложения

using app;
using System.Net.Http.Headers;

while (true)
{
    Console.Write("Введите количество поставщиков S: ");

    string readS = Console.ReadLine()!;
    if (!int.TryParse(readS, out int S))
    {
        Console.WriteLine("Ошибка! Пожалуйста, введите число поставщиков S!");
        continue;
    }

    Console.Write("Введите количество потребителей D: ");

    string? readD = Console.ReadLine();
    if (readS == null || !int.TryParse(readD, out int D))
    {
        Console.WriteLine("Ошибка! Пожалуйста, введите число потребителей D!");
        continue;
    }

    Console.WriteLine("Ввод матрицы тарифов перевозок");

    int[,] tariffs = new int[S, D];

    for (int i = 0; i < S; i++)
    {
        for (int j = 0; j < D; j++)
        {
            Console.Write($"Тариф S{i + 1} -> D{j + 1}: ");
            tariffs[i, j] = int.Parse(Console.ReadLine()!);
        }
    }

    List<int> suppliers = [];
    List<int> consumers = [];

    for (int i = 0; i < S; i++)
    {
        Console.Write($"Запасы поставщика {i + 1}: ");
        suppliers.Add(int.Parse(Console.ReadLine()!));
    }

    for (int j = 0; j < D; j++)
    {
        Console.Write($"Потребность потребителя {j + 1}: ");
        consumers.Add(int.Parse(Console.ReadLine()!));
    }

    Console.WriteLine("\n===== Расчеты =====\n");

    var suppliersSum = suppliers.Sum();
    var consumersSum = consumers.Sum();

    if (suppliersSum != consumersSum)
    {
        Console.WriteLine("\nЗадача открытого типа");
        if (suppliersSum < consumersSum) 
        {
            suppliers.Add(consumersSum - suppliersSum);
            Console.WriteLine("Добавлен фиктивный поставщик!");
        }
        else
        {
            consumers.Add(suppliersSum - consumersSum);
            Console.WriteLine("Добавлен фиктивный потребитель!");
        }
    }
    else
    {
        Console.WriteLine("\nЗадача закрытого типа");
    }

    int[,] balancedTariffs = new int[suppliers.Count, consumers.Count];
    for (int i = 0; i < S; i++)
    {
        for (int j = 0; j < D; j++)
        {
            balancedTariffs[i, j] = tariffs[i, j];
        }
    }

    S = suppliers.Count;
    D = consumers.Count;

    int[,] plans = new int[S, D];
    for (int i = 0; i < S; i++)
    {
        for (int j = 0; j < D; j++)
        {
            plans[i, j] = Math.Min(consumers[j], suppliers[i]);
            suppliers[i] -= plans[i, j];
            consumers[j] -= plans[i, j];
        }
    }

    long totalSum = 0;
    try
    {
        totalSum = TransportModule.CalculateCost(balancedTariffs, plans);
    }
    catch (ArgumentException e) 
    { 
        Console.WriteLine($"{e.Message}");
        continue;
    }


    Console.WriteLine($"Итоговая сумма: {totalSum} усл. ед.");
}
