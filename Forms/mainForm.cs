using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;
using System.IO;

namespace StudentsKnowledgeAnalyser.Forms
{
    public partial class MainForm : Form
    {
        private List<StudentInfo> studentsList = new List<StudentInfo>();
        private string importedFilePath = null;

        public MainForm()
        {
            InitializeComponent();
        }
        private void btnAddLanguage_Click(object sender, EventArgs e)
        {
            string newLang = txtNewLanguage.Text.Trim();

            if (string.IsNullOrEmpty(newLang))
            {
                MessageBox.Show("Введіть назву мови!");
                return;
            }

            if (!checkedListBoxLanguages.Items.Contains(newLang))
            {
                checkedListBoxLanguages.Items.Add(newLang);
                txtNewLanguage.Clear();
                txtNewLanguage.Focus();
            }
            else
            {
                MessageBox.Show("Ця мова вже є у списку.");
            }
        }

        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введіть ПІБ студента.");
                return;
            }

            var student = new StudentInfo { Name = txtName.Text.Trim() };

            foreach (var item in checkedListBoxLanguages.CheckedItems)
            {
                student.Languages.Add(item.ToString());
            }

            studentsList.Add(student);

            txtName.Clear();
            for (int i = 0; i < checkedListBoxLanguages.Items.Count; i++)
                checkedListBoxLanguages.SetItemChecked(i, false);

            MessageBox.Show($"Студента {student.Name} додано!");
        }

        private void btnShowResults_Click(object sender, EventArgs e)
        {
            if (studentsList.Count == 0)
            {
                MessageBox.Show("Додайте хоча б одного студента.");
                return;
            }

            List<string> allLangs = checkedListBoxLanguages.Items.Cast<string>().ToList();

            ResultsForm rf = new ResultsForm(studentsList, allLangs, importedFilePath);
            this.Hide();
            rf.Show();
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog { Filter = "Excel Workbook|*.xlsx" };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    importedFilePath = ofd.FileName;

                    using (var workbook = new XLWorkbook(importedFilePath))
                    {
                        var worksheet = workbook.Worksheet(1);
                        var rows = worksheet.RangeUsed().RowsUsed().Skip(1);

                        foreach (var row in rows)
                        {
                            string studentName = row.Cell(1).Value.ToString();
                            if (string.IsNullOrEmpty(studentName)) continue;

                            var student = new StudentInfo { Name = studentName };

                            for (int c = 2; c <= worksheet.ColumnsUsed().Count(); c++)
                            {
                                string lang = worksheet.Cell(1, c).Value.ToString();
                                string val = row.Cell(c).Value.ToString();

                                if (val == "✓") student.Languages.Add(lang);

                                if (!checkedListBoxLanguages.Items.Contains(lang))
                                    checkedListBoxLanguages.Items.Add(lang);
                            }
                            studentsList.Add(student);
                        }
                    }
                    MessageBox.Show("Дані імпортовано успішно!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка імпорту: " + ex.Message);
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}