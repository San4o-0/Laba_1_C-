using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Laba1_2_2.Domain
{
    public class Entities
    {
        public class Movie
        {
            public int Rank { get; set; }
            public string Title { get; set; }
            public string Genre { get; set; }
            public string Description { get; set; }
            public string Director { get; set; }
            public string Actors { get; set; }
            public int Year { get; set; }
            public int RuntimeMinutes { get; set; }
            public double Rating { get; set; }
            public int Votes { get; set; }
            public double RevenueMillions { get; set; }
            public int Metascore { get; set; }
        }
        public class Actor
        {
            public string Name { get; set; }
            public DateTime BirthDate { get; set; }
            public string Nationality { get; set; }
            public List<string> Movies { get; set; } = new List<string>();
        }

        public class Genre
        {
            public string Name { get; set; }
            public string Description { get; set; }
        }
    }
}
