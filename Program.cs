using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Newtonsoft.Json;

public class Movie
{
    public int MovieId { get; set; }
    public string Title { get; set; }
    public List<CastMember> Cast { get; set; }
    public List<CrewMember> Crew { get; set; }
}

public class CastMember
{
    [JsonProperty("id")]
    public int Id { get; set; }
    [JsonProperty("name")]
    public string Name { get; set; }
    [JsonProperty("character")]
    public string Character { get; set; }
}

public class CrewMember
{
    [JsonProperty("id")]
    public int Id { get; set; }
    [JsonProperty("name")]
    public string Name { get; set; }
    [JsonProperty("department")]
    public string Department { get; set; }
    [JsonProperty("job")]
    public string Job { get; set; }
}

public class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    public static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    public static List<string> SimpleCsvParse(string line)
    {
        var result = new List<string>();
        var currentPart = new StringBuilder();
        var inQuotes = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"')
            {
                if (i + 1 < line.Length && line[i + 1] == '"')
                {
                    currentPart.Append('"');
                    i++;
                }
                else
                {
                    inQuotes = !inQuotes;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentPart.ToString());
                currentPart.Clear();
            }
            else
            {
                currentPart.Append(c);
            }
        }
        result.Add(currentPart.ToString());
        return result;
    }


    public static void Main(string[] args)
    {
        var lines = File.ReadAllLines("tmdb_5000_credits.csv").Skip(1);

        var movies = lines.Select(line =>
        {
            var columns = SimpleCsvParse(line);
            return new Movie
            {
                MovieId = int.Parse(columns[0]),
                Title = columns[1],
                Cast = JsonConvert.DeserializeObject<List<CastMember>>(columns[2]) ?? new List<CastMember>(),
                Crew = JsonConvert.DeserializeObject<List<CrewMember>>(columns[3]) ?? new List<CrewMember>()
            };
        }).ToList();

        MessageBox(new IntPtr(0), "Parsing Complete! Results will be saved to output.txt.", "Info", 0);

        var outputBuilder = new StringBuilder();

        outputBuilder.AppendLine("--- 1. Найти все фильмы, снятые режиссером 'Steven Spielberg' ---");
        var spielbergMovies = movies
            .Where(m => m.Crew.Any(c => c.Name == "Steven Spielberg" && c.Job == "Director"))
            .Select(m => m.Title);
        spielbergMovies.ToList().ForEach(title => outputBuilder.AppendLine(title));

        outputBuilder.AppendLine("\n--- 2. Получить список всех персонажей, которых сыграл актер 'Tom Hanks' ---");
        var tomHanksCharacters = movies
            .SelectMany(m => m.Cast)
            .Where(c => c.Name == "Tom Hanks")
            .Select(c => c.Character);
        tomHanksCharacters.ToList().ForEach(character => outputBuilder.AppendLine(character));

        outputBuilder.AppendLine("\n--- 3. Найти 5 фильмов с самым большим количеством актеров в составе ---");
        var top5MoviesByCastSize = movies
            .OrderByDescending(m => m.Cast.Count)
            .Take(5)
            .Select(m => $"{m.Title} ({m.Cast.Count} актеров)");
        top5MoviesByCastSize.ToList().ForEach(info => outputBuilder.AppendLine(info));

        outputBuilder.AppendLine("\n--- 4. Найти топ-10 самых востребованных актеров (по количеству фильмов) ---");
        var top10Actors = movies
            .SelectMany(m => m.Cast)
            .GroupBy(c => c.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10);
        top10Actors.ToList().ForEach(a => outputBuilder.AppendLine($"{a.Name} ({a.Count} фильмов)"));

        outputBuilder.AppendLine("\n--- 5. Получить список всех уникальных департаментов (department) съемочной группы ---");
        var uniqueDepartments = movies
            .SelectMany(m => m.Crew)
            .Select(c => c.Department)
            .Distinct();
        uniqueDepartments.ToList().ForEach(dept => outputBuilder.AppendLine(dept));

        outputBuilder.AppendLine("\n--- 6. Найти все фильмы, где 'Hans Zimmer' был композитором (Original Music Composer) ---");
        var hansZimmerMovies = movies
            .Where(m => m.Crew.Any(c => c.Name == "Hans Zimmer" && c.Job == "Original Music Composer"))
            .Select(m => m.Title);
        hansZimmerMovies.ToList().ForEach(title => outputBuilder.AppendLine(title));

        outputBuilder.AppendLine("\n--- 7. Создать словарь, где ключ — ID фильма, а значение — имя режиссера ---");
        var movieIdToDirector = movies
            .Where(m => m.Crew.Any(c => c.Job == "Director"))
            .ToDictionary(
                m => m.MovieId,
                m => m.Crew.First(c => c.Job == "Director").Name
            );
        movieIdToDirector.ToList().ForEach(kvp => outputBuilder.AppendLine($"ID: {kvp.Key}, Режиссер: {kvp.Value}"));

        outputBuilder.AppendLine("\n--- 8. Найти фильмы, где в актерском составе есть и 'Brad Pitt', и 'George Clooney' ---");
        var pittClooneyMovies = movies
            .Where(m => m.Cast.Any(c => c.Name == "Brad Pitt") && m.Cast.Any(c => c.Name == "George Clooney"))
            .Select(m => m.Title);
        pittClooneyMovies.ToList().ForEach(title => outputBuilder.AppendLine(title));

        outputBuilder.AppendLine("\n--- 9. Посчитать, сколько всего человек работает в департаменте 'Camera' по всем фильмам ---");
        var cameraDepartmentCount = movies
            .SelectMany(m => m.Crew)
            .Count(c => c.Department == "Camera");
        outputBuilder.AppendLine($"Всего в департаменте 'Camera': {cameraDepartmentCount}");

        outputBuilder.AppendLine("\n--- 10. Найти всех людей, которые в фильме 'Titanic' были одновременно и в съемочной группе, и в списке актеров ---");
        var titanicMovie = movies.FirstOrDefault(m => m.Title == "Titanic");
        if (titanicMovie != null)
        {
            var titanicCastIds = titanicMovie.Cast.Select(c => c.Id);
            var titanicCrewIds = titanicMovie.Crew.Select(c => c.Id);
            var commonIds = titanicCastIds.Intersect(titanicCrewIds);
            var commonPeople = titanicMovie.Cast.Where(c => commonIds.Contains(c.Id)).Select(c => c.Name);
            commonPeople.ToList().ForEach(name => outputBuilder.AppendLine(name));
        }
        
        outputBuilder.AppendLine("\n--- 11. 'Внутренний круг' Quentin Tarantino: топ-5 членов съемочной группы ---");
        var tarantinoMoviesIds = movies
            .Where(m => m.Crew.Any(c => c.Name == "Quentin Tarantino" && c.Job == "Director"))
            .Select(m => m.MovieId)
            .ToHashSet();
        var tarantinoInnerCircle = movies
            .Where(m => tarantinoMoviesIds.Contains(m.MovieId))
            .SelectMany(m => m.Crew)
            .Where(c => c.Name != "Quentin Tarantino")
            .GroupBy(c => c.Name)
            .Select(g => new { Name = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(5);
        tarantinoInnerCircle.ToList().ForEach(p => outputBuilder.AppendLine($"{p.Name} ({p.Count} раз)"));
        
        outputBuilder.AppendLine("\n--- 12. Экранные 'дуэты': Найти 10 пар актеров, которые чаще всего снимались вместе ---");
        var actorPairs = movies
            .SelectMany(m =>
                from c1 in m.Cast
                from c2 in m.Cast
                where c1.Id < c2.Id
                select new { Actor1 = c1.Name, Actor2 = c2.Name })
            .GroupBy(pair => pair)
            .Select(g => new { Pair = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count)
            .Take(10);
        actorPairs.ToList().ForEach(p => outputBuilder.AppendLine($"{p.Pair.Actor1} & {p.Pair.Actor2} ({p.Count} раз)"));

        outputBuilder.AppendLine("\n--- 13. 'Индекс разнообразия': Найти 5 членов съемочной группы с наибольшим количеством департаментов ---");
        var versatileCrew = movies
            .SelectMany(m => m.Crew)
            .GroupBy(c => c.Name)
            .Select(g => new
            {
                Name = g.Key,
                DepartmentCount = g.Select(c => c.Department).Distinct().Count()
            })
            .OrderByDescending(x => x.DepartmentCount)
            .Take(5);
        versatileCrew.ToList().ForEach(p => outputBuilder.AppendLine($"{p.Name} ({p.DepartmentCount} департаментов)"));

        outputBuilder.AppendLine("\n--- 14. 'Творческие трио': фильмы, где один человек был режиссером, сценаристом и продюсером ---");
        var creativeTrios = movies
            .Where(m => m.Crew
                .GroupBy(c => c.Name)
                .Any(g => g.Select(c => c.Job).Intersect(new[] { "Director", "Writer", "Producer" }).Count() == 3))
            .Select(m => m.Title);
        creativeTrios.ToList().ForEach(title => outputBuilder.AppendLine(title));

        outputBuilder.AppendLine("\n--- 15. Два шага до Кевина Бейкона ---");
        var baconCoStarIds = movies
            .Where(m => m.Cast.Any(c => c.Name == "Kevin Bacon"))
            .SelectMany(m => m.Cast)
            .Select(c => c.Id)
            .Distinct()
            .ToHashSet();

        var twoStepsAwayIds = movies
            .Where(m => m.Cast.Any(c => baconCoStarIds.Contains(c.Id)))
            .SelectMany(m => m.Cast)
            .Select(c => c.Id)
            .Distinct()
            .Except(baconCoStarIds)
            .ToHashSet();

        var twoStepsAwayNames = movies
            .SelectMany(m => m.Cast)
            .Where(c => twoStepsAwayIds.Contains(c.Id))
            .Select(c => c.Name)
            .Distinct();
        twoStepsAwayNames.Take(20).ToList().ForEach(name => outputBuilder.AppendLine(name));
        
        outputBuilder.AppendLine("\n--- 16. Анализ 'командной работы': средний размер актерского состава и съемочной группы по режиссеру ---");
        var teamWorkAnalysis = movies
            .Where(m => m.Crew.Any(c => c.Job == "Director"))
            .Select(m => new
            {
                Director = m.Crew.First(c => c.Job == "Director").Name,
                m.Cast.Count,
                CrewCount = m.Crew.Count
            })
            .GroupBy(x => x.Director)
            .Select(g => new
            {
                Director = g.Key,
                AvgCastSize = g.Average(x => x.Count),
                AvgCrewSize = g.Average(x => x.CrewCount)
            })
            .OrderByDescending(x => x.AvgCastSize);
        teamWorkAnalysis.Take(10).ToList().ForEach(d => outputBuilder.AppendLine($"{d.Director}: Avg Cast={d.AvgCastSize:F2}, Avg Crew={d.AvgCrewSize:F2}"));

        outputBuilder.AppendLine("\n--- 17. Карьерный путь 'универсалов': основной департамент для тех, кто был и актером, и в съемочной группе ---");
        var allCastIds = movies.SelectMany(m => m.Cast).Select(c => c.Id).ToHashSet();
        var allCrewIds = movies.SelectMany(m => m.Crew).Select(c => c.Id).ToHashSet();
        var universalIds = allCastIds.Intersect(allCrewIds);

        var universalCareerPaths = movies
            .SelectMany(m => m.Crew)
            .Where(c => universalIds.Contains(c.Id))
            .GroupBy(c => c.Name)
            .Select(g => new
            {
                Name = g.Key,
                TopDepartment = g.GroupBy(c => c.Department)
                                 .OrderByDescending(depGroup => depGroup.Count())
                                 .FirstOrDefault()?.Key ?? "N/A"
            });
        universalCareerPaths.Take(10).ToList().ForEach(p => outputBuilder.AppendLine($"{p.Name} -> {p.TopDepartment}"));

        outputBuilder.AppendLine("\n--- 18. Пересечение 'элитных клубов': люди, работавшие и с Martin Scorsese, и с Christopher Nolan ---");
        var scorseseCollaborators = movies
            .Where(m => m.Crew.Any(c => c.Name == "Martin Scorsese" && c.Job == "Director"))
            .SelectMany(m => m.Crew.Select(cr => cr.Name).Concat(m.Cast.Select(c => c.Name)))
            .Distinct()
            .ToHashSet();

        var nolanCollaborators = movies
            .Where(m => m.Crew.Any(c => c.Name == "Christopher Nolan" && c.Job == "Director"))
            .SelectMany(m => m.Crew.Select(cr => cr.Name).Concat(m.Cast.Select(c => c.Name)))
            .Distinct()
            .ToHashSet();
            
        var intersection = scorseseCollaborators.Intersect(nolanCollaborators);
        intersection.ToList().ForEach(name => outputBuilder.AppendLine(name));

        outputBuilder.AppendLine("\n--- 19. 'Скрытое влияние': Ранжирование департаментов по среднему количеству актеров в фильмах ---");
        var departmentInfluence = movies
            .SelectMany(m => m.Crew.Select(c => c.Department).Distinct().Select(d => new { Department = d, CastCount = m.Cast.Count }))
            .GroupBy(x => x.Department)
            .Select(g => new
            {
                Department = g.Key,
                AvgCastSize = g.Average(x => x.CastCount)
            })
            .OrderByDescending(x => x.AvgCastSize);
        departmentInfluence.ToList().ForEach(d => outputBuilder.AppendLine($"{d.Department}: {d.AvgCastSize:F2}"));

        outputBuilder.AppendLine("\n--- 20. 'Архетипы' персонажей Johnny Depp ---");
        var deppArchetypes = movies
            .SelectMany(m => m.Cast)
            .Where(c => c.Name == "Johnny Depp" && !string.IsNullOrEmpty(c.Character))
            .Select(c => c.Character.Split(' ')[0])
            .GroupBy(archetype => archetype)
            .Select(g => new { Archetype = g.Key, Count = g.Count() })
            .OrderByDescending(x => x.Count);
        deppArchetypes.ToList().ForEach(a => outputBuilder.AppendLine($"{a.Archetype}: {a.Count}"));

        File.WriteAllText("output.txt", outputBuilder.ToString());
    }
}