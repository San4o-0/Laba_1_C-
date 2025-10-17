using Laba1_2_2.Data;
using Laba1_2_2.Data.Providers;
using Laba1_2_2.Data.Summary;
using OfficeOpenXml.Drawing.Chart;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using System.Data;
using System.Text;
using System.Windows.Forms;
using static Laba1_2_2.Domain.Entities;

namespace Laba1_2_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbProperty.Items.AddRange(new string[] { "Title", "Genre", "Year", "Rating" });
            cmbProperty.SelectedIndex = 0;
            LoadStatusBar();
        }
        private List<Movie> movies = new List<Movie>();
        private BindingSource bindingSource = new BindingSource();


        private void buttonBrowse_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string filePath = txtFilePath.Text;
            string format = cmbFormat.SelectedItem.ToString();
            string encodingName = cmbEncoding.SelectedItem.ToString();
            string delimiter = cmbDelimiter.SelectedItem.ToString();
            bool hasHeader = chkHeaders.Checked;

            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                MessageBox.Show("Вкажіть правильний шлях до файлу!");
                return;
            }

            Encoding enc = encodingName == "UTF-8" ? Encoding.UTF8 : Encoding.GetEncoding("Windows-1251");

            DataTable table = new DataTable();
            movies.Clear();
            switch (format)
            {
                case "CSV":
                    var csvImporter = new CSV();
                    movies = csvImporter.ImportCsv(filePath, enc, hasHeader, cmbDelimiter.SelectedItem.ToString()[0]);
                    break;
                case "XLSX":
                    var xlsxImporter = new XLSX();
                    movies = xlsxImporter.ImportXlsx(filePath, hasHeader);
                    break;
                case "JSON":
                    var JsonImporter = new Json();
                    movies = JsonImporter.ImportJson(filePath);
                    break;
                case "XML":
                    var xmlImporter = new XML();
                    movies = xmlImporter.ImportXml(filePath);
                    break;
                default:
                    MessageBox.Show("Невідомий формат.");
                    return;
            }

            dataGridView1.DataSource = movies;
            tabControl1.SelectedTab = tabPageData;
            SaveStatusBar(filePath, movies.Count);
        }

        private void buttonExport_Click(object sender, EventArgs e)
        {
            if (dataGridView1.DataSource is not List<Movie> movies || movies.Count == 0)
            {
                MessageBox.Show("Немає даних для експорту!");
                return;
            }

            string format = cmbExportFormat.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(format))
            {
                MessageBox.Show("Оберіть формат експорту!");
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                switch (format)
                {
                    case "CSV":
                        sfd.Filter = "CSV files|*.csv";
                        break;
                    case "JSON":
                        sfd.Filter = "JSON files|*.json";
                        break;
                    case "XML":
                        sfd.Filter = "XML files|*.xml";
                        break;
                    case "XLSX":
                        sfd.Filter = "Excel files|*.xlsx";
                        break;
                }

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = sfd.FileName;

                    switch (format)
                    {
                        case "CSV":
                            var csvExporter = new CSV();
                            char delimiter = cmbDelimiter.SelectedItem.ToString()[0];
                            Encoding enc = cmbEncoding.SelectedItem.ToString() == "UTF-8" ? Encoding.UTF8 : Encoding.GetEncoding("Windows-1251");
                            csvExporter.ExportCsv(filePath, movies, enc, delimiter, chkHeaders.Checked);
                            break;

                        case "JSON":
                            var jsonExporter = new Json();
                            jsonExporter.ExportJson(filePath, movies);
                            break;

                        case "XML":
                            var xmlExporter = new XML();
                            xmlExporter.ExportXml(filePath, movies);
                            break;

                        case "XLSX":
                            var xlsxExporter = new XLSX();
                            xlsxExporter.ExportXlsx(filePath, movies, "Movies");
                            break;
                    }

                    MessageBox.Show("Експорт виконано успішно!");
                }
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            string property = cmbProperty.SelectedItem.ToString();
            string op = cmbOperator.SelectedItem.ToString();
            string value = txtValue.Text.Trim();

            IEnumerable<Movie> filtered = movies;

            switch (property)
            {
                case "Title":
                    if (op == "містить")
                        filtered = movies.Where(m => m.Title.Contains(value, StringComparison.OrdinalIgnoreCase));
                    else if (op == "починається з")
                        filtered = movies.Where(m => m.Title.StartsWith(value, StringComparison.OrdinalIgnoreCase));
                    else if (op == "=")
                        filtered = movies.Where(m => m.Title.Equals(value, StringComparison.OrdinalIgnoreCase));
                    break;

                case "Genre":
                    if (op == "містить")
                        filtered = movies.Where(m => m.Genre.Contains(value, StringComparison.OrdinalIgnoreCase));
                    else if (op == "=")
                        filtered = movies.Where(m => m.Genre.Equals(value, StringComparison.OrdinalIgnoreCase));
                    break;

                case "Year":
                    if (int.TryParse(value, out int yearVal))
                    {
                        if (op == "=") filtered = movies.Where(m => m.Year == yearVal);
                        if (op == "<") filtered = movies.Where(m => m.Year < yearVal);
                        if (op == ">") filtered = movies.Where(m => m.Year > yearVal);
                    }
                    break;

                case "Rating":
                    if (double.TryParse(value, out double ratingVal))
                    {
                        if (op == "=") filtered = movies.Where(m => m.Rating == ratingVal);
                        if (op == "<") filtered = movies.Where(m => m.Rating < ratingVal);
                        if (op == ">") filtered = movies.Where(m => m.Rating > ratingVal);
                    }
                    break;
            }

            bindingSource.DataSource = filtered.ToList();
            dataGridView1.DataSource = bindingSource;
        }

        private void buttonResetFilter_Click(object sender, EventArgs e)
        {
            bindingSource.DataSource = movies;
            dataGridView1.DataSource = bindingSource;
            txtValue.Clear();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string query = txtFullSearch.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(query))
            {
                MessageBox.Show("Введіть текст для пошуку!");
                return;
            }

            var filtered = movies.Where(m =>
                (!string.IsNullOrEmpty(m.Title) && m.Title.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(m.Genre) && m.Genre.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(m.Director) && m.Director.ToLower().Contains(query)) ||
                (!string.IsNullOrEmpty(m.Actors) && m.Actors.ToLower().Contains(query))
            ).ToList();

            bindingSource.DataSource = filtered;
            dataGridView1.DataSource = bindingSource;
        }

        private void buttonResetSearch_Click(object sender, EventArgs e)
        {
            bindingSource.DataSource = movies;
            dataGridView1.DataSource = bindingSource;
            txtFullSearch.Clear();
        }

        private void buttonXLSXreport_Click(object sender, EventArgs e)
        {
            if (movies == null || movies.Count == 0)
            {
                MessageBox.Show("Немає даних для звіту!");
                return;
            }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel files|*.xlsx";
                sfd.FileName = "MoviesReport.xlsx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string filePath = sfd.FileName;

                    var xlsxExporter = new XLSXSummary();
                    xlsxExporter.ExportXlsxWithCharts(filePath, movies);

                    MessageBox.Show("Звіт успішно збережено!");
                }
            }
        }

        private void buttonDOCXSummary_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "Word Document|*.docx";
                sfd.FileName = "MoviesReport.docx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var exporter = new DOCXSummary();
                    exporter.ExportDocxReport(sfd.FileName, movies);
                    MessageBox.Show("DOCX-звіт збережено!");
                }
            }
        }

        private void buttonInfo2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Аналізатор даних фільмів з файлу\n\n" +
        "Версія: 1.0\n" +
        "Автор: Ткач О. О.\n" +
        "Група: КН-13\n\n" +
        "Програма для аналізу та візуалізації даних фільмів файлів різного типу",
        "Про програму",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void buttonInfo1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Аналізатор даних фільмів з файлу\n\n" +
        "Версія: 1.0\n" +
        "Автор: Ткач О. О.\n" +
        "Група: КН-13\n\n" +
        "Програма для аналізу та візуалізації даних фільмів файлів різного типу",
        "Про програму",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Аналізатор даних фільмів з файлу\n\n" +
        "Версія: 1.0\n" +
        "Автор: Ткач О. О.\n" +
        "Група: КН-13\n\n" +
        "Програма для аналізу та візуалізації даних фільмів файлів різного типу",
        "Про програму",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            if (movies == null || movies.Count == 0)
            {
                MessageBox.Show("Список фільмів порожній!");
                return;
            }
            string xProperty = cmbXProperty.SelectedItem.ToString();
            string yProperty = cmbYProperty.SelectedItem.ToString();
            string chartType = cmbChartType.SelectedItem.ToString();


            if (string.IsNullOrEmpty(xProperty) || string.IsNullOrEmpty(yProperty) || string.IsNullOrEmpty(chartType))
            {
                MessageBox.Show("Оберіть X, Y та тип графіка!");
                return;
            }

            var builder = new GraphBuilder(movies);
            PlotModel model = builder.GenerateChart(xProperty, yProperty, chartType);

            plotView2.Model = model;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string xProperty = cmbXProperty.SelectedItem.ToString();
            string yProperty = cmbYProperty.SelectedItem.ToString();
            string chartType = cmbChartType.SelectedItem.ToString();
            if (string.IsNullOrWhiteSpace(xProperty) || string.IsNullOrWhiteSpace(yProperty) || string.IsNullOrWhiteSpace(chartType))
            {
                MessageBox.Show(
                    "Будь ласка, оберіть значення для всіх осей (X, Y) та тип діаграми.",
                    "Помилка валідації даних",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "PNG Image (*.png)|*.png";
                dialog.Title = "Оберіть місце для збереження графіку";
                dialog.FileName = "Graph.png";

                if (dialog.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                string selectedFilePath = dialog.FileName;

                int imageWidth = 800;
                int imageHeight = 500;

                var builder = new GraphBuilder(movies);


                PlotModel model = builder.GenerateChart(xProperty, yProperty, chartType);
                var resultMessage = GraphBuilder.SavePlotAsPng(model, selectedFilePath, imageWidth, imageHeight);

                if (resultMessage.StartsWith("✅"))
                {
                    MessageBox.Show(resultMessage.Replace("✅", "").Trim(), "Збереження успішне", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (resultMessage.StartsWith("Помилка"))
                {
                    MessageBox.Show(resultMessage, "Помилка збереження", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show(resultMessage, "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void SaveStatusBar(string filePath, int recordsCount)
        {
            Settings.Default.LastFilePath = filePath;
            Settings.Default.LastRecordsCount = recordsCount;
            Settings.Default.LastOperationTime = DateTime.Now;
            Settings.Default.Save();
        }

        private void LoadStatusBar()
        {
            string path = Settings.Default.LastFilePath;
            int count = Settings.Default.LastRecordsCount;
            DateTime time = Settings.Default.LastOperationTime;

            toolStripStatusLabel1.Text = $"Файл: {path}";
            toolStripStatusLabel2.Text = $"Записів: {count}";
            toolStripStatusLabel3.Text = $"Час: {time}";
        }
    }
}
