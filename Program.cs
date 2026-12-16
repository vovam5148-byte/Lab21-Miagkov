using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> products = new List<string>
        {
            "Хлеб",
            "Молоко",
            "Сыр"
        };

        Console.WriteLine("Исходный список:");
        Console.WriteLine(string.Join(", ", products));

        products.Add("Яблоки");
        products.Insert(1, "Бананы");

        if (products.Contains("Молоко"))
        {
            Console.WriteLine("Молоко есть в списке");
        }

        if (products.Contains("Сыр"))
        {
            products.Remove("Сыр");
        }

        products.Sort();

        Console.WriteLine("Итоговый список:");
        Console.WriteLine(string.Join(", ", products));
        Console.WriteLine($"Количество товаров: {products.Count}");
    }
}