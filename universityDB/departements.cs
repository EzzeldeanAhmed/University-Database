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
    public partial class departements : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;
        public departements()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("Select * from departements", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void departements_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.departements' table. You can move, or remove it, as needed.
            this.departementsTableAdapter.Fill(this.universityDataSet.departements);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommandBuilder(Da);
            Da.Update(Dt);
            MessageBox.Show("Passed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
