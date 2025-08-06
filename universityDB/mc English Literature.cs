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
    public partial class mc_English_Literature : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;

        public mc_English_Literature()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("SELECT dbo.courses.Cname, dbo.students.sname, dbo.students.student_id, dbo.departements.departement_id, dbo.courses.course_id\r\nFROM   dbo.courses INNER JOIN\r\n       dbo.departements ON dbo.courses.departement_id = dbo.departements.departement_id INNER JOIN\r\n       dbo.students ON dbo.departements.departement_id = dbo.students.departement_id\r\nWHERE  (dbo.courses.departement_id = 'mc32') AND(dbo.courses.course_id = '12')", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }
    }
}
