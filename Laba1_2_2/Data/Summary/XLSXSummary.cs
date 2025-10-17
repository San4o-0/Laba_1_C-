using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OxyPlot;
using OxyPlot.Series;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using OxyPlot.SkiaSharp;
using System.Linq;
using static Laba1_2_2.Domain.Entities;
using static Laba1_2_2.Domain.Entities;
using OxyPlot.WindowsForms;
using PngExporter = OxyPlot.SkiaSharp.PngExporter;

namespace Laba1_2_2.Data.Summary
{
    internal class XLSXSummary
    {
        public void ExportXlsxWithCharts(string filePath, List<Movie> movies)
        {
            using (var package = new ExcelPackage())
            {
                // -------------------------
                // Основна таблиця
                // -------------------------
                var ws = package.Workbook.Worksheets.Add("Movies");
                ws.Cells["A1"].LoadFromCollection(movies, true);
                ws.Cells.AutoFitColumns();

                // -------------------------
                // Summary
                // -------------------------
                var summarySheet = package.Workbook.Worksheets.Add("Summary");

                var genreGroups = movies
                    .GroupBy(m => m.Genre)
                    .Select(g => new
                    {
                        Genre = g.Key,
                        Count = g.Count(),
                        AvgRating = g.Average(m => m.Rating),
                        MinYear = g.Min(m => m.Year),
                        MaxYear = g.Max(m => m.Year)
                    })
                    .ToList();

                summarySheet.Cells["A1"].Value = "Genre";
                summarySheet.Cells["B1"].Value = "Count";
                summarySheet.Cells["C1"].Value = "AvgRating";
                summarySheet.Cells["D1"].Value = "MinYear";
                summarySheet.Cells["E1"].Value = "MaxYear";

                summarySheet.Cells["A2"].LoadFromCollection(genreGroups, false);

                // -------------------------
                // Графіки
                // -------------------------
                var chartSheet = package.Workbook.Worksheets.Add("Charts");

                // 1) Лінійний графік: середній рейтинг по роках
                var yearGroups = movies
                    .GroupBy(m => m.Year)
                    .Select(g => new { Year = g.Key, AvgRating = g.Average(m => m.Rating) })
                    .OrderBy(g => g.Year)
                    .ToList();

                var linePlot = new PlotModel { Title = "Average Rating by Year" };
                var lineSeries = new LineSeries();
                foreach (var y in yearGroups)
                    lineSeries.Points.Add(new DataPoint(y.Year, y.AvgRating));
                linePlot.Series.Add(lineSeries);

                var lineFile = Path.Combine(Path.GetTempPath(), "line_chart.png");
                new PngExporter { Width = 600, Height = 400 }
                    .ExportToFile(linePlot, lineFile);

                var picture1 = chartSheet.Drawings.AddPicture("LineChart", new FileInfo(lineFile));
                picture1.SetPosition(1, 0, 1, 0);
                picture1.SetSize(600, 400);

                // 2) Кругова діаграма: відсоток фільмів по жанрах
                var genreCounts = movies
                    .GroupBy(m => m.Genre)
                    .Select(g => new { Genre = g.Key, Count = g.Count() })
                    .OrderByDescending(g => g.Count)
                    .Take(10)
                    .ToList();

                var piePlot = new PlotModel { Title = "Movies by Genre" };
                var pieSeries = new PieSeries { StrokeThickness = 0.25, InsideLabelPosition = 0.8 };
                int totalCount = movies.Count;
                foreach (var g in genreCounts)
                    pieSeries.Slices.Add(new PieSlice(g.Genre, g.Count * 100.0 / totalCount));
                piePlot.Series.Add(pieSeries);

                var pieFile = Path.Combine(Path.GetTempPath(), "pie_chart.png");
                new PngExporter { Width = 600, Height = 400 }
                    .ExportToFile(piePlot, pieFile);

                var picture2 = chartSheet.Drawings.AddPicture("PieChart", new FileInfo(pieFile));
                picture2.SetPosition(25, 0, 1, 0); // Нижче першого графіка
                picture2.SetSize(600, 400);

                using (var range = summarySheet.Cells[1, 1, 1, 5])
                {
                    range.Style.Font.Bold = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(Color.LightGray);
                }

                summarySheet.Cells.AutoFitColumns();
                package.SaveAs(new FileInfo(filePath));
            }
        }

    }
}
