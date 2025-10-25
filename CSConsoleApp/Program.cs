using System;
using System.Collections.Generic;
using System.Linq;

namespace CSConsoleApp
{
    public static class Program
    {
        public static void Main()
        {
            var currentDirectory = System.IO.Directory.GetCurrentDirectory();
            var filePath = System.IO.Directory.GetFiles(currentDirectory, "*.csv").First();

            if (string.IsNullOrEmpty(filePath))
            {
                Console.WriteLine("CSV файл не найден в текущей директории.");
                return;
            }

            IReadOnlyList<MovieCredit> movieCredits;
            try
            {
                var parser = new MovieCreditsParser(filePath);
                movieCredits = parser.Parse();
            }
            catch (Exception exc)
            {
                Console.WriteLine($"Не удалось распарсить csv: {exc.Message}");
                return;
            }

            Console.WriteLine("Задание 1: Фильмы Стивена Спилберга");
            var spielbergMovies = movieCredits
                .Where(movie => movie.Crew.Any(crewMember => crewMember.Name == "Steven Spielberg" && crewMember.Job == "Director"))
                .Select(movie => movie.Title);
            Console.WriteLine(string.Join(Environment.NewLine, spielbergMovies));

            Console.WriteLine("\nЗадание 2: Персонажи Тома Хэнкса");
            var tomHanksCharacters = movieCredits
                .SelectMany(movie => movie.Cast)
                .Where(castMember => castMember.Name == "Tom Hanks")
                .Select(castMember => castMember.Character);
            Console.WriteLine(string.Join(Environment.NewLine, tomHanksCharacters));

            Console.WriteLine("\nЗадание 3: Топ-5 фильмов по количеству актеров");
            var top5MoviesByCastSize = movieCredits
                .OrderByDescending(movie => movie.Cast.Count)
                .Take(5)
                .Select(movie => $"{movie.Title} - {movie.Cast.Count} актеров");
            Console.WriteLine(string.Join(Environment.NewLine, top5MoviesByCastSize));

            Console.WriteLine("\nЗадание 4: Топ-10 самых востребованных актеров");
            var top10Actors = movieCredits
                .SelectMany(movie => movie.Cast)
                .GroupBy(castMember => castMember.Name)
                .Select(group => new { ActorName = group.Key, MovieCount = group.Count() })
                .OrderByDescending(actor => actor.MovieCount)
                .Take(10);
            Console.WriteLine(string.Join(Environment.NewLine, top10Actors.Select(a => $"{a.ActorName} - {a.MovieCount} фильмов")));

            Console.WriteLine("\nЗадание 5: Уникальные департаменты");
            var uniqueDepartments = movieCredits
                .SelectMany(movie => movie.Crew)
                .Select(crewMember => crewMember.Department)
                .Distinct();
            Console.WriteLine(string.Join(Environment.NewLine, uniqueDepartments));

            Console.WriteLine("\nЗадание 6: Фильмы с музыкой Ханса Циммера");
            var zimmerMovies = movieCredits
                .Where(movie => movie.Crew.Any(c => c.Name == "Hans Zimmer" && c.Job == "Original Music Composer"))
                .Select(movie => movie.Title);
            Console.WriteLine(string.Join(Environment.NewLine, zimmerMovies));

            Console.WriteLine("\nЗадание 7: Словарь [ID фильма -> Режиссер] (первые 10)");
            var directorDictionary = movieCredits
                .ToDictionary(
                    movie => movie.MovieId,
                    movie => movie.Crew.FirstOrDefault(c => c.Job == "Director")?.Name ?? "Не указан"
                );
            foreach (var entry in directorDictionary.Take(10))
            {
                Console.WriteLine($"ID: {entry.Key}, Режиссер: {entry.Value}");
            }

            Console.WriteLine("\nЗадание 8: Фильмы, где снимались Брэд Питт и Джордж Клуни");
            var pittClooneyMovies = movieCredits
                .Where(movie => movie.Cast.Any(c => c.Name == "Brad Pitt") && movie.Cast.Any(c => c.Name == "George Clooney"))
                .Select(movie => movie.Title);
            Console.WriteLine(string.Join(Environment.NewLine, pittClooneyMovies));

            Console.WriteLine("\nЗадание 9: Всего человек в департаменте 'Camera'");
            var cameraDepartmentCount = movieCredits
                .SelectMany(movie => movie.Crew)
                .Count(crewMember => crewMember.Department == "Camera");
            Console.WriteLine($"Всего записей в департаменте 'Camera': {cameraDepartmentCount}");

            Console.WriteLine("\nЗадание 10: Люди, бывшие и актерами, и съемочной группой в 'Титанике'");
            var titanicMovie = movieCredits.FirstOrDefault(m => m.Title == "Titanic");
            if (titanicMovie != null)
            {
                var titanicCastIds = titanicMovie.Cast.Select(c => c.Id).ToHashSet();
                var titanicCrewAndCast = titanicMovie.Crew
                    .Where(crewMember => titanicCastIds.Contains(crewMember.Id))
                    .Select(crewMember => crewMember.Name)
                    .Distinct();
                Console.WriteLine(string.Join(Environment.NewLine, titanicCrewAndCast));
            }
            else
            {
                Console.WriteLine("Фильм 'Titanic' не найден.");
            }

            Console.WriteLine("\nЗадание 11: Топ-5 соратников Квентина Тарантино (не актеры)");
            var tarantinoMoviesIds = movieCredits
                .Where(m => m.Crew.Any(c => c.Name == "Quentin Tarantino" && c.Job == "Director"))
                .Select(m => m.MovieId)
                .ToHashSet();

            var tarantinoInnerCircle = movieCredits
                .Where(m => tarantinoMoviesIds.Contains(m.MovieId))
                .SelectMany(m => m.Crew)
                .Where(c => c.Name != "Quentin Tarantino")
                .GroupBy(c => c.Name)
                .Select(g => new { Name = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(5);
            Console.WriteLine(string.Join(Environment.NewLine, tarantinoInnerCircle.Select(p => $"{p.Name} - {p.Count} раз")));

            Console.WriteLine("\nЗадание 12: Топ-10 самых частых экранных дуэтов");
            var actorPairs = movieCredits
                .SelectMany(movie =>
                    from actor1 in movie.Cast
                    from actor2 in movie.Cast
                    where actor1.Id < actor2.Id
                    select string.Compare(actor1.Name, actor2.Name) < 0
                        ? $"{actor1.Name} & {actor2.Name}"
                        : $"{actor2.Name} & {actor1.Name}"
                )
                .GroupBy(pair => pair)
                .Select(g => new { Pair = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Take(10);
            Console.WriteLine(string.Join(Environment.NewLine, actorPairs.Select(p => $"{p.Pair} - {p.Count} раз")));

            Console.WriteLine("\nЗадание 13: Топ-5 членов съемочной группы по числу разных департаментов");
            var mostDiverseCrew = movieCredits
                .SelectMany(m => m.Crew)
                .GroupBy(c => c.Name)
                .Select(g => new { Name = g.Key, DepartmentCount = g.Select(c => c.Department).Distinct().Count() })
                .OrderByDescending(x => x.DepartmentCount)
                .Take(5);
            Console.WriteLine(string.Join(Environment.NewLine, mostDiverseCrew.Select(p => $"{p.Name} - {p.DepartmentCount} департаментов")));

            Console.WriteLine("\nЗадание 14: Фильмы, где один человек был режиссером, сценаристом и продюсером");
            var creativeTrios = movieCredits
                .Where(m => m.Crew
                    .GroupBy(c => c.Name)
                    .Any(g => g.Select(c => c.Job).Contains("Director") &&
                              g.Select(c => c.Job).Contains("Writer") &&
                              g.Select(c => c.Job).Contains("Producer")))
                .Select(m => m.Title);
            Console.WriteLine(string.Join(Environment.NewLine, creativeTrios));

            Console.WriteLine("\nЗадание 15: Актеры в двух шагах от Кевина Бейкона (первые 20)");
            var baconMoviesIds = movieCredits
                .Where(m => m.Cast.Any(c => c.Name == "Kevin Bacon"))
                .Select(m => m.MovieId)
                .ToHashSet();

            var firstDegreeActors = movieCredits
                .Where(m => baconMoviesIds.Contains(m.MovieId))
                .SelectMany(m => m.Cast)
                .Select(c => c.Name)
                .ToHashSet();

            var secondDegreeMoviesIds = movieCredits
                .Where(m => m.Cast.Any(c => firstDegreeActors.Contains(c.Name)))
                .Select(m => m.MovieId)
                .ToHashSet();

            var secondDegreeActors = movieCredits
                .Where(m => secondDegreeMoviesIds.Contains(m.MovieId))
                .SelectMany(m => m.Cast)
                .Select(c => c.Name)
                .Except(firstDegreeActors)
                .Distinct();
            Console.WriteLine(string.Join(", ", secondDegreeActors.Take(20)));

            Console.WriteLine("\nЗадание 16: Средний размер команды для каждого режиссера (топ-10 по числу фильмов)");
            var teamWorkAnalysis = movieCredits
                .Select(m => new { Director = m.Crew.FirstOrDefault(c => c.Job == "Director")?.Name, Movie = m })
                .Where(x => x.Director != null)
                .GroupBy(x => x.Director)
                .Select(g => new
                {
                    Director = g.Key,
                    MovieCount = g.Count(),
                    AvgCastSize = g.Average(x => x.Movie.Cast.Count),
                    AvgCrewSize = g.Average(x => x.Movie.Crew.Count)
                })
                .OrderByDescending(x => x.MovieCount)
                .Take(10);
            foreach (var item in teamWorkAnalysis)
            {
                Console.WriteLine($"{item.Director} ({item.MovieCount} фильмов): ср. актеров - {item.AvgCastSize:F1}, ср. съемочная группа - {item.AvgCrewSize:F1}");
            }

            Console.WriteLine("\nЗадание 17: Основной департамент для людей, бывших и актерами, и в съемочной группе (топ-10)");
            var allCastIds = movieCredits.SelectMany(m => m.Cast).Select(c => c.Id).ToHashSet();
            var universalTalents = movieCredits
                .SelectMany(m => m.Crew)
                .Where(c => allCastIds.Contains(c.Id))
                .GroupBy(c => c.Name)
                .Select(g => new
                {
                    Name = g.Key,
                    MostFrequentDept = g.GroupBy(c => c.Department)
                                        .OrderByDescending(deptGroup => deptGroup.Count())
                                        .First().Key
                })
                .Take(10);
            Console.WriteLine(string.Join(Environment.NewLine, universalTalents.Select(p => $"{p.Name} -> {p.MostFrequentDept}")));

            Console.WriteLine("\nЗадание 18: Люди, работавшие и со Скорсезе, и с Ноланом");
            var scorseseCrew = movieCredits
                .Where(m => m.Crew.Any(c => c.Name == "Martin Scorsese" && c.Job == "Director"))
                .SelectMany(m => m.Crew.Select(c => c.Name).Concat(m.Cast.Select(c => c.Name)))
                .ToHashSet();

            var nolanCrew = movieCredits
                .Where(m => m.Crew.Any(c => c.Name == "Christopher Nolan" && c.Job == "Director"))
                .SelectMany(m => m.Crew.Select(c => c.Name).Concat(m.Cast.Select(c => c.Name)))
                .ToHashSet();

            scorseseCrew.IntersectWith(nolanCrew);
            Console.WriteLine(string.Join(Environment.NewLine, scorseseCrew));

            Console.WriteLine("\nЗадание 19: Ранжирование департаментов по среднему размеру актерского состава");
            var departmentInfluence = movieCredits
                .SelectMany(m => m.Crew.Select(c => new { c.Department, CastSize = m.Cast.Count }))
                .GroupBy(x => x.Department)
                .Select(g => new
                {
                    Department = g.Key,
                    AvgCastSize = g.Average(x => x.CastSize)
                })
                .OrderByDescending(x => x.AvgCastSize);
            Console.WriteLine(string.Join(Environment.NewLine, departmentInfluence.Select(d => $"{d.Department}: {d.AvgCastSize:F1}")));

            Console.WriteLine("\nЗадание 20: 'Архетипы' персонажей Джонни Деппа");
            var deppArchetypes = movieCredits
                .SelectMany(m => m.Cast)
                .Where(c => c.Name == "Johnny Depp" && !string.IsNullOrWhiteSpace(c.Character))
                .Select(c => c.Character.Split(' ')[0])
                .GroupBy(archetype => archetype)
                .Select(g => new { Archetype = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .Where(x => x.Count > 1);
            Console.WriteLine(string.Join(Environment.NewLine, deppArchetypes.Select(a => $"{a.Archetype}: {a.Count} раз")));
        }
    }
}
