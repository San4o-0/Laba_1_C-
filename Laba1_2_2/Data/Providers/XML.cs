using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
using static Laba1_2_2.Domain.Entities;

namespace Laba1_2_2.Data.Providers
{
    internal class XML
    {
        public List<Movie> ImportXml(string filePath)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Movie>));
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                var movies = (List<Movie>)serializer.Deserialize(fs);
                return movies ?? new List<Movie>();
            }
        }
        public void ExportXml(string filePath, List<Movie> movies)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Movie>));
            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, movies);
            }
        }
    }
}
