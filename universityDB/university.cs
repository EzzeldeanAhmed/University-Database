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
    public partial class university : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        public university()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("Select * from university",con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void university_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.university' table. You can move, or remove it, as needed.
            this.universityTableAdapter.Fill(this.universityDataSet.university);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_2(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
