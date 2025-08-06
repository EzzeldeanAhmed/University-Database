using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace universityDB
{
    public partial class RepbyTeacher : Form
    {
        public RepbyTeacher()
        {
            InitializeComponent();
        }

        private void RepbyTeacher_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.Rep_Teachers' table. You can move, or remove it, as needed.


        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.rep_TeachersTableAdapter.Fill(this.universityDataSet.Rep_Teachers);

            this.reportViewer1.RefreshReport();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void reportViewer1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
