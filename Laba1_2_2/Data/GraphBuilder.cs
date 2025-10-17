using Laba1_2_2.Domain;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using System;
using System.Collections.Generic;
using System.Linq;
using static Laba1_2_2.Domain.Entities;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;
using OxyPlot.WindowsForms;
namespace Laba1_2_2.Data
{
    public class GraphBuilder
    {
        private List<Movie> _movies;

        public GraphBuilder(List<Movie> movies)
        {
            _movies = movies;
        }

        public static List<string> GetNumericProperties()
        {
            return new List<string>
            {
                "Rank",
                "Year",
                "RuntimeMinutes",
                "Rating",
                "Votes",
                "RevenueMillions",
                "Metascore"
            };
        }

        public PlotModel GenerateChart(string xProperty, string yProperty, string chartType)
        {
            string title = chartType == "Кругова діаграма"
               ? $"{chartType}: {xProperty}"
               : $"{chartType}: {xProperty} vs {yProperty}";

            var model = new PlotModel { Title = title };

            var xValues = _movies.Select(m => GetNumericValue(m, xProperty)).ToArray();
            var yValues = _movies.Select(m => GetNumericValue(m, yProperty)).ToArray();

            var sorted = xValues
                .Select((val, idx) => new { X = val, Y = yValues[idx] })
                .OrderBy(p => p.X)
                .ToArray();

            xValues = sorted.Select(p => p.X).ToArray();
            yValues = sorted.Select(p => p.Y).ToArray();


            switch (chartType)
            {
                //case "Стовпчиковий":

                //    var columnSeries = new ColumnSeries { Title = yProperty };
                //    for (int i = 0; i < xValues.Length; i++)
                //    {
                //        columnSeries.Items.Add(new ColumnItem(yValues[i]));
                //    }
                //    model.Series.Add(columnSeries);
                //    model.Axes.Add(new OxyPlot.Axes.CategoryAxis
                //    {
                //        Position = OxyPlot.Axes.AxisPosition.Bottom,
                //        Key = "X",
                //        Labels = _movies.Select(m => m.Title).ToList()
                //    });
                //    break;
                case "Лінійний":
                    var lineSeries = new LineSeries { Title = yProperty };
                    for (int i = 0; i < xValues.Length; i++)
                        lineSeries.Points.Add(new DataPoint(xValues[i], yValues[i]));
                    model.Series.Add(lineSeries);
                    break;

                case "Кругова діаграма":
                    {
                        var pieSeries = new PieSeries
                        {
                            StrokeThickness = 0.25,
                            InsideLabelPosition = 0.8
                        };

                        int totalCount = _movies.Count;
                        bool isNumeric = xProperty == "Year" || xProperty == "Rank" || xProperty == "RuntimeMinutes" ||
                                         xProperty == "Rating" || xProperty == "Votes" || xProperty == "RevenueMillions" ||
                                         xProperty == "Metascore";

                        IEnumerable<(string Label, double Percent)> slices;

                        if (isNumeric)
                        {
                            var values = _movies.Select(m => Convert.ToDouble(GetNumericValue(m, xProperty))).ToList();
                            double min = values.Min();
                            double max = values.Max();
                            int bins = 10;
                            double binSize = (max - min) / bins;

                            slices = Enumerable.Range(0, bins)
                                .Select(i =>
                                {
                                    double from = min + i * binSize;
                                    double to = (i == bins - 1) ? max : from + binSize;
                                    int count = values.Count(v => v >= from && v < to);
                                    string label = $"{from:F1}-{to:F1}";
                                    double percent = (double)count / totalCount * 100;
                                    return (label, percent);
                                })
                                .Where(s => s.percent > 0); // беремо тільки непорожні
                        }
                        else
                        {
                            slices = _movies
                                .GroupBy(m => GetNumericValue(m, xProperty))
                                .Select(g => (Label: g.Key.ToString(), Percent: (double)g.Count() / totalCount * 100))
                                .OrderByDescending(s => s.Percent)
                                .Take(10);
                        }

                        foreach (var s in slices)
                            pieSeries.Slices.Add(new PieSlice(s.Label, s.Percent));

                        model.Series.Add(pieSeries);
                        break;
                    }
            }

            return model;
        }

        private double GetNumericValue(Movie movie, string property)
        {
            return property switch
            {
                "Rank" => movie.Rank,
                "Year" => movie.Year,
                "RuntimeMinutes" => movie.RuntimeMinutes,
                "Rating" => movie.Rating,
                "Votes" => movie.Votes,
                "RevenueMillions" => movie.RevenueMillions,
                "Metascore" => movie.Metascore,
                _ => 0
            };
        }
        public static string SavePlotAsPng(PlotModel model, string filePath, int width = 800, int height = 500)
        {
            if (model == null)
            {
                return "Помилка: Модель графіку не створена.";
            }
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return "Помилка: Необхідно вказати шлях для збереження файлу.";
            }

            try
            {
                var pngExporter = new PngExporter { Width = width, Height = height };

                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                pngExporter.ExportToFile(model, filePath);

                return $"✅ Графік успішно збережено у файл: {filePath}";
            }
            catch (UnauthorizedAccessException)
            {
                return "Помилка: Відмовлено в доступі. Перевірте дозволи на запис у вказану директорію.";
            }
            catch (IOException ex)
            {
                return $"Помилка вводу/виводу: Файл використовується іншою програмою. Закрийте його і повторіть спробу. ({ex.Message})";
            }
            catch (Exception ex)
            {
                return $"Помилка при збереженні графіку: {ex.Message}";
            }
        }
    }
}