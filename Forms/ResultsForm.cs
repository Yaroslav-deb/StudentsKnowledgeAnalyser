using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;
using System.Linq;

namespace StudentsKnowledgeAnalyser.Forms
{
    public partial class ResultsForm : Form
    {
        private List<StudentInfo> _students;
        private List<string> _languages;
        private string _currentFilePath;

        public ResultsForm(List<StudentInfo> students, List<string> languages, string filePath = null)
        {
            InitializeComponent();
            _students = students;
            _languages = languages;
            _currentFilePath = filePath;

            GenerateDynamicTable();
            AdjustFormSize();
            SetupButtons();
        }

        private void SetupButtons()
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                btnExportExcel.Enabled = true;
                btnExportExcel.BackColor = System.Drawing.Color.SeaGreen;
                btnExportExcel.Visible = true;

                btnUpdateExcel.Enabled = false;
                btnUpdateExcel.BackColor = System.Drawing.Color.DimGray;
                btnUpdateExcel.Visible = false;
            }
            else
            {
                btnExportExcel.Enabled = false;
                btnExportExcel.BackColor = System.Drawing.Color.DimGray;
                btnExportExcel.Visible = false;

                btnUpdateExcel.Enabled = true;
                btnUpdateExcel.BackColor = System.Drawing.Color.DodgerBlue;
                btnUpdateExcel.Visible = true;
            }
        }

        private void SaveToExcel(string path)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Аналіз");

                    for (int i = 0; i < dgvResults.Columns.Count; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = dgvResults.Columns[i].HeaderText;
                    }
                    for (int r = 0; r < dgvResults.Rows.Count; r++)
                    {
                        for (int c = 0; c < dgvResults.Columns.Count; c++)
                        {
                            worksheet.Cell(r + 2, c + 1).Value = dgvResults.Rows[r].Cells[c].Value?.ToString();
                        }
                    }

                    worksheet.Columns().AdjustToContents();
                    workbook.SaveAs(path);
                    MessageBox.Show($"Збережено за шляхом:\n{path}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message);
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            string projectDir = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.Parent.FullName;
            string dbFolder = Path.Combine(projectDir, "db");
            if (!Directory.Exists(dbFolder)) Directory.CreateDirectory(dbFolder);

            string timestamp = DateTime.Now.ToString("ddMMyyyy_HHmm");
            string newPath = Path.Combine(dbFolder, $"Analysis_{timestamp}.xlsx");

            SaveToExcel(newPath);
        }

        private void btnUpdateExcel_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_currentFilePath))
            {
                SaveToExcel(_currentFilePath);
            }
        }

        private void GenerateDynamicTable()
        {
            dgvResults.RowHeadersVisible = false;

            dgvResults.Columns.Clear();

            dgvResults.Columns.Add("StudentName", "ПІБ Студента");

            foreach (var lang in _languages)
            {
                dgvResults.Columns.Add(lang, lang);
            }

            foreach (var student in _students)
            {
                int rowIndex = dgvResults.Rows.Add();
                dgvResults.Rows[rowIndex].Cells[0].Value = student.Name;

                for (int i = 0; i < _languages.Count; i++)
                {
                    string currentLang = _languages[i];
                    dgvResults.Rows[rowIndex].Cells[i + 1].Value =
                        student.Languages.Contains(currentLang) ? "✓" : "-";
                }
            }
        }

       
        private void btnBack_Click(object sender, EventArgs e)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f is MainForm)
                {
                    f.Show();
                    break;
                }
            }

            this.FormClosed -= ResultsForm_FormClosed;
            this.Close();
        }

        private void ResultsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void AdjustFormSize()
        {
            int totalColumnsWidth = 0;
            foreach (DataGridViewColumn col in dgvResults.Columns)
                totalColumnsWidth += col.Width;

            this.Width = Math.Max(totalColumnsWidth + 60, 600);

            int center = this.ClientSize.Width / 2;
            btnBack.Left = center - btnBack.Width - 10;
            btnExportExcel.Left = center + 10;
            btnUpdateExcel.Left = btnExportExcel.Left;
        }
    }
}