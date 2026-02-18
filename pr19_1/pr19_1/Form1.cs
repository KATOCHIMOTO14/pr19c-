using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Windows.Forms.DataVisualization.Charting;
using Excel = Microsoft.Office.Interop.Excel;
using Word = Microsoft.Office.Interop.Word;
using Microsoft.Office.Interop.Word;

namespace pr19_1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            GeneralDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            GeneralDataGridView.RowHeadersWidth = 150;
            
        }
        ///<summary>
        /// функция заполнения первого столбца таблицы фамилиями студентов из файла
        /// </summary>
        private void readFromFile()
        {
            string filePath = $@"{GroupComboBox.Text}.txt";

            if (!File.Exists(filePath))
            {
                MessageBox.Show("Файл не найден");
                return;
            }
            var lines = File.ReadAllLines(filePath);
            int n = lines.Length;
            // очищаем таблицу
            GeneralDataGridView.Rows.Clear();

            //Устанавливаем нужное число строк + 1 (если нужно оставить пустую строку в конце)
            GeneralDataGridView.RowCount = n + 1;

            //Заполнить первый столбец фамилиямистудентов
            for (int i = 0; i < n; i++)
            {
                GeneralDataGridView.Rows[i].HeaderCell.Value = lines[i].Trim();

            }
        }

       

        /// <summary>
        /// выбор количества предметов
        /// </summary>
        
        private void CountSubjectNumericUpDown_ValueChanged(object sender, EventArgs e)
        {
            int desiredColumnCount = (int)CountSubjectNumericUpDown.Value;
            int currentColumnCount = GeneralDataGridView.Columns.Count;

            //Добавляем колонки, если их меньше
            while (currentColumnCount < desiredColumnCount)
            {
                GeneralDataGridView.Columns.Add("", "");
                currentColumnCount++;
            }

            //Удаляем колонки, если их больше
            while (currentColumnCount > desiredColumnCount)
            {
                int index = currentColumnCount - 1;

                GeneralDataGridView.Columns.RemoveAt(index);
                currentColumnCount--;
            }
        }
        /// <summary>
        /// выбор названия для предмета
        /// </summary>

        private void AddButton_Click(object sender, EventArgs e)
        {
            string newColumnName = NameSubjectComboBox.Text;
            bool columnExists = false;

            //Проверка, есть ли уже такой столбец
            foreach (DataGridViewColumn col in GeneralDataGridView.Columns)
            {
                if (col.Name == newColumnName)
                {
                    columnExists = true;
                    break;
                }
            }

            if (columnExists)
            {
                MessageBox.Show("Предмет с таким названием уже существует.");
                return;
            }

            //Поиск пустой колонки для вставки
            bool columnAdded = false;
            foreach (DataGridViewColumn col in GeneralDataGridView.Columns)
            {
                if (string.IsNullOrEmpty(col.Name))
                {
                    col.Name = newColumnName;
                    col.HeaderText = newColumnName;
                    columnAdded = true;
                    break;
                }
            }

            if (!columnAdded)
            {
                MessageBox.Show("Нет пустых колонок");
            }
        }

        private void GroupComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            GeneralDataGridView.TopLeftHeaderCell.Value = "ФИ";
            readFromFile();

        }

        public int N, M;
        private int i;
        private int j;

        private void FillButton_Click(object sender, EventArgs e)
        {
            N=GeneralDataGridView.Rows.Count-2;
            M=GeneralDataGridView.Columns.Count;
            Random rand = new Random();
            for (int i = 0; i < N; i++)     
            {
                for (int j = 0; j < M; j++)	
                {

                    GeneralDataGridView.Rows[i].Cells[j].Value = rand.Next(2, 6);
                    

                }

            }
            GeneralDataGridView.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
            for (int i = 0; i < N; i++)         //Все строки
                for (int j = 0; j < M; j++)     //Все столбцы
                {
                    GeneralDataGridView[j, i].ToolTipText = "Ячейка";
                    GeneralDataGridView[j, i].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    GeneralDataGridView[j, i].Style.SelectionBackColor = Color.Blue;
                    GeneralDataGridView[j, i].Style.SelectionForeColor = Color.White;
                    if (GeneralDataGridView[j, i].Value.ToString() == "5")
                    {
                        GeneralDataGridView[j, i].Style.BackColor = Color.Green;
                        GeneralDataGridView[j, i].Style.ForeColor = Color.Yellow;
                    }
                }

            for (int i = 0; i < N; i++)         //Все строки
                for (int j = 0; j < M; j++)     //Все столбцы
                {
                    GeneralDataGridView[j, i].ToolTipText = "Ячейка";
                    GeneralDataGridView[j, i].Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    GeneralDataGridView[j, i].Style.SelectionBackColor = Color.Blue;
                    GeneralDataGridView[j, i].Style.SelectionForeColor = Color.White;
                    if (GeneralDataGridView[j, i].Value.ToString() == "2")
                    {
                        GeneralDataGridView[j, i].Style.BackColor = Color.Red;
                        GeneralDataGridView[j, i].Style.ForeColor = Color.White;
                    }
                }

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < M; j++)
                {

                    GeneralDataGridView.Rows[i].Cells[j].Value = null;


                }

            }
        }

        double sredbal;

private void sred()
        { 
        double sum = 0;
        GeneralDataGridView.Rows[N].HeaderCell.Value = "средний балл: ";
            for (int j = 0; j<M ; j++)
            {
                sum = 0;

                for (int i = 0; i<GeneralDataGridView.Rows.Count - 1; i++)
                {
                    sum += Convert.ToDouble(GeneralDataGridView.Rows[i].Cells[0].Value);
                }
    double sredbal = sum / (GeneralDataGridView.Rows.Count - 1);
    //   MessageBox.Show(i.ToString());
    GeneralDataGridView.Rows[N].Cells[j].Value = sredbal;
            }
}

private void AvarageButton_Click(object sender, EventArgs e)
        {
          sred();   
        }

       

        private void button1_Click(object sender, EventArgs e)
        {
            chart1.Series.Clear();
            chart1.ChartAreas.Clear();

            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            chart1.ChartAreas.Add(chartArea);

            System.Windows.Forms.DataVisualization.Charting.Series series = new System.Windows.Forms.DataVisualization.Charting.Series("Средний балл по предметам: ");
            series.ChartType = SeriesChartType.Column;


            for(int i=0;i<M;i++)
            series.Points.AddXY(GeneralDataGridView.Columns[i].HeaderText, GeneralDataGridView.Rows[N].Cells[i].Value);


            series.Color = Color.Fuchsia;
            series.BackHatchStyle = ChartHatchStyle.DarkDownwardDiagonal;

            chart1.Series.Add(series);

            chart1.ChartAreas[0].AxisX.Title = "Предметы";
            chart1.ChartAreas[0].AxisY.Title = "Оценки";

            System.Windows.Forms.DataVisualization.Charting.Chart chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            chart.Dock = DockStyle.Fill;
            this.Controls.Add(chart);
            //string subjectName = GeneralDataGridView.Columns[j].HeaderText;
            //AvgChart.Series[0].Points.AddXY(subjectName, sredbal);
        }

        private void button3_Click(object sender, EventArgs e)
        {
          Word.Application wordApp = new Word.Application();
           wordApp.Visible = true;
            Word.Document doc = wordApp.Documents.Add();

            int rows = GeneralDataGridView.Rows.Count;
            int cols = GeneralDataGridView.Columns.Count;

            Word.Table table = doc.Tables.Add(doc.Range(0, 0), rows, cols);
            table.Borders.Enable = 1;

            for (int j = 0; j < cols; j++)
                table.Cell(1, j + 1).Range.Text = GeneralDataGridView.Columns[j].HeaderText;

            for (int i = 0; i < GeneralDataGridView.Rows.Count; i++)
                for (int j = 0; j < cols; j++)
                    table.Cell(i + 2, j + 1).Range.Text =
                        GeneralDataGridView.Rows[i].Cells[j].Value?.ToString();
        }
        

        private void button2_Click(object sender, EventArgs e)
        {
            var application = new Excel.Application();
            application.SheetsInNewWorkbook = 1;
            Excel.Workbook workbook = application.Workbooks.Add(Type.Missing);
            Excel.Worksheet worksheet = application.Worksheets.Item[1];
            worksheet.Name = "успеваемость";
            worksheet.Cells[1,1] = GeneralDataGridView.Columns[0].HeaderCell.Value;
            worksheet.Cells[1,2] = GeneralDataGridView.Columns[1].HeaderCell.Value;
            worksheet.Cells[1,3] = GeneralDataGridView.Columns[2].HeaderCell.Value;
            worksheet.Cells[1,4] = GeneralDataGridView.Columns[3].HeaderCell.Value;


            for (int j = 2; j < N; j++)
            {
                worksheet.Cells[j, 1] = GeneralDataGridView.Rows[j].HeaderCell.Value;
                worksheet.Cells[j, 2] = GeneralDataGridView[0, j - 2].Value;
                worksheet.Cells[j, 3] = GeneralDataGridView[1, j - 2].Value;
                worksheet.Cells[j, 4] = GeneralDataGridView[2, j - 2].Value;
                worksheet.Cells[j, 5] = GeneralDataGridView[3, j - 2].Value;

            }
            application.Visible = true;
        }

    }
}
