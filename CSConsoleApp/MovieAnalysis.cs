using System;
using System.Collections.Generic;
using System.Linq;

namespace CSConsoleApp
{
    public class MovieAnalysis
    {
        private List<MovieCredit> _movies;

        public MovieAnalysis(List<MovieCredit> movies)
        {
            _movies = movies;
        }

        public void PrintAllAnalytics()
        {
            Console.WriteLine("АНАЛИТИКА ФИЛЬМОВ");

            // 1. Фильмы Стивена Спилберга
            Console.WriteLine("\n1. Фильмы Стивена Спилберга:");
            var spielbergMovies = _movies.Where(movie =>
                movie.Crew?.Any(crew =>
                    crew.Job == "Director" && crew.Name.Equals("Steven Spielberg", StringComparison.OrdinalIgnoreCase)
                ) == true
            ).ToList();

            foreach (var movie in spielbergMovies)
            {
                Console.WriteLine($"   - {movie.Title ?? "Unknown"}");
            }
            
            // 2. Персонажи Тома Хэнкса
            Console.WriteLine("\n2. Персонажи Тома Хэнкса:");
            var tomHanksCharacters = _movies
                .SelectMany(movie => movie.Cast ?? new List<CastMember>())
                .Where(cast => cast.Name.Equals("Tom Hanks", StringComparison.OrdinalIgnoreCase))
                .Select(cast => cast.Character)
                .Distinct()
                .ToList();

            foreach (var character in tomHanksCharacters)
            {
                Console.WriteLine($"   - {character}");
            }
           

            // 3. 5 фильмов с самым большим количеством актеров
            Console.WriteLine("\n3. 5 фильмов с самым большим количеством актеров:");
            var moviesWithMostActors = _movies
                .Select(movie => (movie.Title ?? "Unknown", movie.Cast?.Count ?? 0))
                .OrderByDescending(x => x.Item2)
                .Take(5)
                .ToList();

            foreach (var (title, Acount) in moviesWithMostActors)
            {
                Console.WriteLine($"   - {title}: {Acount} актеров");
            }

            // 4. Топ-10 самых востребованных актеров
            Console.WriteLine("\n4. Топ-10 самых востребованных актеров:");
            var topActors = _movies
                .SelectMany(movie => movie.Cast ?? new List<CastMember>())
                .GroupBy(cast => cast.Name)
                .Select(g => (Actor: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            foreach (var (actor, Ecount) in topActors)
            {
                Console.WriteLine($"   - {actor}: {Ecount} фильмов");
            }

            // 5. Уникальные департаменты
            Console.WriteLine("\n5. Уникальные департаменты:");
            var departments = _movies
                .SelectMany(movie => movie.Crew ?? new List<CrewMember>())
                .Select(crew => crew.Department)
                .Where(dept => !string.IsNullOrEmpty(dept))
                .Distinct()
                .OrderBy(dept => dept)
                .ToList();

            foreach (var dept in departments)
            {
                Console.WriteLine($"   - {dept}");
            }

            // 6. Фильмы с Хансом Циммером
            Console.WriteLine("\n6. Фильмы с Хансом Циммером как композитором:");
            var zimmerMovies = _movies.Where(movie =>
                movie.Crew?.Any(crew =>
                    crew.Job == "Original Music Composer" &&
                    crew.Name.Equals("Hans Zimmer", StringComparison.OrdinalIgnoreCase)
                ) == true
            ).ToList();

            foreach (var movie in zimmerMovies)
            {
                Console.WriteLine($"   - {movie.Title ?? "Unknown"}");
            }


            // 7. Словарь режиссеров
            Console.WriteLine("\n7. Словарь режиссеров (первые 10 записей):");
            var directorDict = new Dictionary<int, string>();
            foreach (var movie in _movies)
            {
                var director = movie.Crew?.FirstOrDefault(crew => crew.Job == "Director")?.Name ?? "Unknown";
                directorDict[movie.MovieId] = director;
            }

            int countShown = 0;
            foreach (var kvp in directorDict)
            {
                if (countShown++ >= 10) break;
                Console.WriteLine($"   - Фильм ID {kvp.Key}: {kvp.Value}");
            }

            // 8. Фильмы с Брэдом Питтом и Джорджем Клуни
            Console.WriteLine("\n8. Фильмы с Брэдом Питтом и Джорджем Клуни:");
            var bothActorsMovies = _movies.Where(movie =>
            {
                var castNames = movie.Cast?.Select(c => c.Name).ToList() ?? new List<string>();
                return castNames.Contains("Brad Pitt", StringComparer.OrdinalIgnoreCase) &&
                       castNames.Contains("George Clooney", StringComparer.OrdinalIgnoreCase);
            }).ToList();

 
            foreach (var movie in bothActorsMovies)
            {
                Console.WriteLine($"   - {movie.Title ?? "Unknown"}");
            }
            
 

            // 9. Люди в департаменте Camera
            Console.WriteLine("\n9. Всего людей в департаменте Camera:");
            var cameraPeople = _movies
                .SelectMany(movie => movie.Crew ?? new List<CrewMember>())
                .Where(crew => crew.Department?.Equals("Camera", StringComparison.OrdinalIgnoreCase) == true)
                .Select(crew => crew.Id)
                .Distinct()
                .Count();
            Console.WriteLine($"   - {cameraPeople} человек");

            // 10. Люди в Титанике
            Console.WriteLine("\n10. Люди в 'Титанике' в актерском составе и съемочной группе:");
            var titanicMovie = _movies.FirstOrDefault(m =>
                m.Title?.Equals("Titanic", StringComparison.OrdinalIgnoreCase) == true);

            var castIds = titanicMovie.Cast?.Select(c => c.Id).ToHashSet() ?? new HashSet<int>();
            var crewIds = titanicMovie.Crew?.Select(c => c.Id).ToHashSet() ?? new HashSet<int>();
            var commonIds = castIds.Intersect(crewIds);

            foreach (var id in commonIds)
            {
                var person = titanicMovie.Cast?.FirstOrDefault(c => c.Id == id)?.Name ??
                            titanicMovie.Crew?.FirstOrDefault(c => c.Id == id)?.Name;
                if (person != null) Console.WriteLine($"   - {person}");
            }            


            // 11. Внутренний круг Квентина Тарантино
            Console.WriteLine("\n11. Внутренний круг Квентина Тарантино (топ-5):");
            var tarantinoMovies = _movies.Where(movie =>
                movie.Crew?.Any(crew => crew.Job == "Director" && crew.Name.Equals("Quentin Tarantino", StringComparison.OrdinalIgnoreCase)) == true
            ).ToList();

            var tarantinoCircle = tarantinoMovies
                .SelectMany(movie => movie.Crew ?? new List<CrewMember>())
                .Where(crew => !crew.Job.Equals("Director", StringComparison.OrdinalIgnoreCase))
                .GroupBy(crew => new { crew.Id, crew.Name })
                .Select(g => (Name: g.Key.Name, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            foreach (var (name, Mcount) in tarantinoCircle)
            {
                Console.WriteLine($"   - {name}: {Mcount} совместных фильмов");
            }

            // 12. Топ-10 актерских дуэтов
            Console.WriteLine("\n12. Топ-10 актерских дуэтов:");
            var allActorPairs = new List<(string, string)>();
            foreach (var movie in _movies.Where(m => m.Cast?.Count >= 2))
            {
                var cast = movie.Cast.OrderBy(c => c.Name).ToList();
                for (int i = 0; i < cast.Count; i++)
                {
                    for (int j = i + 1; j < cast.Count; j++)
                    {
                        allActorPairs.Add((cast[i].Name, cast[j].Name));
                    }
                }
            }

            var topDuos = allActorPairs
                .GroupBy(pair => pair)
                .Select(g => (Duo: g.Key, Count: g.Count()))
                .OrderByDescending(x => x.Count)
                .Take(10)
                .ToList();

            foreach (var ((actor1, actor2), M2count) in topDuos)
            {
                Console.WriteLine($"   - {actor1} & {actor2}: {M2count} совместных фильмов");
            }

            // 13. Самые разнообразные карьеры (5 человек)
            Console.WriteLine("\n13. Члены съемочной группы с наибольшим разнообразием департаментов:");
            var diverseCrew = _movies
                .SelectMany(movie => movie.Crew ?? new List<CrewMember>())
                .GroupBy(crew => new { crew.Id, crew.Name })
                .Select(g => (Name: g.Key.Name, DeptCount: g.Select(c => c.Department).Distinct().Count()))
                .OrderByDescending(x => x.DeptCount)
                .Take(5)
                .ToList();

            foreach (var (name, Dcount) in diverseCrew)
            {
                Console.WriteLine($"   - {name}: {Dcount} различных департаментов");
            }

            // 14. Творческие трио
            Console.WriteLine("\n14. Фильмы с творческими трио (режиссер-сценарист-продюсер):");
            var trioFilms = _movies.Where(movie =>
            {
                var crew = movie.Crew ?? new List<CrewMember>();
                var personGroups = crew
                    .Where(c => c.Job == "Director" || c.Job == "Writer" || c.Job == "Producer")
                    .GroupBy(c => c.Id)
                    .Where(g => g.Count() >= 3);
                return personGroups.Any();
            }).ToList();


            foreach (var movie in trioFilms)
            {
                Console.WriteLine($"   - {movie.Title ?? "Unknown"}");
            }
            


            // 15. Два шага до Кевина Бейкона
            Console.WriteLine("\n15. Актеры в двух шагах от Кевина Бейкона:(первые 10)");
            var kevinBacon = "Kevin Bacon";

            // Шаг 1: Актеры, снимавшиеся с Кевином Бейконом
            var step1Actors = _movies
                .Where(movie => movie.Cast?.Any(c => c.Name.Equals(kevinBacon, StringComparison.OrdinalIgnoreCase)) == true)
                .SelectMany(movie => movie.Cast?.Where(c => !c.Name.Equals(kevinBacon, StringComparison.OrdinalIgnoreCase)) ?? new List<CastMember>())
                .Select(c => c.Name)
                .Distinct()
                .ToList();

            // Шаг 2: Актеры, снимавшиеся с актерами из шага 1
            var step2Actors = _movies
                .Where(movie => movie.Cast?.Any(c => step1Actors.Contains(c.Name)) == true)
                .SelectMany(movie => movie.Cast ?? new List<CastMember>())
                .Where(c => !c.Name.Equals(kevinBacon, StringComparison.OrdinalIgnoreCase) && !step1Actors.Contains(c.Name))
                .Select(c => c.Name)
                .Distinct()
                .ToList();

            int count = 0;
            foreach (var actor in step2Actors)
            {
                if (count++ >= 10) break;
                Console.WriteLine($"   - {actor}");
            }

          

            // 16. Командная работа режиссеров
            Console.WriteLine("\n16. Статистика команд режиссеров (топ-5 по размеру команд):");
            var directorStats = _movies
                .Where(movie => movie.Crew?.Any(c => c.Job == "Director") == true)
                .GroupBy(movie => movie.Crew.First(c => c.Job == "Director").Name)
                .Select(g => (Director: g.Key, AvgCast: g.Average(m => m.Cast?.Count ?? 0), AvgCrew: g.Average(m => m.Crew?.Count ?? 0)))
                .OrderByDescending(x => x.AvgCast + x.AvgCrew)
                .Take(5)
                .ToList();

            foreach (var (director, avgCast, avgCrew) in directorStats)
            {
                Console.WriteLine($"   - {director}: {avgCast:F1} актеров, {avgCrew:F1} crew в среднем");
            }

            // 17. Универсальные люди
            Console.WriteLine("\n17. Универсальные люди (актеры и члены съемочной группы, топ-5):");
            var allPeople = new List<PersonRecord>();
            foreach (var movie in _movies)
            {
                if (movie.Cast != null)
                {
                    allPeople.AddRange(movie.Cast.Select(c => new PersonRecord { Id = c.Id, Name = c.Name, Role = "Actor" }));
                }
                if (movie.Crew != null)
                {
                    allPeople.AddRange(movie.Crew.Select(c => new PersonRecord { Id = c.Id, Name = c.Name, Role = c.Department }));
                }
            }

            var universalPeople = allPeople
                .GroupBy(x => new { x.Id, x.Name })
                .Where(g => g.Select(x => x.Role).Distinct().Count() > 1)
                .Select(g =>
                {
                    var departments = g.Where(x => x.Role != "Actor").Select(x => x.Role);
                    var mostFrequentDept = departments.GroupBy(d => d).OrderByDescending(g2 => g2.Count()).First().Key;
                    return (Name: g.Key.Name, Department: mostFrequentDept, DeptCount: departments.Distinct().Count());
                })
                .OrderByDescending(x => x.DeptCount)
                .Take(5)
                .ToList();

            foreach (var (name, dept, deptCount) in universalPeople)
            {
                Console.WriteLine($"   - {name}: чаще всего в {dept} ({deptCount} департаментов)");
            }

            // 18. Пересечение элитных клубов
            Console.WriteLine("\n18. Люди, работавшие и со Скорсезе, и с Ноланом:(первые 10)");
            var scorsesePeople = new HashSet<int>();
            var nolanPeople = new HashSet<int>();

            foreach (var movie in _movies)
            {
                if (movie.Crew?.Any(c => c.Job == "Director" && c.Name.Equals("Martin Scorsese", StringComparison.OrdinalIgnoreCase)) == true)
                {
                    if (movie.Cast != null) foreach (var c in movie.Cast) scorsesePeople.Add(c.Id);
                    if (movie.Crew != null) foreach (var c in movie.Crew) scorsesePeople.Add(c.Id);
                }

                if (movie.Crew?.Any(c => c.Job == "Director" && c.Name.Equals("Christopher Nolan", StringComparison.OrdinalIgnoreCase)) == true)
                {
                    if (movie.Cast != null) foreach (var c in movie.Cast) nolanPeople.Add(c.Id);
                    if (movie.Crew != null) foreach (var c in movie.Crew) nolanPeople.Add(c.Id);
                }
            }

            var commonPeopleIds = scorsesePeople.Intersect(nolanPeople);
            var commonPeopleNames = new HashSet<string>();

            foreach (var movie in _movies)
            {
                if (movie.Cast != null)
                {
                    foreach (var cast in movie.Cast.Where(c => commonPeopleIds.Contains(c.Id)))
                        commonPeopleNames.Add(cast.Name);
                }
                if (movie.Crew != null)
                {
                    foreach (var crew in movie.Crew.Where(c => commonPeopleIds.Contains(c.Id)))
                        commonPeopleNames.Add(crew.Name);
                }
            }

            int r = 0;
            foreach (var name in commonPeopleNames)
            {
                if (r++ >= 10) break;
                Console.WriteLine($"   - {name}");
            }


            // 19. Скрытое влияние департаментов
            Console.WriteLine("\n19. Департаменты по среднему размеру актерского состава:");
            var deptStats = new List<DeptStat>();
            foreach (var movie in _movies)
            {
                var castSize = movie.Cast?.Count ?? 0;
                if (movie.Crew != null)
                {
                    foreach (var crew in movie.Crew.Where(c => !string.IsNullOrEmpty(c.Department)))
                    {
                        deptStats.Add(new DeptStat { Department = crew.Department, CastSize = castSize });
                    }
                }
            }

            var deptInfluence = deptStats
                .GroupBy(x => x.Department)
                .Select(g => (Department: g.Key, AvgCast: g.Average(x => x.CastSize)))
                .OrderByDescending(x => x.AvgCast)
                .ToList();

            foreach (var (dept, avgCast) in deptInfluence)
            {
                Console.WriteLine($"   - {dept}: {avgCast:F1} актеров в среднем");
            }

            // 20. Архетипы Джонни Деппа
            Console.WriteLine("\n20. Архетипы персонажей Джонни Деппа:");
            var deppRoles = _movies
                .SelectMany(movie => movie.Cast ?? new List<CastMember>())
                .Where(cast => cast.Name.Equals("Johnny Depp", StringComparison.OrdinalIgnoreCase))
                .Select(cast => cast.Character)
                .Where(character => !string.IsNullOrEmpty(character))
                .ToList();

            var archetypes = new Dictionary<string, int>();
            foreach (var role in deppRoles)
            {
                var firstSpace = role.IndexOf(' ');
                var firstWord = firstSpace > 0 ? role.Substring(0, firstSpace) : role;
                var archetype = firstWord.Trim();

                if (archetypes.ContainsKey(archetype))
                    archetypes[archetype]++;
                else
                    archetypes[archetype] = 1;
            }

            foreach (var (archetype, freq) in archetypes.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"   - {archetype}: {freq} ролей");
            }
        }

        private class PersonRecord
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
            public string Role { get; set; } = "";
        }

        private class DeptStat
        {
            public string Department { get; set; } = "";
            public int CastSize { get; set; }
        }
    }
}