using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> movies = new List<string>
        {
            "Интерстеллар",
            "Начало",
            "Матрица"
        };

        movies.Add("Остров проклятых");
        movies.Add("Престиж");

        Console.WriteLine($"Количество фильмов: {movies.Count}");
        Console.WriteLine(string.Join(", ", movies));
    }
}