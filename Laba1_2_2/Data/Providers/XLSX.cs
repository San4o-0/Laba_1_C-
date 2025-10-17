using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Laba1_2_2.Domain.Entities;
using OfficeOpenXml;
namespace Laba1_2_2.Data.Providers
{
    public class XLSX
    {
        public List<Movie> ImportXlsx(string filePath, bool hasHeader = true)
        {
            var movies = new List<Movie>();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int startRow = hasHeader ? 2 : 1;

                for (int row = startRow; row <= worksheet.Dimension.End.Row; row++)
                {
                    try
                    {
                        var movie = new Movie
                        {
                            Rank = int.Parse(worksheet.Cells[row, 1].Text),
                            Title = worksheet.Cells[row, 2].Text,
                            Genre = worksheet.Cells[row, 3].Text,
                            Description = worksheet.Cells[row, 4].Text,
                            Director = worksheet.Cells[row, 5].Text,
                            Actors = worksheet.Cells[row, 6].Text,
                            Year = int.Parse(worksheet.Cells[row, 7].Text),
                            RuntimeMinutes = int.Parse(worksheet.Cells[row, 8].Text),
                            Rating = string.IsNullOrWhiteSpace(worksheet.Cells[row, 9].Text) ? 0 : double.Parse(worksheet.Cells[row, 9].Text, System.Globalization.CultureInfo.InvariantCulture),
                            Votes = int.Parse(worksheet.Cells[row, 10].Text),
                            RevenueMillions = string.IsNullOrWhiteSpace(worksheet.Cells[row, 11].Text) ? 0 : double.Parse(worksheet.Cells[row, 11].Text, System.Globalization.CultureInfo.InvariantCulture),
                            Metascore = string.IsNullOrWhiteSpace(worksheet.Cells[row, 12].Text) ? 0 : int.Parse(worksheet.Cells[row, 12].Text)
                        };

                        movies.Add(movie);
                    }
                    catch
                    {
                        MessageBox.Show("Виникла помилка під час імпорту");
                    }
                }
            }

            return movies;
        }
        public void ExportXlsx(string filePath, List<Movie> movies, string sheetName = "Movies")
        {

            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add(sheetName);

                // Заголовки
                worksheet.Cells[1, 1].Value = "Rank";
                worksheet.Cells[1, 2].Value = "Title";
                worksheet.Cells[1, 3].Value = "Genre";
                worksheet.Cells[1, 4].Value = "Description";
                worksheet.Cells[1, 5].Value = "Director";
                worksheet.Cells[1, 6].Value = "Actors";
                worksheet.Cells[1, 7].Value = "Year";
                worksheet.Cells[1, 8].Value = "RuntimeMinutes";
                worksheet.Cells[1, 9].Value = "Rating";
                worksheet.Cells[1, 10].Value = "Votes";
                worksheet.Cells[1, 11].Value = "RevenueMillions";
                worksheet.Cells[1, 12].Value = "Metascore";

                // Дані
                int row = 2;
                foreach (var m in movies)
                {
                    worksheet.Cells[row, 1].Value = m.Rank;
                    worksheet.Cells[row, 2].Value = m.Title;
                    worksheet.Cells[row, 3].Value = m.Genre;
                    worksheet.Cells[row, 4].Value = m.Description;
                    worksheet.Cells[row, 5].Value = m.Director;
                    worksheet.Cells[row, 6].Value = m.Actors;
                    worksheet.Cells[row, 7].Value = m.Year;
                    worksheet.Cells[row, 8].Value = m.RuntimeMinutes;
                    worksheet.Cells[row, 9].Value = m.Rating;
                    worksheet.Cells[row, 10].Value = m.Votes;
                    worksheet.Cells[row, 11].Value = m.RevenueMillions;
                    worksheet.Cells[row, 12].Value = m.Metascore;
                    row++;
                }

                package.SaveAs(new FileInfo(filePath));
            }
        }
    }
}