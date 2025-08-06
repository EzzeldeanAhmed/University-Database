using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace universityDB
{
    public partial class teachers : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;
        public teachers()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("Select * from teachers", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void teachers_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.Teachers' table. You can move, or remove it, as needed.
            this.teachersTableAdapter.Fill(this.universityDataSet.Teachers);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommandBuilder(Da);
            Da.Update(Dt);
            MessageBox.Show("Passed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
