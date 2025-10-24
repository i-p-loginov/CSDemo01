using System;
using System.Collections.Generic;
using System.Linq;

namespace CSConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Загрузка данных о фильмах...");

            try
            {
                string filePath = "tmdb_5000_credits.csv";
                var parser = new MovieCreditsParser(filePath);
                var movies = parser.Parse().ToList(); 

                Console.WriteLine($"Загружено {movies.Count} фильмов");
                var analysis = new MovieAnalysis(movies);
                analysis.PrintAllAnalytics();

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}