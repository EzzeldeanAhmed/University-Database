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
    public partial class specific_teacher : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=EZZELDEAN;Initial Catalog=university;Integrated Security=True");
        SqlDataAdapter Da;
        DataTable Dt = new DataTable();
        SqlCommandBuilder cmd;

        public specific_teacher()
        {
            InitializeComponent();
            Da = new SqlDataAdapter("SELECT dbo.Teachers.Teacher_id, dbo.Teachers.Teacher_name, dbo.departements.departement_id, dbo.courses.course_id\r\nFROM     dbo.Teachers INNER JOIN\r\n                  dbo.departements ON dbo.Teachers.departement_id = dbo.departements.departement_id INNER JOIN\r\n                  dbo.courses ON dbo.departements.departement_id = dbo.courses.departement_id\r\nWHERE  (dbo.Teachers.departement_id = 'en88') AND (dbo.Teachers.Teacher_id = '14') AND (dbo.courses.course_id = '14')", con);
            Da.Fill(Dt);
            dataGridView1.DataSource = Dt;
        }
    }
}
