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
    public partial class works_in : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        public works_in()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("Select * from works_in", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void works_in_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.works_in' table. You can move, or remove it, as needed.
            this.works_inTableAdapter.Fill(this.universityDataSet.works_in);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
