namespace pr19_1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.GeneralDataGridView = new System.Windows.Forms.DataGridView();
            this.NameSubjectComboBox = new System.Windows.Forms.ComboBox();
            this.GroupComboBox = new System.Windows.Forms.ComboBox();
            this.CountSubjectNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.AddButton = new System.Windows.Forms.Button();
            this.FillButton = new System.Windows.Forms.Button();
            this.AvarageButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.AvgChart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GeneralDataGridView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CountSubjectNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AvgChart)).BeginInit();
            this.SuspendLayout();
            // 
            // GeneralDataGridView
            // 
            this.GeneralDataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GeneralDataGridView.Location = new System.Drawing.Point(12, 48);
            this.GeneralDataGridView.Name = "GeneralDataGridView";
            this.GeneralDataGridView.Size = new System.Drawing.Size(443, 322);
            this.GeneralDataGridView.TabIndex = 0;
            // 
            // NameSubjectComboBox
            // 
            this.NameSubjectComboBox.FormattingEnabled = true;
            this.NameSubjectComboBox.Items.AddRange(new object[] {
            "ОАиП",
            "ОСиС",
            "РВиМП"});
            this.NameSubjectComboBox.Location = new System.Drawing.Point(475, 97);
            this.NameSubjectComboBox.Name = "NameSubjectComboBox";
            this.NameSubjectComboBox.Size = new System.Drawing.Size(121, 21);
            this.NameSubjectComboBox.TabIndex = 1;
            // 
            // GroupComboBox
            // 
            this.GroupComboBox.FormattingEnabled = true;
            this.GroupComboBox.Items.AddRange(new object[] {
            "ИП-23-3",
            "ИП-24-3",
            "ИП-24-4",
            "ИП-23-7к"});
            this.GroupComboBox.Location = new System.Drawing.Point(63, 12);
            this.GroupComboBox.Name = "GroupComboBox";
            this.GroupComboBox.Size = new System.Drawing.Size(121, 21);
            this.GroupComboBox.TabIndex = 2;
            this.GroupComboBox.SelectedIndexChanged += new System.EventHandler(this.GroupComboBox_SelectedIndexChanged);
            // 
            // CountSubjectNumericUpDown
            // 
            this.CountSubjectNumericUpDown.Location = new System.Drawing.Point(549, 48);
            this.CountSubjectNumericUpDown.Name = "CountSubjectNumericUpDown";
            this.CountSubjectNumericUpDown.Size = new System.Drawing.Size(47, 20);
            this.CountSubjectNumericUpDown.TabIndex = 3;
            this.CountSubjectNumericUpDown.ValueChanged += new System.EventHandler(this.CountSubjectNumericUpDown_ValueChanged);
            // 
            // AddButton
            // 
            this.AddButton.Location = new System.Drawing.Point(500, 124);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 23);
            this.AddButton.TabIndex = 4;
            this.AddButton.Text = "Добавить";
            this.AddButton.UseVisualStyleBackColor = true;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // FillButton
            // 
            this.FillButton.Location = new System.Drawing.Point(500, 153);
            this.FillButton.Name = "FillButton";
            this.FillButton.Size = new System.Drawing.Size(75, 23);
            this.FillButton.TabIndex = 5;
            this.FillButton.Text = "Заполнить";
            this.FillButton.UseVisualStyleBackColor = true;
            this.FillButton.Click += new System.EventHandler(this.FillButton_Click);
            // 
            // AvarageButton
            // 
            this.AvarageButton.Location = new System.Drawing.Point(500, 182);
            this.AvarageButton.Name = "AvarageButton";
            this.AvarageButton.Size = new System.Drawing.Size(75, 23);
            this.AvarageButton.TabIndex = 6;
            this.AvarageButton.Text = "Сред. балл";
            this.AvarageButton.UseVisualStyleBackColor = true;
            this.AvarageButton.Click += new System.EventHandler(this.AvarageButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.Location = new System.Drawing.Point(380, 399);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 7;
            this.ClearButton.Text = "Очистить";
            this.ClearButton.UseVisualStyleBackColor = true;
            // 
            // AvgChart
            // 
            chartArea3.Name = "ChartArea1";
            this.AvgChart.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.AvgChart.Legends.Add(legend3);
            this.AvgChart.Location = new System.Drawing.Point(500, 229);
            this.AvgChart.Name = "AvgChart";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.AvgChart.Series.Add(series3);
            this.AvgChart.Size = new System.Drawing.Size(249, 184);
            this.AvgChart.TabIndex = 8;
            this.AvgChart.Text = "chart1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Группа";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(218, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "3-й семестр";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(472, 55);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 13);
            this.label3.TabIndex = 11;
            this.label3.Text = "Количество";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(509, 81);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(55, 13);
            this.label4.TabIndex = 12;
            this.label4.Text = "название";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.AvgChart);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.AvarageButton);
            this.Controls.Add(this.FillButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.CountSubjectNumericUpDown);
            this.Controls.Add(this.GroupComboBox);
            this.Controls.Add(this.NameSubjectComboBox);
            this.Controls.Add(this.GeneralDataGridView);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.GeneralDataGridView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CountSubjectNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AvgChart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GeneralDataGridView;
        private System.Windows.Forms.ComboBox NameSubjectComboBox;
        private System.Windows.Forms.ComboBox GroupComboBox;
        private System.Windows.Forms.NumericUpDown CountSubjectNumericUpDown;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button FillButton;
        private System.Windows.Forms.Button AvarageButton;
        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.DataVisualization.Charting.Chart AvgChart;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
    }
}

