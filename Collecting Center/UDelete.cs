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
    public partial class UDelete : Form
    {
        public UDelete()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        public SqlDataAdapter ad;
        public DataSet ds = new DataSet();

        string UN;
        private void button1_Click(object sender, EventArgs e)
        {
            UN = textBox1.Text;
            con.Open();
            SqlCommand cmd = new SqlCommand("delete from login where UN=@un", con);
            cmd.Parameters.AddWithValue("un", UN);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Delete Successfull", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            con.Close();


        }

        private void UDelete_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
            refreshReg();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
        }

        public void refreshReg()
        {

            string query = "select*from login";
            SqlDataAdapter ad = new SqlDataAdapter(query, con);
            DataSet ds = new System.Data.DataSet();
            ad.Fill(ds, "login");

            dataGridView1.DataSource = ds.Tables[0];

        }

        private void button2_Click(object sender, EventArgs e)
        {
            refreshReg();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            menu m1 = new menu();
            m1.Show();
            this.Close();
        }
    }
}
