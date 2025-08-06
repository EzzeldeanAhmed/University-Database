namespace universityDB
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mainEntitiesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.universityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.departementsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.coursesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.studentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teachersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.enrollmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.teachingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.worksinToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.queriesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mcEnglishToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.specificTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.coursesInDepartementsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.repbyTeacherToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mainEntitiesToolStripMenuItem,
            this.queriesToolStripMenuItem,
            this.reportsToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(11, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(865, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mainEntitiesToolStripMenuItem
            // 
            this.mainEntitiesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.universityToolStripMenuItem,
            this.departementsToolStripMenuItem,
            this.coursesToolStripMenuItem,
            this.studentsToolStripMenuItem,
            this.teachersToolStripMenuItem,
            this.enrollmentsToolStripMenuItem,
            this.teachingToolStripMenuItem,
            this.worksinToolStripMenuItem});
            this.mainEntitiesToolStripMenuItem.Name = "mainEntitiesToolStripMenuItem";
            this.mainEntitiesToolStripMenuItem.Size = new System.Drawing.Size(108, 24);
            this.mainEntitiesToolStripMenuItem.Text = "Main Entities";
            this.mainEntitiesToolStripMenuItem.Click += new System.EventHandler(this.mainEntitiesToolStripMenuItem_Click);
            // 
            // universityToolStripMenuItem
            // 
            this.universityToolStripMenuItem.Name = "universityToolStripMenuItem";
            this.universityToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.universityToolStripMenuItem.Text = "university";
            this.universityToolStripMenuItem.Click += new System.EventHandler(this.universityToolStripMenuItem_Click);
            // 
            // departementsToolStripMenuItem
            // 
            this.departementsToolStripMenuItem.Name = "departementsToolStripMenuItem";
            this.departementsToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.departementsToolStripMenuItem.Text = "departements";
            this.departementsToolStripMenuItem.Click += new System.EventHandler(this.departementsToolStripMenuItem_Click);
            // 
            // coursesToolStripMenuItem
            // 
            this.coursesToolStripMenuItem.Name = "coursesToolStripMenuItem";
            this.coursesToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.coursesToolStripMenuItem.Text = "courses";
            this.coursesToolStripMenuItem.Click += new System.EventHandler(this.coursesToolStripMenuItem_Click);
            // 
            // studentsToolStripMenuItem
            // 
            this.studentsToolStripMenuItem.Name = "studentsToolStripMenuItem";
            this.studentsToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.studentsToolStripMenuItem.Text = "students";
            this.studentsToolStripMenuItem.Click += new System.EventHandler(this.studentsToolStripMenuItem_Click);
            // 
            // teachersToolStripMenuItem
            // 
            this.teachersToolStripMenuItem.Name = "teachersToolStripMenuItem";
            this.teachersToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.teachersToolStripMenuItem.Text = "teachers";
            this.teachersToolStripMenuItem.Click += new System.EventHandler(this.teachersToolStripMenuItem_Click);
            // 
            // enrollmentsToolStripMenuItem
            // 
            this.enrollmentsToolStripMenuItem.Name = "enrollmentsToolStripMenuItem";
            this.enrollmentsToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.enrollmentsToolStripMenuItem.Text = "enrollments";
            this.enrollmentsToolStripMenuItem.Click += new System.EventHandler(this.enrollmentsToolStripMenuItem_Click);
            // 
            // teachingToolStripMenuItem
            // 
            this.teachingToolStripMenuItem.Name = "teachingToolStripMenuItem";
            this.teachingToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.teachingToolStripMenuItem.Text = "Teaching";
            this.teachingToolStripMenuItem.Click += new System.EventHandler(this.teachingToolStripMenuItem_Click);
            // 
            // worksinToolStripMenuItem
            // 
            this.worksinToolStripMenuItem.Name = "worksinToolStripMenuItem";
            this.worksinToolStripMenuItem.Size = new System.Drawing.Size(184, 26);
            this.worksinToolStripMenuItem.Text = "works_in";
            this.worksinToolStripMenuItem.Click += new System.EventHandler(this.worksinToolStripMenuItem_Click);
            // 
            // queriesToolStripMenuItem
            // 
            this.queriesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mcEnglishToolStripMenuItem,
            this.specificTeacherToolStripMenuItem,
            this.coursesInDepartementsToolStripMenuItem});
            this.queriesToolStripMenuItem.Name = "queriesToolStripMenuItem";
            this.queriesToolStripMenuItem.Size = new System.Drawing.Size(73, 24);
            this.queriesToolStripMenuItem.Text = "Queries";
            this.queriesToolStripMenuItem.Click += new System.EventHandler(this.queriesToolStripMenuItem_Click);
            // 
            // mcEnglishToolStripMenuItem
            // 
            this.mcEnglishToolStripMenuItem.Name = "mcEnglishToolStripMenuItem";
            this.mcEnglishToolStripMenuItem.Size = new System.Drawing.Size(253, 26);
            this.mcEnglishToolStripMenuItem.Text = "mc English Literature";
            this.mcEnglishToolStripMenuItem.Click += new System.EventHandler(this.mcEnglishToolStripMenuItem_Click);
            // 
            // specificTeacherToolStripMenuItem
            // 
            this.specificTeacherToolStripMenuItem.Name = "specificTeacherToolStripMenuItem";
            this.specificTeacherToolStripMenuItem.Size = new System.Drawing.Size(253, 26);
            this.specificTeacherToolStripMenuItem.Text = "specific teacher";
            this.specificTeacherToolStripMenuItem.Click += new System.EventHandler(this.specificTeacherToolStripMenuItem_Click);
            // 
            // coursesInDepartementsToolStripMenuItem
            // 
            this.coursesInDepartementsToolStripMenuItem.Name = "coursesInDepartementsToolStripMenuItem";
            this.coursesInDepartementsToolStripMenuItem.Size = new System.Drawing.Size(253, 26);
            this.coursesInDepartementsToolStripMenuItem.Text = "courses in departements";
            this.coursesInDepartementsToolStripMenuItem.Click += new System.EventHandler(this.coursesInDepartementsToolStripMenuItem_Click);
            // 
            // reportsToolStripMenuItem
            // 
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.repbyTeacherToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.reportsToolStripMenuItem.Text = "Reports";
            this.reportsToolStripMenuItem.Click += new System.EventHandler(this.reportsToolStripMenuItem_Click);
            // 
            // repbyTeacherToolStripMenuItem
            // 
            this.repbyTeacherToolStripMenuItem.Name = "repbyTeacherToolStripMenuItem";
            this.repbyTeacherToolStripMenuItem.Size = new System.Drawing.Size(185, 26);
            this.repbyTeacherToolStripMenuItem.Text = "RepbyTeacher";
            this.repbyTeacherToolStripMenuItem.Click += new System.EventHandler(this.repbyTeacherToolStripMenuItem_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(792, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(10, 10);
            this.dataGridView1.TabIndex = 1;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 10.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.button1.Location = new System.Drawing.Point(356, 315);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(460, 42);
            this.button1.TabIndex = 2;
            this.button1.Text = "For more information about MTI university click here\r\n";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.HighlightText;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label1.Location = new System.Drawing.Point(298, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(540, 125);
            this.label1.TabIndex = 3;
            this.label1.Text = resources.GetString("label1.Text");
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.SystemColors.HighlightText;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(31, 231);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(695, 50);
            this.label2.TabIndex = 4;
            this.label2.Text = "The university is still pursuing its target to become a corner stone in the\r\ndeve" +
    "lopment and prosperity of our country, Egypt.";
            // 
            // button2
            // 
            this.button2.BackgroundImage = global::universityDB.Properties.Resources.mti;
            this.button2.Location = new System.Drawing.Point(15, 50);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(277, 158);
            this.button2.TabIndex = 5;
            this.button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Info;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(865, 412);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "Form1";
            this.Text = "MTI University";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mainEntitiesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem queriesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem universityToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem departementsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem coursesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem studentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem teachersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem enrollmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem teachingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem worksinToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mcEnglishToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem specificTeacherToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem coursesInDepartementsToolStripMenuItem;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ToolStripMenuItem repbyTeacherToolStripMenuItem;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button2;
    }
}

