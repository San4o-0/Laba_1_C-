namespace Laba1_2_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            toolStripStatusLabel3 = new ToolStripStatusLabel();
            buttonInfo2 = new Button();
            groupBox5 = new GroupBox();
            buttonDOCXSummary = new Button();
            buttonXLSXreport = new Button();
            groupBox4 = new GroupBox();
            buttonExport = new Button();
            cmbExportFormat = new ComboBox();
            groupBox1 = new GroupBox();
            buttonImport = new Button();
            chkHeaders = new CheckBox();
            label4 = new Label();
            label3 = new Label();
            cmbDelimiter = new ComboBox();
            cmbEncoding = new ComboBox();
            cmbFormat = new ComboBox();
            label2 = new Label();
            buttonBrowse = new Button();
            txtFilePath = new TextBox();
            label1 = new Label();
            tabPageData = new TabPage();
            buttonInfo1 = new Button();
            groupBox3 = new GroupBox();
            buttonResetSearch = new Button();
            txtFullSearch = new TextBox();
            btnSearch = new Button();
            groupBox2 = new GroupBox();
            label7 = new Label();
            txtValue = new TextBox();
            buttonResetFilter = new Button();
            label6 = new Label();
            label5 = new Label();
            cmbOperator = new ComboBox();
            cmbProperty = new ComboBox();
            btnApply = new Button();
            dataGridView1 = new DataGridView();
            tp2 = new TabPage();
            plotView2 = new OxyPlot.WindowsForms.PlotView();
            buttonInfo = new Button();
            groupBox6 = new GroupBox();
            buttonGenerateGraph = new Button();
            buttonExportpng = new Button();
            label10 = new Label();
            cmbChartType = new ComboBox();
            label9 = new Label();
            label8 = new Label();
            cmbXProperty = new ComboBox();
            cmbYProperty = new ComboBox();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            statusStrip1.SuspendLayout();
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            tabPageData.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tp2.SuspendLayout();
            groupBox6.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPageData);
            tabControl1.Controls.Add(tp2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1211, 565);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(statusStrip1);
            tabPage1.Controls.Add(buttonInfo2);
            tabPage1.Controls.Add(groupBox5);
            tabPage1.Controls.Add(groupBox4);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1203, 532);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Імпорт та експорт";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2, toolStripStatusLabel3 });
            statusStrip1.Location = new Point(3, 503);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1197, 26);
            statusStrip1.TabIndex = 4;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(48, 20);
            toolStripStatusLabel1.Text = "Файл:";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(62, 20);
            toolStripStatusLabel2.Text = "Записи:";
            // 
            // toolStripStatusLabel3
            // 
            toolStripStatusLabel3.Name = "toolStripStatusLabel3";
            toolStripStatusLabel3.Size = new Size(142, 20);
            toolStripStatusLabel3.Text = "Остання операція: ";
            // 
            // buttonInfo2
            // 
            buttonInfo2.Location = new Point(1066, 497);
            buttonInfo2.Name = "buttonInfo2";
            buttonInfo2.Size = new Size(129, 29);
            buttonInfo2.TabIndex = 3;
            buttonInfo2.Text = "Про програму";
            buttonInfo2.UseVisualStyleBackColor = true;
            buttonInfo2.Click += buttonInfo2_Click;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(buttonDOCXSummary);
            groupBox5.Controls.Add(buttonXLSXreport);
            groupBox5.Location = new Point(624, 248);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(273, 125);
            groupBox5.TabIndex = 2;
            groupBox5.TabStop = false;
            groupBox5.Text = "Генерація звітів";
            // 
            // buttonDOCXSummary
            // 
            buttonDOCXSummary.Location = new Point(152, 42);
            buttonDOCXSummary.Name = "buttonDOCXSummary";
            buttonDOCXSummary.Size = new Size(94, 62);
            buttonDOCXSummary.TabIndex = 1;
            buttonDOCXSummary.Text = "Звіт word";
            buttonDOCXSummary.UseVisualStyleBackColor = true;
            buttonDOCXSummary.Click += buttonDOCXSummary_Click;
            // 
            // buttonXLSXreport
            // 
            buttonXLSXreport.Location = new Point(26, 40);
            buttonXLSXreport.Name = "buttonXLSXreport";
            buttonXLSXreport.Size = new Size(94, 62);
            buttonXLSXreport.TabIndex = 0;
            buttonXLSXreport.Text = "Звіт exel";
            buttonXLSXreport.UseVisualStyleBackColor = true;
            buttonXLSXreport.Click += buttonXLSXreport_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(buttonExport);
            groupBox4.Controls.Add(cmbExportFormat);
            groupBox4.Location = new Point(624, 64);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(273, 152);
            groupBox4.TabIndex = 1;
            groupBox4.TabStop = false;
            groupBox4.Text = "Експорт";
            // 
            // buttonExport
            // 
            buttonExport.Location = new Point(84, 84);
            buttonExport.Name = "buttonExport";
            buttonExport.Size = new Size(122, 38);
            buttonExport.TabIndex = 1;
            buttonExport.Text = "Експортувати";
            buttonExport.UseVisualStyleBackColor = true;
            buttonExport.Click += buttonExport_Click;
            // 
            // cmbExportFormat
            // 
            cmbExportFormat.FormattingEnabled = true;
            cmbExportFormat.Items.AddRange(new object[] { "CSV", "JSON", "XML", "XLSX" });
            cmbExportFormat.Location = new Point(51, 42);
            cmbExportFormat.Name = "cmbExportFormat";
            cmbExportFormat.Size = new Size(183, 28);
            cmbExportFormat.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(buttonImport);
            groupBox1.Controls.Add(chkHeaders);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(cmbDelimiter);
            groupBox1.Controls.Add(cmbEncoding);
            groupBox1.Controls.Add(cmbFormat);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(buttonBrowse);
            groupBox1.Controls.Add(txtFilePath);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(80, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(463, 316);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Налаштування імпорту";
            // 
            // buttonImport
            // 
            buttonImport.Location = new Point(146, 250);
            buttonImport.Name = "buttonImport";
            buttonImport.Size = new Size(121, 49);
            buttonImport.TabIndex = 10;
            buttonImport.Text = "Імпортувати";
            buttonImport.UseVisualStyleBackColor = true;
            buttonImport.Click += button2_Click;
            // 
            // chkHeaders
            // 
            chkHeaders.AutoSize = true;
            chkHeaders.Location = new Point(240, 200);
            chkHeaders.Name = "chkHeaders";
            chkHeaders.Size = new Size(115, 24);
            chkHeaders.TabIndex = 9;
            chkHeaders.Text = "Є заголовки";
            chkHeaders.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(26, 177);
            label4.Name = "label4";
            label4.Size = new Size(89, 20);
            label4.TabIndex = 8;
            label4.Text = "Роздільник:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(240, 108);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 7;
            label3.Text = "Кодування:";
            // 
            // cmbDelimiter
            // 
            cmbDelimiter.FormattingEnabled = true;
            cmbDelimiter.Items.AddRange(new object[] { ",", ";", "\t", "|" });
            cmbDelimiter.Location = new Point(26, 200);
            cmbDelimiter.Name = "cmbDelimiter";
            cmbDelimiter.Size = new Size(151, 28);
            cmbDelimiter.TabIndex = 6;
            cmbDelimiter.Text = ",";
            // 
            // cmbEncoding
            // 
            cmbEncoding.FormattingEnabled = true;
            cmbEncoding.Items.AddRange(new object[] { "UTF-8", "UTF-16", "Windows-1252", "Windows-1251" });
            cmbEncoding.Location = new Point(239, 131);
            cmbEncoding.Name = "cmbEncoding";
            cmbEncoding.Size = new Size(151, 28);
            cmbEncoding.TabIndex = 5;
            cmbEncoding.Text = "UTF-8";
            // 
            // cmbFormat
            // 
            cmbFormat.FormattingEnabled = true;
            cmbFormat.Items.AddRange(new object[] { "CSV", "JSON", "XML", "XLSX" });
            cmbFormat.Location = new Point(26, 131);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(151, 28);
            cmbFormat.TabIndex = 4;
            cmbFormat.Text = "CSV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(26, 108);
            label2.Name = "label2";
            label2.Size = new Size(66, 20);
            label2.TabIndex = 3;
            label2.Text = "Формат:";
            // 
            // buttonBrowse
            // 
            buttonBrowse.Location = new Point(334, 60);
            buttonBrowse.Name = "buttonBrowse";
            buttonBrowse.Size = new Size(94, 29);
            buttonBrowse.TabIndex = 2;
            buttonBrowse.Text = "Оглянути";
            buttonBrowse.UseVisualStyleBackColor = true;
            buttonBrowse.Click += buttonBrowse_Click;
            // 
            // txtFilePath
            // 
            txtFilePath.Location = new Point(26, 60);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(280, 27);
            txtFilePath.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(26, 37);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 0;
            label1.Text = "Шлях до файлу:";
            // 
            // tabPageData
            // 
            tabPageData.Controls.Add(buttonInfo1);
            tabPageData.Controls.Add(groupBox3);
            tabPageData.Controls.Add(groupBox2);
            tabPageData.Controls.Add(dataGridView1);
            tabPageData.Location = new Point(4, 29);
            tabPageData.Name = "tabPageData";
            tabPageData.Padding = new Padding(3);
            tabPageData.Size = new Size(1203, 532);
            tabPageData.TabIndex = 1;
            tabPageData.Text = "Дані";
            tabPageData.UseVisualStyleBackColor = true;
            // 
            // buttonInfo1
            // 
            buttonInfo1.Location = new Point(1068, 495);
            buttonInfo1.Name = "buttonInfo1";
            buttonInfo1.Size = new Size(129, 29);
            buttonInfo1.TabIndex = 4;
            buttonInfo1.Text = "Про програму";
            buttonInfo1.UseVisualStyleBackColor = true;
            buttonInfo1.Click += buttonInfo1_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(buttonResetSearch);
            groupBox3.Controls.Add(txtFullSearch);
            groupBox3.Controls.Add(btnSearch);
            groupBox3.Location = new Point(892, 274);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(298, 121);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Пошук";
            // 
            // buttonResetSearch
            // 
            buttonResetSearch.Location = new Point(114, 72);
            buttonResetSearch.Name = "buttonResetSearch";
            buttonResetSearch.Size = new Size(94, 29);
            buttonResetSearch.TabIndex = 2;
            buttonResetSearch.Text = "Скинути";
            buttonResetSearch.UseVisualStyleBackColor = true;
            buttonResetSearch.Click += buttonResetSearch_Click;
            // 
            // txtFullSearch
            // 
            txtFullSearch.Location = new Point(6, 26);
            txtFullSearch.Name = "txtFullSearch";
            txtFullSearch.Size = new Size(176, 27);
            txtFullSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(198, 26);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 0;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(txtValue);
            groupBox2.Controls.Add(buttonResetFilter);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(cmbOperator);
            groupBox2.Controls.Add(cmbProperty);
            groupBox2.Controls.Add(btnApply);
            groupBox2.Location = new Point(892, 48);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(298, 203);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Фільтри";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(61, 90);
            label7.Name = "label7";
            label7.Size = new Size(79, 20);
            label7.TabIndex = 7;
            label7.Text = "Значення:";
            // 
            // txtValue
            // 
            txtValue.Location = new Point(61, 113);
            txtValue.Name = "txtValue";
            txtValue.Size = new Size(176, 27);
            txtValue.TabIndex = 6;
            // 
            // buttonResetFilter
            // 
            buttonResetFilter.Location = new Point(47, 155);
            buttonResetFilter.Name = "buttonResetFilter";
            buttonResetFilter.Size = new Size(102, 29);
            buttonResetFilter.TabIndex = 5;
            buttonResetFilter.Text = "Очистити";
            buttonResetFilter.UseVisualStyleBackColor = true;
            buttonResetFilter.Click += buttonResetFilter_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(18, 34);
            label6.Name = "label6";
            label6.Size = new Size(81, 20);
            label6.TabIndex = 4;
            label6.Text = "Оператор:";
            label6.Click += label6_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(160, 34);
            label5.Name = "label5";
            label5.Size = new Size(92, 20);
            label5.TabIndex = 3;
            label5.Text = "Властивість:";
            // 
            // cmbOperator
            // 
            cmbOperator.FormattingEnabled = true;
            cmbOperator.Items.AddRange(new object[] { "=", ">", "<", "містить", "починається з" });
            cmbOperator.Location = new Point(18, 55);
            cmbOperator.Name = "cmbOperator";
            cmbOperator.Size = new Size(123, 28);
            cmbOperator.TabIndex = 2;
            cmbOperator.Text = ">";
            // 
            // cmbProperty
            // 
            cmbProperty.FormattingEnabled = true;
            cmbProperty.Location = new Point(160, 55);
            cmbProperty.Name = "cmbProperty";
            cmbProperty.Size = new Size(123, 28);
            cmbProperty.TabIndex = 1;
            // 
            // btnApply
            // 
            btnApply.Location = new Point(173, 155);
            btnApply.Name = "btnApply";
            btnApply.Size = new Size(110, 29);
            btnApply.TabIndex = 0;
            btnApply.Text = "Застосувати";
            btnApply.UseVisualStyleBackColor = true;
            btnApply.Click += btnApply_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Left;
            dataGridView1.Location = new Point(3, 3);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(883, 526);
            dataGridView1.TabIndex = 0;
            // 
            // tp2
            // 
            tp2.Controls.Add(plotView2);
            tp2.Controls.Add(buttonInfo);
            tp2.Controls.Add(groupBox6);
            tp2.Location = new Point(4, 29);
            tp2.Name = "tp2";
            tp2.Padding = new Padding(3);
            tp2.Size = new Size(1203, 532);
            tp2.TabIndex = 2;
            tp2.Text = "Графіки";
            tp2.UseVisualStyleBackColor = true;
            // 
            // plotView2
            // 
            plotView2.Dock = DockStyle.Left;
            plotView2.Location = new Point(3, 3);
            plotView2.Name = "plotView2";
            plotView2.PanCursor = Cursors.Hand;
            plotView2.Size = new Size(783, 526);
            plotView2.TabIndex = 5;
            plotView2.Text = "plotView1";
            plotView2.ZoomHorizontalCursor = Cursors.SizeWE;
            plotView2.ZoomRectangleCursor = Cursors.SizeNWSE;
            plotView2.ZoomVerticalCursor = Cursors.SizeNS;
            // 
            // buttonInfo
            // 
            buttonInfo.Location = new Point(1068, 497);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(129, 29);
            buttonInfo.TabIndex = 4;
            buttonInfo.Text = "Про програму";
            buttonInfo.UseVisualStyleBackColor = true;
            buttonInfo.Click += buttonInfo_Click;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(buttonGenerateGraph);
            groupBox6.Controls.Add(buttonExportpng);
            groupBox6.Controls.Add(label10);
            groupBox6.Controls.Add(cmbChartType);
            groupBox6.Controls.Add(label9);
            groupBox6.Controls.Add(label8);
            groupBox6.Controls.Add(cmbXProperty);
            groupBox6.Controls.Add(cmbYProperty);
            groupBox6.Location = new Point(809, 28);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(349, 238);
            groupBox6.TabIndex = 1;
            groupBox6.TabStop = false;
            groupBox6.Text = "Побудова графіків";
            // 
            // buttonGenerateGraph
            // 
            buttonGenerateGraph.Location = new Point(181, 169);
            buttonGenerateGraph.Name = "buttonGenerateGraph";
            buttonGenerateGraph.Size = new Size(128, 50);
            buttonGenerateGraph.TabIndex = 8;
            buttonGenerateGraph.Text = "Згенерувати";
            buttonGenerateGraph.UseVisualStyleBackColor = true;
            buttonGenerateGraph.Click += button2_Click_1;
            // 
            // buttonExportpng
            // 
            buttonExportpng.Location = new Point(29, 169);
            buttonExportpng.Name = "buttonExportpng";
            buttonExportpng.Size = new Size(128, 50);
            buttonExportpng.TabIndex = 7;
            buttonExportpng.Text = "Експортувати png";
            buttonExportpng.UseVisualStyleBackColor = true;
            buttonExportpng.Click += button1_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(130, 96);
            label10.Name = "label10";
            label10.Size = new Size(93, 20);
            label10.TabIndex = 6;
            label10.Text = "Тип графіку:";
            // 
            // cmbChartType
            // 
            cmbChartType.FormattingEnabled = true;
            cmbChartType.Items.AddRange(new object[] { "Стовпчиковий", "Лінійний", "Кругова діаграма" });
            cmbChartType.Location = new Point(106, 119);
            cmbChartType.Name = "cmbChartType";
            cmbChartType.Size = new Size(151, 28);
            cmbChartType.TabIndex = 5;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(181, 36);
            label9.Name = "label9";
            label9.Size = new Size(52, 20);
            label9.TabIndex = 4;
            label9.Text = "Вісь Y:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 36);
            label8.Name = "label8";
            label8.Size = new Size(53, 20);
            label8.TabIndex = 3;
            label8.Text = "Вісь X:";
            // 
            // cmbXProperty
            // 
            cmbXProperty.FormattingEnabled = true;
            cmbXProperty.Items.AddRange(new object[] { "Year", "Rating", "RuntimeMinutes", "Votes", "RevenueMillions", "Metascore" });
            cmbXProperty.Location = new Point(6, 59);
            cmbXProperty.Name = "cmbXProperty";
            cmbXProperty.Size = new Size(151, 28);
            cmbXProperty.TabIndex = 2;
            // 
            // cmbYProperty
            // 
            cmbYProperty.FormattingEnabled = true;
            cmbYProperty.Items.AddRange(new object[] { "Year", "Rating", "RuntimeMinutes", "Votes", "RevenueMillions", "Metascore" });
            cmbYProperty.Location = new Point(181, 59);
            cmbYProperty.Name = "cmbYProperty";
            cmbYProperty.Size = new Size(151, 28);
            cmbYProperty.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1211, 565);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tabPageData.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tp2.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            groupBox6.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPageData;
        private GroupBox groupBox1;
        private Label label3;
        private ComboBox cmbDelimiter;
        private ComboBox cmbEncoding;
        private ComboBox cmbFormat;
        private Label label2;
        private Button buttonBrowse;
        private TextBox txtFilePath;
        private Label label1;
        private Button buttonImport;
        private CheckBox chkHeaders;
        private Label label4;
        private GroupBox groupBox3;
        private GroupBox groupBox2;
        private DataGridView dataGridView1;
        private GroupBox groupBox4;
        private Button buttonExport;
        private ComboBox cmbExportFormat;
        private TextBox txtFullSearch;
        private Button btnSearch;
        private Button buttonResetFilter;
        private Label label6;
        private Label label5;
        private ComboBox cmbOperator;
        private ComboBox cmbProperty;
        private Button btnApply;
        private Label label7;
        private TextBox txtValue;
        private Button buttonResetSearch;
        private GroupBox groupBox5;
        private Button buttonDOCXSummary;
        private Button buttonXLSXreport;
        private TabPage tp2;
        private GroupBox groupBox6;
        private Label label10;
        private ComboBox cmbChartType;
        private Label label9;
        private Label label8;
        private ComboBox cmbXProperty;
        private ComboBox cmbYProperty;
        private Button buttonGenerateGraph;
        private Button buttonExportpng;
        private Button buttonInfo2;
        private Button buttonInfo1;
        private Button buttonInfo;
        private OxyPlot.WindowsForms.PlotView plotView2;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel toolStripStatusLabel3;
    }
}
