using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using static Laba1_2_2.Domain.Entities;

namespace Laba1_2_2.Data.Providers
{
    public class Json
    {
        public List<Movie> ImportJson(string filePath)
        {
            var jsonText = File.ReadAllText(filePath);
            var movies = JsonSerializer.Deserialize<List<Movie>>(jsonText);
            return movies ?? new List<Movie>();
        }
        public void ExportJson(string filePath, List<Movie> movies, bool indented = true)
        {
            var options = new JsonSerializerOptions { WriteIndented = indented };
            var json = JsonSerializer.Serialize(movies, options);
            File.WriteAllText(filePath, json);
        }
    }
}
