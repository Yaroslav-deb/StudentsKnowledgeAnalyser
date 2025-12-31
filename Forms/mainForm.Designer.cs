namespace StudentsKnowledgeAnalyser.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.checkedListBoxLanguages = new System.Windows.Forms.CheckedListBox();
            this.txtNewLanguage = new System.Windows.Forms.TextBox();
            this.btnAddLanguage = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.btnAddStudent = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.btnShowResults = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.btnImportExcel = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(25, 20);
            this.label1.Text = "ПІБ Студента:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(25, 40);
            this.txtName.Size = new System.Drawing.Size(250, 23);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(25, 80);
            this.label2.Text = "Виберіть мови:";
            // 
            // checkedListBoxLanguages
            // 
            this.checkedListBoxLanguages.CheckOnClick = true;
            this.checkedListBoxLanguages.Items.AddRange(new object[] { "C#", "Java", "Python", "C++", "JavaScript" });
            this.checkedListBoxLanguages.Location = new System.Drawing.Point(25, 100);
            this.checkedListBoxLanguages.Size = new System.Drawing.Size(250, 112);
            // 
            // txtNewLanguage
            // 
            this.txtNewLanguage.Location = new System.Drawing.Point(25, 230);
            this.txtNewLanguage.Size = new System.Drawing.Size(140, 23);
            // 
            // btnAddLanguage
            // 
            this.btnAddLanguage.BackColor = System.Drawing.Color.MediumSlateBlue;
            this.btnAddLanguage.BorderRadius = 15;
            this.btnAddLanguage.Location = new System.Drawing.Point(175, 225);
            this.btnAddLanguage.Size = new System.Drawing.Size(100, 30);
            this.btnAddLanguage.Text = "Додати";
            this.btnAddLanguage.Click += new System.EventHandler(this.btnAddLanguage_Click);
            // 
            // btnAddStudent
            // 
            this.btnAddStudent.BackColor = System.Drawing.Color.ForestGreen;
            this.btnAddStudent.BorderRadius = 20;
            this.btnAddStudent.Location = new System.Drawing.Point(25, 280);
            this.btnAddStudent.Size = new System.Drawing.Size(250, 40);
            this.btnAddStudent.Text = "Додати студента";
            this.btnAddStudent.Click += new System.EventHandler(this.btnAddStudent_Click);
            // 
            // btnShowResults
            // 
            this.btnShowResults.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnShowResults.BorderRadius = 20;
            this.btnShowResults.Location = new System.Drawing.Point(25, 330);
            this.btnShowResults.Size = new System.Drawing.Size(250, 40);
            this.btnShowResults.Text = "Переглянути аналіз";
            this.btnShowResults.Click += new System.EventHandler(this.btnShowResults_Click);
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.BackColor = System.Drawing.Color.Orange;
            this.btnImportExcel.BorderRadius = 20;
            this.btnImportExcel.Location = new System.Drawing.Point(25, 380);
            this.btnImportExcel.Size = new System.Drawing.Size(250, 40);
            this.btnImportExcel.Text = "Імпортувати з Excel";
            this.btnImportExcel.Click += new System.EventHandler(this.btnImportExcel_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(310, 450);
            this.Controls.Add(this.btnImportExcel);
            this.Controls.Add(this.btnShowResults);
            this.Controls.Add(this.btnAddStudent);
            this.Controls.Add(this.btnAddLanguage);
            this.Controls.Add(this.txtNewLanguage);
            this.Controls.Add(this.checkedListBoxLanguages);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label1);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Аналіз знань";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckedListBox checkedListBoxLanguages;
        private System.Windows.Forms.TextBox txtNewLanguage;
        private AdditionalClasses.RoundedButton btnAddLanguage;
        private AdditionalClasses.RoundedButton btnAddStudent;
        private AdditionalClasses.RoundedButton btnShowResults;
        private AdditionalClasses.RoundedButton btnImportExcel;
    }
}