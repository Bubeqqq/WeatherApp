namespace WeatherApp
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            FeelsLikeLabel = new Label();
            label6 = new Label();
            label1 = new Label();
            label2 = new Label();
            WeatherLabel = new Label();
            TemperatureLabel = new Label();
            label5 = new Label();
            WindLabel = new Label();
            label4 = new Label();
            PressureLabel = new Label();
            label3 = new Label();
            HumidityLabel = new Label();
            WeatherPicture = new PictureBox();
            MapTable = new TableLayoutPanel();
            CityName = new ComboBox();
            tableLayoutPanel5 = new TableLayoutPanel();
            TimeBar = new TrackBar();
            TimeBarValue = new DateTimePicker();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)WeatherPicture).BeginInit();
            MapTable.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TimeBar).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.BackColor = SystemColors.ActiveCaption;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel4, 0, 2);
            tableLayoutPanel1.Controls.Add(MapTable, 0, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel5, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            tableLayoutPanel1.Size = new Size(1028, 599);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetPartial;
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel3, 0, 0);
            tableLayoutPanel4.Controls.Add(WeatherPicture, 1, 0);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(4, 332);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 1;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Size = new Size(1020, 263);
            tableLayoutPanel4.TabIndex = 13;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.BackColor = SystemColors.ActiveCaption;
            tableLayoutPanel3.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetPartial;
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(FeelsLikeLabel, 1, 2);
            tableLayoutPanel3.Controls.Add(label6, 0, 2);
            tableLayoutPanel3.Controls.Add(label1, 0, 0);
            tableLayoutPanel3.Controls.Add(label2, 0, 1);
            tableLayoutPanel3.Controls.Add(WeatherLabel, 1, 0);
            tableLayoutPanel3.Controls.Add(TemperatureLabel, 1, 1);
            tableLayoutPanel3.Controls.Add(label5, 0, 5);
            tableLayoutPanel3.Controls.Add(WindLabel, 1, 5);
            tableLayoutPanel3.Controls.Add(label4, 0, 4);
            tableLayoutPanel3.Controls.Add(PressureLabel, 1, 4);
            tableLayoutPanel3.Controls.Add(label3, 0, 3);
            tableLayoutPanel3.Controls.Add(HumidityLabel, 1, 3);
            tableLayoutPanel3.Location = new Point(6, 6);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 6;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            tableLayoutPanel3.Size = new Size(802, 251);
            tableLayoutPanel3.TabIndex = 2;
            // 
            // FeelsLikeLabel
            // 
            FeelsLikeLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            FeelsLikeLabel.AutoSize = true;
            FeelsLikeLabel.Font = new Font("Segoe UI", 10F);
            FeelsLikeLabel.Location = new Point(405, 85);
            FeelsLikeLabel.Name = "FeelsLikeLabel";
            FeelsLikeLabel.Size = new Size(391, 38);
            FeelsLikeLabel.TabIndex = 13;
            FeelsLikeLabel.Text = "Error";
            FeelsLikeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(6, 85);
            label6.Name = "label6";
            label6.Size = new Size(390, 38);
            label6.TabIndex = 12;
            label6.Text = "Odczuwalna";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(6, 3);
            label1.Name = "label1";
            label1.Size = new Size(390, 38);
            label1.TabIndex = 0;
            label1.Text = "Pogoda";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(6, 44);
            label2.Name = "label2";
            label2.Size = new Size(390, 38);
            label2.TabIndex = 1;
            label2.Text = "Temperatura";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WeatherLabel
            // 
            WeatherLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WeatherLabel.AutoSize = true;
            WeatherLabel.Font = new Font("Segoe UI", 10F);
            WeatherLabel.Location = new Point(405, 3);
            WeatherLabel.Name = "WeatherLabel";
            WeatherLabel.Size = new Size(391, 38);
            WeatherLabel.TabIndex = 6;
            WeatherLabel.Text = "Error";
            WeatherLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // TemperatureLabel
            // 
            TemperatureLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TemperatureLabel.AutoSize = true;
            TemperatureLabel.Font = new Font("Segoe UI", 10F);
            TemperatureLabel.Location = new Point(405, 44);
            TemperatureLabel.Name = "TemperatureLabel";
            TemperatureLabel.Size = new Size(391, 38);
            TemperatureLabel.TabIndex = 7;
            TemperatureLabel.Text = "Error";
            TemperatureLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(6, 208);
            label5.Name = "label5";
            label5.Size = new Size(390, 40);
            label5.TabIndex = 4;
            label5.Text = "Wiatr";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WindLabel
            // 
            WindLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            WindLabel.AutoSize = true;
            WindLabel.Font = new Font("Segoe UI", 10F);
            WindLabel.Location = new Point(405, 208);
            WindLabel.Name = "WindLabel";
            WindLabel.Size = new Size(391, 40);
            WindLabel.TabIndex = 9;
            WindLabel.Text = "Error";
            WindLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(6, 167);
            label4.Name = "label4";
            label4.Size = new Size(390, 38);
            label4.TabIndex = 3;
            label4.Text = "Ciśnienie";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // PressureLabel
            // 
            PressureLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PressureLabel.AutoSize = true;
            PressureLabel.Font = new Font("Segoe UI", 10F);
            PressureLabel.Location = new Point(405, 167);
            PressureLabel.Name = "PressureLabel";
            PressureLabel.Size = new Size(391, 38);
            PressureLabel.TabIndex = 11;
            PressureLabel.Text = "Error";
            PressureLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(6, 126);
            label3.Name = "label3";
            label3.Size = new Size(390, 38);
            label3.TabIndex = 2;
            label3.Text = "Wilgotność";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // HumidityLabel
            // 
            HumidityLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            HumidityLabel.AutoSize = true;
            HumidityLabel.Font = new Font("Segoe UI", 10F);
            HumidityLabel.Location = new Point(405, 126);
            HumidityLabel.Name = "HumidityLabel";
            HumidityLabel.Size = new Size(391, 38);
            HumidityLabel.TabIndex = 10;
            HumidityLabel.Text = "Error";
            HumidityLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // WeatherPicture
            // 
            WeatherPicture.Dock = DockStyle.Fill;
            WeatherPicture.Location = new Point(817, 6);
            WeatherPicture.Name = "WeatherPicture";
            WeatherPicture.Size = new Size(197, 251);
            WeatherPicture.TabIndex = 3;
            WeatherPicture.TabStop = false;
            // 
            // MapTable
            // 
            MapTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            MapTable.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetDouble;
            MapTable.ColumnCount = 2;
            MapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            MapTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            MapTable.Controls.Add(CityName, 0, 0);
            MapTable.Location = new Point(4, 64);
            MapTable.Name = "MapTable";
            MapTable.RowCount = 1;
            MapTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            MapTable.Size = new Size(1020, 261);
            MapTable.TabIndex = 1;
            // 
            // CityName
            // 
            CityName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            CityName.FormattingEnabled = true;
            CityName.Items.AddRange(new object[] { "Warszawa", "Londyn", "Paryż", "Rzym", "Berlin", "Madryt", "Wiedeń", "Praga", "Budapeszt", "Amsterdam", "Sztokholm", "Kopenhaga", "Ateny", "Lizbona", "Dublin", "Helsinki", "Oslo", "Bruksela", "Bukareszt", "Belgrad" });
            CityName.Location = new Point(6, 116);
            CityName.Name = "CityName";
            CityName.Size = new Size(196, 28);
            CityName.TabIndex = 12;
            CityName.SelectedIndexChanged += CityName_SelectedIndexChanged;
            CityName.KeyPress += CityName_KeyPress;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.CellBorderStyle = TableLayoutPanelCellBorderStyle.OutsetDouble;
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel5.Controls.Add(TimeBar, 0, 0);
            tableLayoutPanel5.Controls.Add(TimeBarValue, 1, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(4, 4);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(1020, 53);
            tableLayoutPanel5.TabIndex = 14;
            // 
            // TimeBar
            // 
            TimeBar.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TimeBar.LargeChange = 1;
            TimeBar.Location = new Point(6, 6);
            TimeBar.Maximum = 40;
            TimeBar.Name = "TimeBar";
            TimeBar.Size = new Size(802, 41);
            TimeBar.TabIndex = 0;
            TimeBar.TickStyle = TickStyle.Both;
            TimeBar.Scroll += TimeBar_Scroll;
            // 
            // TimeBarValue
            // 
            TimeBarValue.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            TimeBarValue.CustomFormat = "MM-dd ddd HH:mm";
            TimeBarValue.Enabled = false;
            TimeBarValue.Format = DateTimePickerFormat.Custom;
            TimeBarValue.Location = new Point(817, 13);
            TimeBarValue.Name = "TimeBarValue";
            TimeBarValue.Size = new Size(197, 27);
            TimeBarValue.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1028, 599);
            Controls.Add(tableLayoutPanel1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Aplikacja Pogodowa";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)WeatherPicture).EndInit();
            MapTable.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TimeBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel MapTable;
        private TableLayoutPanel tableLayoutPanel3;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label WeatherLabel;
        private Label HumidityLabel;
        private Label TemperatureLabel;
        private Label PressureLabel;
        private Label WindLabel;
        private ComboBox CityName;
        private TableLayoutPanel tableLayoutPanel4;
        private TrackBar TimeBar;
        private TableLayoutPanel tableLayoutPanel5;
        private DateTimePicker TimeBarValue;
        private Label FeelsLikeLabel;
        private Label label6;
        private PictureBox WeatherPicture;
    }
}
