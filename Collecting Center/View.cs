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


namespace Collecting_Center
{
    public partial class View : Form
    {
        public View()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlDataAdapter ad;
        public DataSet ds = new DataSet();
        

        private void View_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ad = new SqlDataAdapter("select*from CollectingTeaLeaf",con);
            ad.Fill(ds, "CollectingTeaLeaf");
            con.Close();
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "CollectingTeaLeaf";
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            menu m1 = new menu();
            m1.Show();
            this.Close();
        }
    }
}
