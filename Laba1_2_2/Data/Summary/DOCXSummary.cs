using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xceed.Document.NET;
using Xceed.Words.NET;
using static Laba1_2_2.Domain.Entities;

namespace Laba1_2_2.Data.Summary
{
    internal class DOCXSummary
    {
        private const string ChartPath1 = "chart_rating_year.png";
        private const string ChartPath2 = "chart_revenue_votes.png";
        private const string ChartPath3 = "chart_revenue_title.png";
        private const int ChartWidth = 500;
        private const int ChartHeight = 300;
        public void ExportDocxReport(string filePath, List<Movie> movies)
        {
            var doc = DocX.Create(filePath);

            doc.InsertParagraph("ЗВІТ\n\n")
                .FontSize(20).Bold().Alignment = Alignment.center;

            doc.InsertParagraph($"Студент: Саша Ткач")
                .FontSize(14).Alignment = Alignment.left;
            doc.InsertParagraph($"Група: КН-13")
                .FontSize(14).Alignment = Alignment.left;
            doc.InsertParagraph($"Варіант: 48")
                .FontSize(14).Alignment = Alignment.left;

            doc.InsertParagraph("\n\nДатасет: Movies dataset")
                .FontSize(14).Italic();

            doc.InsertParagraph($"Кількість записів: {movies.Count}")
                .FontSize(12);

            doc.InsertSectionPageBreak();

            doc.InsertParagraph("Ключові метрики").FontSize(16).Bold();

            var table = doc.AddTable(5, 2);
            table.Design = TableDesign.TableGrid;

            table.Rows[0].Cells[0].Paragraphs[0].Append("Метрика").Bold();
            table.Rows[0].Cells[1].Paragraphs[0].Append("Значення").Bold();

            table.Rows[1].Cells[0].Paragraphs[0].Append("Кількість фільмів");
            table.Rows[1].Cells[1].Paragraphs[0].Append(movies.Count.ToString());

            table.Rows[2].Cells[0].Paragraphs[0].Append("Середній рейтинг");
            table.Rows[2].Cells[1].Paragraphs[0].Append(movies.Average(m => m.Rating).ToString("0.00"));

            table.Rows[3].Cells[0].Paragraphs[0].Append("Мін рік");
            table.Rows[3].Cells[1].Paragraphs[0].Append(movies.Min(m => m.Year).ToString());

            table.Rows[4].Cells[0].Paragraphs[0].Append("Макс рік");
            table.Rows[4].Cells[1].Paragraphs[0].Append(movies.Max(m => m.Year).ToString());

            doc.InsertTable(table);

            doc.InsertParagraph("\n");
            var builder = new GraphBuilder(movies);

            try
            {
                var groupedData = movies
                    .GroupBy(m => m.Year)
                    .Select(g => new { Year = g.Key, AvgRating = g.Average(m => m.Rating) })
                    .OrderBy(x => x.Year)
                    .ToList();

                var tempMovies = groupedData.Select(d => new Movie
                {
                    Year = d.Year,
                    Rating = d.AvgRating,
                    Title = d.Year.ToString()
                }).ToList();

                var model1 = new GraphBuilder(tempMovies) 
                    .GenerateChart("Year", "Rating", "Лінійний");
                GraphBuilder.SavePlotAsPng(model1, ChartPath1, ChartWidth, ChartHeight);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка генерації Графіка 1: {ex.Message}");
            }

            try
            {
                var topMovies = movies.OrderByDescending(m => m.Votes).Take(10).ToList();

                var model2 = new GraphBuilder(topMovies)
                    .GenerateChart("Rating", "Votes", "Кругова діаграма"); 

                GraphBuilder.SavePlotAsPng(model2, ChartPath2, ChartWidth, ChartHeight);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка генерації Графіка 2: {ex.Message}");
            }

            try
            {
                var topMovies = movies.OrderByDescending(m => m.RevenueMillions).Take(10).ToList();
                var model3 = new GraphBuilder(topMovies)
                    .GenerateChart("Year", "RevenueMillions", "Кругова діаграма");
                GraphBuilder.SavePlotAsPng(model3, ChartPath3, ChartWidth, ChartHeight);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка генерації Графіка 3: {ex.Message}");
            }

            doc.InsertParagraph("Графічні результати аналізу").FontSize(16).Bold().InsertPageBreakAfterSelf();

            if (File.Exists(ChartPath1))
            {
                var img = doc.AddImage(ChartPath1);
                var picture = img.CreatePicture(ChartHeight, ChartWidth);
                doc.InsertParagraph().AppendPicture(picture).Alignment = Alignment.center;
                doc.InsertParagraph("Рис. 1. Середній рейтинг за роками").FontSize(12).Alignment = Alignment.center;

                doc.InsertParagraph("\n");
            }

            if (File.Exists(ChartPath2))
            {
                var img2 = doc.AddImage(ChartPath2);
                var picture2 = img2.CreatePicture(ChartHeight, ChartWidth);
                doc.InsertParagraph().AppendPicture(picture2).Alignment = Alignment.center;
                doc.InsertParagraph("Рис. 2. Кількість голосів (Votes) для Топ-10 фільмів.").FontSize(12).Alignment = Alignment.center;

                doc.InsertParagraph("\n");
            }
            if (File.Exists(ChartPath2))
            {
                var img3 = doc.AddImage(ChartPath3);
                var picture3 = img3.CreatePicture(ChartHeight, ChartWidth);
                doc.InsertParagraph().AppendPicture(picture3).Alignment = Alignment.center;
                doc.InsertParagraph("Рис. 2. Кількість голосів (Votes) для Топ-10 фільмів.").FontSize(12).Alignment = Alignment.center;

                doc.InsertParagraph("\n");
            }
            string conclusions = @"Висновки

У ході роботи було реалізовано програму для аналізу та візуалізації даних про фільми. Основна сутність Movie містить усі необхідні характеристики (рік, жанр, рейтинг, тривалість тощо), що дозволяє ефективно агрегувати, сортувати та будувати різні типи графіків.

Було реалізовано можливість генерації лінійних, стовпчикових та кругових діаграм, включаючи обробку числових та категоріальних даних. Для кругових діаграм реалізовано обчислення відсотків за категоріями або числовими діапазонами, що дозволяє наочно демонструвати розподіл фільмів за обраним параметром.

Застосування Excel-звіту з аркушами Movies та Summary забезпечує наочне представлення даних та агрегованих метрик, а також дозволяє зберігати графіки у вигляді зображень. Використання DocX дозволяє формувати текстові звіти з висновками та підсумками для подальшого аналізу та презентації результатів.";

            doc.InsertParagraph(conclusions).FontSize(12);
            doc.Save();
        }
    }
}
