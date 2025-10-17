using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Laba1_2_2.Domain.Entities;

namespace Laba1_2_2.Data.Providers
{
    public class CSV
    {
        public List<Movie> ImportCsv(string filePath, Encoding enc, bool hasHeader = true, char delimiter = ',')
        {
            var movies = new List<Movie>();

            using (var reader = new StreamReader(filePath, enc))
            {
                bool firstLine = true;

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    var values = SplitCsvLine(line, delimiter);

                    if (firstLine && hasHeader)
                    {
                        firstLine = false;
                        continue; // пропускаємо заголовок
                    }

                    try
                    {
                        var movie = new Movie
                        {
                            Rank = int.Parse(values[0]),
                            Title = values[1],
                            Genre = values[2],
                            Description = values[3],
                            Director = values[4],
                            Actors = values[5],
                            Year = int.Parse(values[6]),
                            RuntimeMinutes = int.Parse(values[7]),
                            Rating = string.IsNullOrWhiteSpace(values[8]) ? 0 : double.Parse(values[8], System.Globalization.CultureInfo.InvariantCulture),
                            Votes = int.Parse(values[9]),
                            RevenueMillions = string.IsNullOrWhiteSpace(values[10]) ? 0 : double.Parse(values[10], System.Globalization.CultureInfo.InvariantCulture),
                            Metascore = string.IsNullOrWhiteSpace(values[11]) ? 0 : int.Parse(values[11])
                        };

                        movies.Add(movie);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Помилка у рядку: {line}\n{ex.Message}");
                    }
                }
            }

            return movies;
        }

        private string[] SplitCsvLine(string line, char delimiter = ',')
        {
            var result = new List<string>();
            bool inQuotes = false;
            var current = new StringBuilder();

            foreach (char c in line)
            {
                if (c == '\"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == delimiter && !inQuotes)
                {
                    result.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            result.Add(current.ToString());
            return result.ToArray();
        }
        public void ExportCsv(string filePath, List<Movie> movies, Encoding enc, char delimiter = ',', bool includeHeader = true)
        {
            using (var writer = new StreamWriter(filePath, false, enc))
            {
                if (includeHeader)
                {
                    writer.WriteLine(string.Join(delimiter, new[]
                    {
                        "Rank","Title","Genre","Description","Director","Actors","Year","RuntimeMinutes","Rating","Votes","RevenueMillions","Metascore"
                    }));
                }

                foreach (var m in movies)
                {
                    writer.WriteLine(string.Join(delimiter, new[]
                    {
                        m.Rank.ToString(),
                        m.Title,
                        m.Genre,
                        m.Description,
                        m.Director,
                        m.Actors,
                        m.Year.ToString(),
                        m.RuntimeMinutes.ToString(),
                        m.Rating.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        m.Votes.ToString(),
                        m.RevenueMillions.ToString(System.Globalization.CultureInfo.InvariantCulture),
                        m.Metascore.ToString()
                    }));
                }
            }
        }
    }
}
