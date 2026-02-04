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

        private void FillButton_Click(object sender, EventArgs e, DataGridWiewRow row)
        {
            
        }
        public int N, M;

        private void AvarageButton_Click(object sender, EventArgs e)
        {
            for (int j = 0; j < M; j++)
            {

                GeneralDataGridView.Rows[i].Cells[j].Value


            }
        }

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
    }
}
