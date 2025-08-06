using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using universityDB;

namespace universityDB
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void universityToolStripMenuItem_Click(object sender, EventArgs e)
        {
            university un = new university();
            un.Show();
        }

        private void departementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            departements d = new departements();
            d.Show();
        }

        private void coursesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            courses c = new courses();
            c.Show();
        }

        private void studentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            students st = new students();
            st.Show();
        }

        private void teachersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            teachers te = new teachers();
            te.Show();
        }

        private void enrollmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            enrollments en = new enrollments();
            en.Show();
        }

        private void teachingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Teaching tea = new Teaching();
            tea.Show();
        }

        private void worksinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            works_in w = new works_in();
            w.Show();
        }

        private void mainEntitiesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void mcEnglishToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mc_English_Literature EL = new mc_English_Literature();
            EL.Show();

        }

        private void queriesToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void specificTeacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            specific_teacher st = new specific_teacher();
            st.Show();
        }

        private void coursesInDepartementsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            courses_in_departements cd = new courses_in_departements();
            cd.Show();
        }
        private void dataGridView1_CellContentClick (object sender , DataGridViewCellEventArgs e)
        {

        }

        private void depnaeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private void repbyTeacherToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RepbyTeacher rep = new RepbyTeacher();
            rep.Show();
        }

        private void reportsToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Information i = new Information();
            i.Show();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
