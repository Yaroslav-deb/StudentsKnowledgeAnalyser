namespace StudentsKnowledgeAnalyser.Forms
{
    partial class ResultsForm
    {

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
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.btnExportExcel = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.btnBack = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            this.btnUpdateExcel = new StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                    | System.Windows.Forms.AnchorStyles.Left)
                    | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResults.Location = new System.Drawing.Point(12, 12);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.Size = new System.Drawing.Size(560, 310);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Gray;
            this.btnBack.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnBack.Location = new System.Drawing.Point(80, 340);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(180, 45);
            this.btnBack.Text = "← Назад";
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.SeaGreen;
            this.btnExportExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnExportExcel.Location = new System.Drawing.Point(320, 340);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(180, 45);
            this.btnExportExcel.Text = "Зберегти в Excel";
            this.btnExportExcel.Click += new System.EventHandler(this.btnExportExcel_Click);
            // 
            // ResultsForm
            // 
            this.ClientSize = new System.Drawing.Size(584, 400);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnExportExcel);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.btnUpdateExcel);
            this.Name = "ResultsForm";
            this.Text = "Результати";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ResultsForm_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            //
            //btnupdate
            //
            this.btnUpdateExcel.BackColor = System.Drawing.Color.DimGray;
            this.btnUpdateExcel.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnUpdateExcel.Location = new System.Drawing.Point(320, 340);
            this.btnUpdateExcel.Name = "btnUpdateExcel";
            this.btnUpdateExcel.Size = new System.Drawing.Size(180, 45);
            this.btnUpdateExcel.Text = "Оновити файл";
            this.btnUpdateExcel.Enabled = false;
            this.btnUpdateExcel.Click += new System.EventHandler(this.btnUpdateExcel_Click);

        }

        private StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton btnBack;
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvResults;
        private StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton btnExportExcel;
        private StudentsKnowledgeAnalyser.AdditionalClasses.RoundedButton btnUpdateExcel;
    }
}