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
    public partial class Teaching : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        public Teaching()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("Select * from Teaching", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }

        private void Teaching_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'universityDataSet.Teaching' table. You can move, or remove it, as needed.
            this.teachingTableAdapter.Fill(this.universityDataSet.Teaching);

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
