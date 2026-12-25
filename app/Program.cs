// Точка входа в приложения

using app;
using System.Net.Http.Headers;
using System.Reflection.Metadata.Ecma335;


static int ReadInt(int min = 0, int max = 10000)
{
    while (true)
    {
        if (int.TryParse(Console.ReadLine(), out int parsed)
            && parsed >= min && parsed <= max)
        {
            return parsed;
        }

        Console.Write($"Ошибка! Введите число от {min} до {max}: ");
    }
}

// Бесконечный цикл работы

while (true)
{
    Console.Write("Введите количество поставщиков S: ");

    var S = ReadInt(1, 10);

    Console.Write("Введите количество потребителей D: ");

    var D = ReadInt(1, 10);

    Console.WriteLine ("Ввод матрицы тарифов перевозок");

    int[,] tariffs = new int[S, D];

    for (int i = 0; i < S; i++)
    {
        for (int j = 0; j < D; j++)
        {
            Console.Write($"Тариф S{i + 1} -> D{j + 1}: ");
            tariffs[i, j] = ReadInt();
        }
    }

    List<int> suppliers = [];
    List<int> consumers = [];

    for (int i = 0; i < S; i++)
    {
        Console.Write($"Запасы поставщика {i + 1}: ");
        suppliers.Add(ReadInt());
    }

    for (int j = 0; j < D; j++)
    {
        Console.Write($"Потребность потребителя {j + 1}: ");
        consumers.Add(ReadInt());
    }

    Console.WriteLine("\n===== Расчеты =====\n");

    var suppliersSum = suppliers.Sum();
    var consumersSum = consumers.Sum();

    if (suppliersSum == 0 || consumersSum == 0)
    {
        Console.WriteLine("Суммарные запасы и потребности должны быть положительными!");
        continue;
    }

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

    Console.WriteLine("Начальный опорный план:");

    for (int i = 0; i < S; i++)
    {
        for (int j = 0; j < D; j++)
        {
            Console.Write($"{plans[i, j],6}");
        }

        Console.WriteLine();
    }


    Console.WriteLine($"Итоговая сумма: {totalSum} усл. ед.");
}
