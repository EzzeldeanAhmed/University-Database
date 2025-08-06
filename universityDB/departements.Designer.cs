namespace universityDB
{
    partial class departements
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.departementidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.universityidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.headofdepartementDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.departementsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.universityDataSet = new universityDB.universityDataSet();
            this.departementsTableAdapter = new universityDB.universityDataSetTableAdapters.departementsTableAdapter();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.departementsBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.universityDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.departementidDataGridViewTextBoxColumn,
            this.universityidDataGridViewTextBoxColumn,
            this.dnameDataGridViewTextBoxColumn,
            this.headofdepartementDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.departementsBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(23, 28);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(737, 260);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // departementidDataGridViewTextBoxColumn
            // 
            this.departementidDataGridViewTextBoxColumn.DataPropertyName = "departement_id";
            this.departementidDataGridViewTextBoxColumn.HeaderText = "departement_id";
            this.departementidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.departementidDataGridViewTextBoxColumn.Name = "departementidDataGridViewTextBoxColumn";
            this.departementidDataGridViewTextBoxColumn.Width = 125;
            // 
            // universityidDataGridViewTextBoxColumn
            // 
            this.universityidDataGridViewTextBoxColumn.DataPropertyName = "university_id";
            this.universityidDataGridViewTextBoxColumn.HeaderText = "university_id";
            this.universityidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.universityidDataGridViewTextBoxColumn.Name = "universityidDataGridViewTextBoxColumn";
            this.universityidDataGridViewTextBoxColumn.Width = 125;
            // 
            // dnameDataGridViewTextBoxColumn
            // 
            this.dnameDataGridViewTextBoxColumn.DataPropertyName = "Dname";
            this.dnameDataGridViewTextBoxColumn.HeaderText = "Dname";
            this.dnameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dnameDataGridViewTextBoxColumn.Name = "dnameDataGridViewTextBoxColumn";
            this.dnameDataGridViewTextBoxColumn.Width = 125;
            // 
            // headofdepartementDataGridViewTextBoxColumn
            // 
            this.headofdepartementDataGridViewTextBoxColumn.DataPropertyName = "head_of_departement";
            this.headofdepartementDataGridViewTextBoxColumn.HeaderText = "head_of_departement";
            this.headofdepartementDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.headofdepartementDataGridViewTextBoxColumn.Name = "headofdepartementDataGridViewTextBoxColumn";
            this.headofdepartementDataGridViewTextBoxColumn.Width = 125;
            // 
            // departementsBindingSource
            // 
            this.departementsBindingSource.DataMember = "departements";
            this.departementsBindingSource.DataSource = this.universityDataSet;
            // 
            // universityDataSet
            // 
            this.universityDataSet.DataSetName = "universityDataSet";
            this.universityDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // departementsTableAdapter
            // 
            this.departementsTableAdapter.ClearBeforeFill = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.button2.Location = new System.Drawing.Point(339, 342);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(114, 41);
            this.button2.TabIndex = 2;
            this.button2.Text = "Confirm";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // departements
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.dataGridView1);
            this.ForeColor = System.Drawing.SystemColors.WindowText;
            this.Name = "departements";
            this.Text = "departements";
            this.Load += new System.EventHandler(this.departements_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.departementsBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.universityDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private universityDataSet universityDataSet;
        private System.Windows.Forms.BindingSource departementsBindingSource;
        private universityDataSetTableAdapters.departementsTableAdapter departementsTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn departementidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn universityidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn headofdepartementDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button button2;
    }
}