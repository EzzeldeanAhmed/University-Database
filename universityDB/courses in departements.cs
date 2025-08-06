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
using universityDB;

namespace universityDB
{
    public partial class courses_in_departements : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;

        public courses_in_departements()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("SELECT TOP(100) PERCENT dbo.courses.course_id, dbo.courses.Cname, dbo.departements.departement_id, dbo.departements.Dname\r\nFROM     dbo.courses INNER JOIN\r\n                  dbo.departements ON dbo.courses.departement_id = dbo.departements.departement_id\r\nORDER BY dbo.departements.Dname DESC", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }
    }
}
