using System;
using System.IO;
using System.Linq;

namespace CSConsoleApp
{
    public static class Program
    {
        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            var currentDirectory = Directory.GetCurrentDirectory();
            var filePath = Directory.GetFiles(currentDirectory, "*.csv").First();

            IReadOnlyList<MovieCredit> movieCredits = null;
            try
            {
                var parser = new MovieCreditsParser(filePath);
                movieCredits = parser.Parse();
            }
            catch (Exception exc)
            {
                Console.WriteLine("Не удалось распарсить csv");
                Environment.Exit(1);
            }

            // 1. Все фильмы Стивена Спилберга
            var spielbergMovies = movieCredits
                .Where(m => m.Crew.Any(c => c.Job == "Director" && c.Name == "Steven Spielberg"))
                .ToList();
            Console.WriteLine("1. Фильмы Стивена Спилберга:");
            Console.WriteLine(string.Join(Environment.NewLine, spielbergMovies.Select(m => m.Title)));
            Console.WriteLine();

            // 2. Персонажи Тома Хэнкса
            var tomHanksCharacters = movieCredits
                .SelectMany(m => m.Cast)
                .Where(c => c.Name == "Tom Hanks")
                .Select(c => c.Character)
                .ToList();
            Console.WriteLine("2. Персонажи Тома Хэнкса:");
            Console.WriteLine(string.Join(Environment.NewLine, tomHanksCharacters));
            Console.WriteLine();

            // 3. Топ-5 фильмов по количеству актёров
            var top5ByCast = movieCredits
                .OrderByDescending(m => m.Cast.Count)
                .Take(5)
                .ToList();
            Console.WriteLine("3. Топ-5 фильмов по количеству актёров:");
            Console.WriteLine(string.Join(Environment.NewLine, top5ByCast.Select(m => $"{m.Title} ({m.Cast.Count})")));
            Console.WriteLine();

            // 4. Топ-10 самых востребованных актёров
            var top10Actors = movieCredits
                .SelectMany(m => m.Cast)
                .GroupBy(c => c.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();
            Console.WriteLine("4. Топ-10 самых востребованных актёров:");
            Console.WriteLine(string.Join(Environment.NewLine, top10Actors.Select(a => $"{a.Name} - {a.Count}")));
            Console.WriteLine();

            // 5. Уникальные департаменты
            var uniqueDepartments = movieCredits
                .SelectMany(m => m.Crew.Select(c => c.Department))
                .Distinct()
                .OrderBy(d => d)
                .ToList();
            Console.WriteLine("5. Уникальные департаменты:");
            Console.WriteLine(string.Join(", ", uniqueDepartments));
            Console.WriteLine();

            // 6. Фильмы, где Hans Zimmer — композитор
            var hansZimmerMovies = movieCredits
                .Where(m => m.Crew.Any(c => c.Job == "Original Music Composer" && c.Name == "Hans Zimmer"))
                .ToList();
            Console.WriteLine("6. Фильмы с Hans Zimmer:");
            Console.WriteLine(string.Join(Environment.NewLine, hansZimmerMovies.Select(m => m.Title)));
            Console.WriteLine();

            // 7. Словарь: movie_id → режиссёр
            var directorDict = movieCredits
                .SelectMany(m => m.Crew
                    .Where(c => c.Job == "Director")
                    .Select(c => new { m.MovieId, c.Name }))
                .GroupBy(x => x.MovieId)
                .ToDictionary(g => g.Key, g => g.Select(x => x.Name).ToList());
            Console.WriteLine("7. Словарь movie_id → режиссёр (первые 10):");
            Console.WriteLine(string.Join(Environment.NewLine, directorDict.Take(10).Select(kv => $"{kv.Key} → {kv.Value}")));
            Console.WriteLine();

            // 8. Фильмы с Brad Pitt и George Clooney
            var pittClooneyMovies = movieCredits
                .Where(m => m.Cast.Any(c => c.Name == "Brad Pitt") &&
                            m.Cast.Any(c => c.Name == "George Clooney"))
                .ToList();
            Console.WriteLine("8. Фильмы с Brad Pitt и George Clooney:");
            Console.WriteLine(string.Join(Environment.NewLine, pittClooneyMovies.Select(m => m.Title)));
            Console.WriteLine();

            // 9. Общее число людей в департаменте "Camera"
            var cameraCount = movieCredits
                .SelectMany(m => m.Crew)
                .Count(c => c.Department == "Camera");
            Console.WriteLine($"9. Общее число людей в департаменте 'Camera': {cameraCount}");
            Console.WriteLine();

            // 10. Люди, которые и актёры, и в crew в "Titanic"
            var titanicOverlap = movieCredits
                .Where(m => m.Title.Contains("Titanic", StringComparison.OrdinalIgnoreCase))
                .SelectMany(m =>
                {
                    var cast = m.Cast.Select(c => c.Name).ToHashSet();
                    var crew = m.Crew.Select(c => c.Name).ToHashSet();
                    return cast.Intersect(crew);
                })
                .ToList();
            Console.WriteLine("10. Люди, которые и актёры, и в crew в 'Titanic':");
            Console.WriteLine(string.Join(Environment.NewLine, titanicOverlap));
            Console.WriteLine();

            // 11. Внутренний круг Тарантино (топ-5 не-актёров)
            var tarantinoInnerCircle = movieCredits
                .Where(m => m.Crew.Any(c => c.Job == "Director" && c.Name == "Quentin Tarantino"))
                .SelectMany(m => m.Crew.Where(c => c.Job != "Actor"))
                .GroupBy(c => c.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();
            Console.WriteLine("11. Внутренний круг Тарантино:");
            Console.WriteLine(string.Join(Environment.NewLine, tarantinoInnerCircle.Select(x => $"{x.Name} - {x.Count}")));
            Console.WriteLine();

            // 12. Топ-10 актёрских дуэтов
            var actorDuos = movieCredits
                .SelectMany(m =>
                {
                    var actors = m.Cast.Select(c => c.Name).Distinct().OrderBy(n => n).ToList();
                    return from i in Enumerable.Range(0, actors.Count)
                           from j in Enumerable.Range(i + 1, actors.Count - i - 1)
                           select (Actor1: actors[i], Actor2: actors[j]);
                })
                .GroupBy(d => d)
                .Select(g => new { Duo = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();
            Console.WriteLine("12. Топ-10 актёрских дуэтов:");
            Console.WriteLine(string.Join(Environment.NewLine, actorDuos.Select(d => $"{d.Duo.Actor1} & {d.Duo.Actor2} - {d.Count}")));
            Console.WriteLine();

            // 13. Топ-5 "универсалов" по числу департаментов
            var departmentDiversifiers = movieCredits
                .SelectMany(m => m.Crew)
                .GroupBy(c => c.Name)
                .Select(g => new { Name = g.Key, DeptCount = g.Select(c => c.Department).Distinct().Count() })
                .OrderByDescending(x => x.DeptCount)
                .Take(5)
                .ToList();
            Console.WriteLine("13. Топ-5 'универсалов' по числу департаментов:");
            Console.WriteLine(string.Join(Environment.NewLine, departmentDiversifiers.Select(x => $"{x.Name} - {x.DeptCount}")));
            Console.WriteLine();

            // 14. Фильмы, где один человек — Director, Writer и Producer
            var creativeTrios = movieCredits
                .Where(m =>
                {
                    var directors = m.Crew.Where(c => c.Job == "Director").Select(c => c.Name).ToHashSet();
                    var writers = m.Crew.Where(c => c.Job == "Writer" || c.Job == "Screenplay").Select(c => c.Name).ToHashSet();
                    var producers = m.Crew.Where(c => c.Job == "Producer").Select(c => c.Name).ToHashSet();
                    return directors.Intersect(writers).Intersect(producers).Any();
                })
                .ToList();
            Console.WriteLine("14. Фильмы, где один человек — Director, Writer и Producer:");
            Console.WriteLine(string.Join(Environment.NewLine, creativeTrios.Select(m => m.Title)));
            Console.WriteLine();

            // 15. Два шага до Кевина Бейкона
            var baconMovies = movieCredits.Where(m => m.Cast.Any(c => c.Name == "Kevin Bacon")).ToList();
            var baconCoActors = baconMovies.SelectMany(m => m.Cast.Select(c => c.Name)).ToHashSet();
            baconCoActors.Remove("Kevin Bacon");
            var twoStepsFromBacon = movieCredits
                .Where(m => m.Cast.Any(c => baconCoActors.Contains(c.Name)))
                .SelectMany(m => m.Cast.Select(c => c.Name))
                .Where(name => name != "Kevin Bacon" && !baconCoActors.Contains(name))
                .Distinct()
                .ToList();
            Console.WriteLine("15. Два шага до Кевина Бейкона (первые 20):");
            Console.WriteLine(string.Join(Environment.NewLine, twoStepsFromBacon.Take(20)));
            Console.WriteLine();

            // 16. Средний размер cast и crew по режиссёру
            var avgTeamSize = movieCredits
                .SelectMany(m => m.Crew
                    .Where(c => c.Job == "Director")
                    .Select(c => new { Director = c.Name, CastCount = m.Cast.Count, CrewCount = m.Crew.Count }))
                .GroupBy(x => x.Director)
                .Select(g => new
                {
                    Director = g.Key,
                    AvgCast = g.Average(x => x.CastCount),
                    AvgCrew = g.Average(x => x.CrewCount)
                })
                .OrderByDescending(x => x.AvgCast + x.AvgCrew)
                .ToList();
            Console.WriteLine("16. Средний размер команды по режиссёру (топ-10):");
            Console.WriteLine(string.Join(Environment.NewLine, avgTeamSize.Take(10).Select(x => $"{x.Director}: Cast={x.AvgCast:F1}, Crew={x.AvgCrew:F1}")));
            Console.WriteLine();

            // 17. Карьерный путь "универсалов"
            var allCastNames = movieCredits.SelectMany(m => m.Cast.Select(c => c.Name)).ToHashSet();
            var hybridCareers = movieCredits
                .SelectMany(m => m.Crew)
                .Where(c => allCastNames.Contains(c.Name))
                .GroupBy(c => c.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    TopDepartment = g.GroupBy(c => c.Department)
                                     .OrderByDescending(dg => dg.Count())
                                     .First().Key
                })
                .ToList();
            Console.WriteLine("17. Карьерный путь 'универсалов' (первые 15):");
            Console.WriteLine(string.Join(Environment.NewLine, hybridCareers.Take(15).Select(x => $"{x.Name} → {x.TopDepartment}")));
            Console.WriteLine();

            // 18. Работали и со Скорсезе, и с Ноланом
            var scorMovies = movieCredits.Where(m => m.Crew.Any(c => c.Name == "Martin Scorsese" && c.Job == "Director"));
            var nolanMovies = movieCredits.Where(m => m.Crew.Any(c => c.Name == "Christopher Nolan" && c.Job == "Director"));
            var scorCrew = scorMovies.SelectMany(m => m.Crew.Select(c => c.Name)).ToHashSet();
            var nolanCrew = nolanMovies.SelectMany(m => m.Crew.Select(c => c.Name)).ToHashSet();
            var scorseseNolanCollabs = scorCrew.Intersect(nolanCrew).ToList();
            Console.WriteLine("18. Работали и со Скорсезе, и с Ноланом:");
            Console.WriteLine(string.Join(Environment.NewLine, scorseseNolanCollabs));
            Console.WriteLine();

            // 19. Ранжирование департаментов по среднему количеству актёров
            var deptAvgCast = movieCredits
                .SelectMany(m => m.Crew.Select(c => new { c.Department, CastSize = m.Cast.Count }))
                .GroupBy(x => x.Department)
                .Select(g => new { Department = g.Key, AvgCast = g.Average(x => x.CastSize) })
                .OrderByDescending(x => x.AvgCast)
                .ToList();
            Console.WriteLine("19. Департаменты по среднему количеству актёров (топ-10):");
            Console.WriteLine(string.Join(Environment.NewLine, deptAvgCast.Take(10).Select(x => $"{x.Department}: {x.AvgCast:F1}")));
            Console.WriteLine();

            // 20. Архетипы персонажей Джонни Деппа
            var deppArchetypes = movieCredits
                .SelectMany(m => m.Cast)
                .Where(c => c.Name == "Johnny Depp")
                .Select(c => c.Character.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "")
                .Where(word => !string.IsNullOrEmpty(word))
                .GroupBy(word => word)
                .Select(g => new { Archetype = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToList();
            Console.WriteLine("20. Архетипы персонажей Джонни Деппа:");
            Console.WriteLine(string.Join(Environment.NewLine, deppArchetypes.Select(x => $"{x.Archetype} - {x.Count}")));
            Console.WriteLine();
        }
    }
}