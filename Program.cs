using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> books = new List<string>
        {
            "Мастер и Маргарита",
            "Преступление и наказание",
            "Капитанская дочка"
        };

        books.Add("Евгений Онегин");
        books.Add("Война и мир");

        Console.WriteLine(string.Join(", ", books));
        Console.WriteLine($"Количество книг: {books.Count}");
    }
}