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
    public partial class Delete : Form
    {
        public Delete()
        {
            InitializeComponent();
        }
        SqlConnection con;
        SqlCommand cmd;
        public SqlDataAdapter ad;
        public DataSet ds = new DataSet();

        int cno;
        private void button1_Click(object sender, EventArgs e)
        {
            cno = Convert.ToInt32(textBox1.Text);
            con.Open();
            cmd = new SqlCommand("delete from CollectingTeaLeaf where CustomerNo=@no", con);
            cmd.Parameters.AddWithValue("no", cno);
            cmd.ExecuteNonQuery();
          
            MessageBox.Show("Delete Successfull", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            con.Close();
            button2_Click(null, e);


        }

        private void Delete_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
            refreshReg();
         

        }

        private void button2_Click(object sender, EventArgs e)
        {
          textBox1.Text = "";
        }

    

           

        

       
        public void refreshReg()
        {

            string query = "select*from CollectingTeaLeaf";
            SqlDataAdapter ad = new SqlDataAdapter(query, con);
            DataSet ds = new System.Data.DataSet();
            ad.Fill(ds, "CollectingTeaLeaf");

            dataGridView1.DataSource = ds.Tables[0];

        }

        private void button3_Click(object sender, EventArgs e)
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
