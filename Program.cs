using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Newtonsoft.Json;

class CastEntry
{
    public int? cast_id { get; set; }
    public string character { get; set; }
    public string credit_id { get; set; }
    public int? gender { get; set; }
    public int id { get; set; }
    public string name { get; set; }
    public int? order { get; set; }
}

class CrewEntry
{
    public string credit_id { get; set; }
    public string department { get; set; }
    public int? gender { get; set; }
    public int id { get; set; }
    public string job { get; set; }
    public string name { get; set; }
}

class Movie
{
    public int movie_id { get; set; }
    public string title { get; set; }
    public List<CastEntry> cast { get; set; }
    public List<CrewEntry> crew { get; set; }
}

class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    static void WL(StreamWriter sw, string s)
    {
        Console.WriteLine(s);
        sw.WriteLine(s);
    }

    static List<string> SplitCsvLine(string s)
    {
        List<string> r = new List<string>();
        StringBuilder cur = new StringBuilder();
        bool inQuotes = false;
        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (c == '"')
            {
                if (inQuotes)
                {
                    if (i + 1 < s.Length && s[i + 1] == '"')
                    {
                        cur.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    inQuotes = true;
                }
            }
            else if (c == ',' && !inQuotes)
            {
                r.Add(cur.ToString());
                cur.Clear();
            }
            else
            {
                cur.Append(c);
            }
        }
        r.Add(cur.ToString());
        return r;
    }

    static string FirstWord(string s)
    {
        if (string.IsNullOrWhiteSpace(s)) return "";
        s = s.Trim();
        int i = s.IndexOf(' ');
        string w = i < 0 ? s : s.Substring(0, i);
        char[] bad = new char[] { '.', ',', ';', '!', '?', '"', '\'', '(', ')', '[', ']', '{', '}', '/', '\\', ':', '-', '_' };
        return w.Trim(bad);
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        string path = args.Length > 0 ? args[0] : "tmdb_5000_credits.csv";
        string outPath = args.Length > 1 ? args[1] : "parser_results.txt";

        List<Movie> movies = new List<Movie>();
        using (var sr = new StreamReader(path, Encoding.UTF8))
        {
            string header = sr.ReadLine();
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                List<string> f = SplitCsvLine(line);
                int id = int.Parse(f[0]);
                string title = f[1];
                List<CastEntry> cast = JsonConvert.DeserializeObject<List<CastEntry>>(f[2]);
                List<CrewEntry> crew = JsonConvert.DeserializeObject<List<CrewEntry>>(f[3]);
                Movie m = new Movie();
                m.movie_id = id;
                m.title = title;
                m.cast = cast ?? new List<CastEntry>();
                m.crew = crew ?? new List<CrewEntry>();
                movies.Add(m);
            }
        }

        using (var sw = new StreamWriter(outPath, false, Encoding.UTF8))
        {
            WL(sw, "Найти все фильмы, снятые режиссером \"Steven Spielberg\":");
            List<string> spielberg = new List<string>();
            foreach (Movie m in movies)
            {
                bool ok = false;
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Director" && c.name == "Steven Spielberg") { ok = true; break; }
                }
                if (ok) spielberg.Add(m.title);
            }
            foreach (string t in spielberg.OrderBy(x => x)) WL(sw, t);
            WL(sw, "");

            WL(sw, "Получить список всех персонажей, которых сыграл актер \"Tom Hanks\":");
            HashSet<string> tom = new HashSet<string>();
            foreach (Movie m in movies)
            {
                foreach (CastEntry c in m.cast)
                {
                    if (c.name == "Tom Hanks" && !string.IsNullOrWhiteSpace(c.character)) tom.Add(c.character);
                }
            }
            foreach (string ch in tom.OrderBy(x => x)) WL(sw, ch);
            WL(sw, "");

            WL(sw, "Найти 5 фильмов с самым большим количеством актеров в составе:");
            List<Tuple<string, int>> castSizes = new List<Tuple<string, int>>();
            foreach (Movie m in movies) castSizes.Add(Tuple.Create(m.title, m.cast.Count));
            castSizes.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            for (int i = 0; i < 5 && i < castSizes.Count; i++) WL(sw, castSizes[i].Item1 + " = " + castSizes[i].Item2);
            WL(sw, "");

            WL(sw, "Найти топ-10 самых востребованных актеров (по количеству фильмов):");
            Dictionary<string, HashSet<int>> actorMovies = new Dictionary<string, HashSet<int>>();
            foreach (Movie m in movies)
            {
                HashSet<string> seen = new HashSet<string>();
                foreach (CastEntry c in m.cast)
                {
                    if (string.IsNullOrWhiteSpace(c.name)) continue;
                    if (seen.Add(c.name))
                    {
                        if (!actorMovies.ContainsKey(c.name)) actorMovies[c.name] = new HashSet<int>();
                        actorMovies[c.name].Add(m.movie_id);
                    }
                }
            }
            List<Tuple<string, int>> actorCounts = new List<Tuple<string, int>>();
            foreach (var kv in actorMovies) actorCounts.Add(Tuple.Create(kv.Key, kv.Value.Count));
            actorCounts.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            for (int i = 0; i < 10 && i < actorCounts.Count; i++) WL(sw, actorCounts[i].Item1 + " = " + actorCounts[i].Item2);
            WL(sw, "");

            WL(sw, "Получить список всех уникальных департаментов съемочной группы:");
            HashSet<string> depts = new HashSet<string>();
            foreach (Movie m in movies) foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.department)) depts.Add(c.department);
            foreach (string d in depts.OrderBy(x => x)) WL(sw, d);
            WL(sw, "");

            WL(sw, "Найти все фильмы, где \"Hans Zimmer\" был композитором (Original Music Composer):");
            List<string> zimmer = new List<string>();
            foreach (Movie m in movies)
            {
                bool ok = false;
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Original Music Composer" && c.name == "Hans Zimmer") { ok = true; break; }
                }
                if (ok) zimmer.Add(m.title);
            }
            foreach (string t in zimmer.OrderBy(x => x)) WL(sw, t);
            WL(sw, "");

            WL(sw, "Создать словарь ID фильма -> имя режиссера:");
            Dictionary<int, string> dirById = new Dictionary<int, string>();
            foreach (Movie m in movies)
            {
                string n = "";
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Director") { n = c.name; break; }
                }
                dirById[m.movie_id] = n;
            }
            foreach (var kv in dirById.OrderBy(k => k.Key)) WL(sw, kv.Key + " = " + kv.Value);
            WL(sw, "");

            WL(sw, "Найти фильмы, где в актерском составе есть и \"Brad Pitt\", и \"George Clooney\":");
            foreach (Movie m in movies)
            {
                bool a = false; bool b = false;
                foreach (CastEntry c in m.cast)
                {
                    if (c.name == "Brad Pitt") a = true;
                    if (c.name == "George Clooney") b = true;
                }
                if (a && b) WL(sw, m.title);
            }
            WL(sw, "");

            WL(sw, "Посчитать, сколько всего человек работает в департаменте \"Camera\" по всем фильмам:");
            int cameraTotal = 0;
            foreach (Movie m in movies) foreach (CrewEntry c in m.crew) if (c.department == "Camera") cameraTotal++;
            WL(sw, cameraTotal.ToString());
            WL(sw, "");

            WL(sw, "Найти всех людей, которые в фильме \"Titanic\" были одновременно и в съемочной группе, и в списке актеров:");
            foreach (Movie m in movies)
            {
                if (m.title == "Titanic")
                {
                    HashSet<string> sc = new HashSet<string>();
                    HashSet<string> cc = new HashSet<string>();
                    foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.name)) sc.Add(c.name);
                    foreach (CastEntry c in m.cast) if (!string.IsNullOrWhiteSpace(c.name)) cc.Add(c.name);
                    foreach (string n in sc) if (cc.Contains(n)) WL(sw, n);
                    break;
                }
            }
            WL(sw, "");

            WL(sw, "Найти \"внутренний круг\" режиссера Quentin Tarantino (топ-5 членов съемочной группы, не актеров):");
            HashSet<int> tarantinoMovies = new HashSet<int>();
            foreach (Movie m in movies)
            {
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Director" && c.name == "Quentin Tarantino") { tarantinoMovies.Add(m.movie_id); break; }
                }
            }
            Dictionary<string, int> tarantinoCrewCount = new Dictionary<string, int>();
            foreach (Movie m in movies)
            {
                if (tarantinoMovies.Contains(m.movie_id))
                {
                    HashSet<string> seen = new HashSet<string>();
                    foreach (CrewEntry c in m.crew)
                    {
                        if (string.IsNullOrWhiteSpace(c.name)) continue;
                        if (c.name == "Quentin Tarantino") continue;
                        if (seen.Add(c.name))
                        {
                            if (!tarantinoCrewCount.ContainsKey(c.name)) tarantinoCrewCount[c.name] = 0;
                            tarantinoCrewCount[c.name]++;
                        }
                    }
                }
            }
            List<Tuple<string, int>> tarList = new List<Tuple<string, int>>();
            foreach (var kv in tarantinoCrewCount) tarList.Add(Tuple.Create(kv.Key, kv.Value));
            tarList.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            for (int i = 0; i < 5 && i < tarList.Count; i++) WL(sw, tarList[i].Item1 + " = " + tarList[i].Item2);
            WL(sw, "");

            WL(sw, "Определить экранные \"дуэты\": 10 пар актеров, которые чаще всего снимались вместе:");
            Dictionary<string, int> pairCount = new Dictionary<string, int>();
            foreach (Movie m in movies)
            {
                List<string> names = new List<string>();
                HashSet<string> seenNames = new HashSet<string>();
                foreach (CastEntry c in m.cast)
                {
                    if (!string.IsNullOrWhiteSpace(c.name) && seenNames.Add(c.name)) names.Add(c.name);
                }
                names.Sort(StringComparer.Ordinal);
                for (int i = 0; i < names.Count; i++)
                {
                    for (int j = i + 1; j < names.Count; j++)
                    {
                        string key = names[i] + " & " + names[j];
                        if (!pairCount.ContainsKey(key)) pairCount[key] = 0;
                        pairCount[key]++;
                    }
                }
            }
            List<Tuple<string, int>> pairs = new List<Tuple<string, int>>();
            foreach (var kv in pairCount) pairs.Add(Tuple.Create(kv.Key, kv.Value));
            pairs.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            for (int i = 0; i < 10 && i < pairs.Count; i++) WL(sw, pairs[i].Item1 + " = " + pairs[i].Item2);
            WL(sw, "");

            WL(sw, "Вычислить \"индекс разнообразия\": 5 членов съемочной группы с наибольшим числом различных департаментов:");
            Dictionary<string, HashSet<string>> personDepts = new Dictionary<string, HashSet<string>>();
            foreach (Movie m in movies)
            {
                foreach (CrewEntry c in m.crew)
                {
                    if (string.IsNullOrWhiteSpace(c.name) || string.IsNullOrWhiteSpace(c.department)) continue;
                    if (!personDepts.ContainsKey(c.name)) personDepts[c.name] = new HashSet<string>();
                    personDepts[c.name].Add(c.department);
                }
            }
            List<Tuple<string, int>> diversity = new List<Tuple<string, int>>();
            foreach (var kv in personDepts) diversity.Add(Tuple.Create(kv.Key, kv.Value.Count));
            diversity.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            for (int i = 0; i < 5 && i < diversity.Count; i++) WL(sw, diversity[i].Item1 + " = " + diversity[i].Item2);
            WL(sw, "");

            WL(sw, "Найти \"творческие трио\": фильмы, где один человек был Director, Writer и Producer:");
            foreach (Movie m in movies)
            {
                Dictionary<string, HashSet<string>> jobsByPerson = new Dictionary<string, HashSet<string>>();
                foreach (CrewEntry c in m.crew)
                {
                    if (string.IsNullOrWhiteSpace(c.name) || string.IsNullOrWhiteSpace(c.job)) continue;
                    if (!jobsByPerson.ContainsKey(c.name)) jobsByPerson[c.name] = new HashSet<string>();
                    jobsByPerson[c.name].Add(c.job);
                }
                foreach (var kv in jobsByPerson)
                {
                    if (kv.Value.Contains("Director") && kv.Value.Contains("Writer") && kv.Value.Contains("Producer"))
                    {
                        WL(sw, m.title + " = " + kv.Key);
                    }
                }
            }
            WL(sw, "");

            WL(sw, "Два шага до Кевина Бейкона:");
            HashSet<int> baconMovieIds = new HashSet<int>();
            foreach (Movie m in movies) foreach (CastEntry c in m.cast) if (c.name == "Kevin Bacon") { baconMovieIds.Add(m.movie_id); break; }
            HashSet<string> oneStep = new HashSet<string>();
            foreach (Movie m in movies)
            {
                if (baconMovieIds.Contains(m.movie_id))
                {
                    foreach (CastEntry c in m.cast) if (c.name != "Kevin Bacon" && !string.IsNullOrWhiteSpace(c.name)) oneStep.Add(c.name);
                }
            }
            HashSet<string> twoStep = new HashSet<string>();
            foreach (string a in oneStep)
            {
                if (!actorMovies.ContainsKey(a)) continue;
                foreach (int mid in actorMovies[a])
                {
                    Movie m = movies.Find(x => x.movie_id == mid);
                    foreach (CastEntry c in m.cast)
                    {
                        if (!string.IsNullOrWhiteSpace(c.name)) twoStep.Add(c.name);
                    }
                }
            }
            twoStep.Remove("Kevin Bacon");
            foreach (string a in oneStep) twoStep.Remove(a);
            foreach (string n in twoStep.OrderBy(x => x)) WL(sw, n);
            WL(sw, "");

            WL(sw, "Сгруппировать фильмы по режиссеру и найти средний размер Cast и Crew:");
            Dictionary<string, Tuple<int, int, int>> dirStats = new Dictionary<string, Tuple<int, int, int>>();
            foreach (Movie m in movies)
            {
                List<string> dirs = new List<string>();
                foreach (CrewEntry c in m.crew) if (c.job == "Director" && !string.IsNullOrWhiteSpace(c.name)) if (!dirs.Contains(c.name)) dirs.Add(c.name);
                foreach (string d in dirs)
                {
                    if (!dirStats.ContainsKey(d)) dirStats[d] = Tuple.Create(0, 0, 0);
                    var t = dirStats[d];
                    dirStats[d] = Tuple.Create(t.Item1 + m.cast.Count, t.Item2 + m.crew.Count, t.Item3 + 1);
                }
            }
            foreach (var kv in dirStats.OrderBy(k => k.Key))
            {
                double avgCast = (double)kv.Value.Item1 / kv.Value.Item3;
                double avgCrew = (double)kv.Value.Item2 / kv.Value.Item3;
                WL(sw, kv.Key + " = " + avgCast.ToString("0.00") + " / " + avgCrew.ToString("0.00"));
            }
            WL(sw, "");

            WL(sw, "Определить карьерный путь \"универсалов\": для людей, которые были и актером, и членом съемочной группы:");
            HashSet<string> actorNames = new HashSet<string>();
            foreach (var kv in actorMovies) actorNames.Add(kv.Key);
            HashSet<string> crewNames = new HashSet<string>();
            foreach (Movie m in movies) foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.name)) crewNames.Add(c.name);
            HashSet<string> both = new HashSet<string>(actorNames);
            both.IntersectWith(crewNames);
            Dictionary<string, Dictionary<string, int>> deptCountsByPerson = new Dictionary<string, Dictionary<string, int>>();
            foreach (Movie m in movies)
            {
                foreach (CrewEntry c in m.crew)
                {
                    if (!both.Contains(c.name) || string.IsNullOrWhiteSpace(c.department)) continue;
                    if (!deptCountsByPerson.ContainsKey(c.name)) deptCountsByPerson[c.name] = new Dictionary<string, int>();
                    if (!deptCountsByPerson[c.name].ContainsKey(c.department)) deptCountsByPerson[c.name][c.department] = 0;
                    deptCountsByPerson[c.name][c.department]++;
                }
            }
            foreach (var kv in deptCountsByPerson.OrderBy(k => k.Key))
            {
                string bestDept = "";
                int bestCount = -1;
                foreach (var kv2 in kv.Value)
                {
                    if (kv2.Value > bestCount) { bestCount = kv2.Value; bestDept = kv2.Key; }
                }
                WL(sw, kv.Key + " = " + bestDept);
            }
            WL(sw, "");

            WL(sw, "Найти пересечение \"элитных клубов\": люди, работавшие и с Martin Scorsese, и с Christopher Nolan:");
            HashSet<int> scorseseMovieIds = new HashSet<int>();
            HashSet<int> nolanMovieIds = new HashSet<int>();
            foreach (Movie m in movies)
            {
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Director" && c.name == "Martin Scorsese") { scorseseMovieIds.Add(m.movie_id); break; }
                }
                foreach (CrewEntry c in m.crew)
                {
                    if (c.job == "Director" && c.name == "Christopher Nolan") { nolanMovieIds.Add(m.movie_id); break; }
                }
            }
            HashSet<string> scorsesePeople = new HashSet<string>();
            foreach (Movie m in movies)
            {
                if (scorseseMovieIds.Contains(m.movie_id))
                {
                    foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.name)) scorsesePeople.Add(c.name);
                    foreach (CastEntry c in m.cast) if (!string.IsNullOrWhiteSpace(c.name)) scorsesePeople.Add(c.name);
                }
            }
            HashSet<string> nolanPeople = new HashSet<string>();
            foreach (Movie m in movies)
            {
                if (nolanMovieIds.Contains(m.movie_id))
                {
                    foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.name)) nolanPeople.Add(c.name);
                    foreach (CastEntry c in m.cast) if (!string.IsNullOrWhiteSpace(c.name)) nolanPeople.Add(c.name);
                }
            }
            HashSet<string> elite = new HashSet<string>(scorsesePeople);
            elite.IntersectWith(nolanPeople);
            foreach (string n in elite.OrderBy(x => x)) WL(sw, n);
            WL(sw, "");

            WL(sw, "Выявить \"скрытое влияние\": ранжировать департаменты по среднему количеству актеров в фильмах, где они работали:");
            Dictionary<string, HashSet<int>> deptMovies = new Dictionary<string, HashSet<int>>();
            foreach (Movie m in movies)
            {
                HashSet<string> md = new HashSet<string>();
                foreach (CrewEntry c in m.crew) if (!string.IsNullOrWhiteSpace(c.department)) md.Add(c.department);
                foreach (string d in md)
                {
                    if (!deptMovies.ContainsKey(d)) deptMovies[d] = new HashSet<int>();
                    deptMovies[d].Add(m.movie_id);
                }
            }
            List<Tuple<string, double>> deptAvg = new List<Tuple<string, double>>();
            foreach (var kv in deptMovies)
            {
                int sum = 0;
                foreach (int mid in kv.Value)
                {
                    Movie m = movies.Find(x => x.movie_id == mid);
                    sum += m.cast.Count;
                }
                double avg = (double)sum / kv.Value.Count;
                deptAvg.Add(Tuple.Create(kv.Key, avg));
            }
            deptAvg.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            foreach (var t in deptAvg) WL(sw, t.Item1 + " = " + t.Item2.ToString("0.00"));
            WL(sw, "");

            WL(sw, "Проанализировать \"архетипы\" персонажей для Johnny Depp:");
            Dictionary<string, int> arche = new Dictionary<string, int>();
            foreach (Movie m in movies)
            {
                foreach (CastEntry c in m.cast)
                {
                    if (c.name == "Johnny Depp")
                    {
                        string w = FirstWord(c.character);
                        if (string.IsNullOrWhiteSpace(w)) continue;
                        if (!arche.ContainsKey(w)) arche[w] = 0;
                        arche[w]++;
                    }
                }
            }
            List<Tuple<string, int>> archList = new List<Tuple<string, int>>();
            foreach (var kv in arche) archList.Add(Tuple.Create(kv.Key, kv.Value));
            archList.Sort((a, b) => b.Item2.CompareTo(a.Item2));
            foreach (var t in archList) WL(sw, t.Item1 + " = " + t.Item2);
            WL(sw, "");
        }

        MessageBox(IntPtr.Zero, "Готово", "Парсер", 0);
    }
}