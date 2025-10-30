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
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;
        public SqlDataReader dr;
        string un;
        string pw;
        private void button1_Click(object sender, EventArgs e)
        { 
        

            con.Close();
            con.Open();
            SqlCommand cmd = new SqlCommand("select *from login where UN=@UN and pwd=@pwd", con);
            un = textBox1.Text;
            pw = textBox2.Text;
            cmd.Parameters.AddWithValue("UN", un);
            cmd.Parameters.AddWithValue("pwd", pw);
     
            dr = cmd.ExecuteReader();
          
            if (dr.HasRows==true)
            {
                while(dr.Read())
                {
                    menu f1 = new menu();
                    f1.Show();
                    this.Hide();
                }

            }
            else
            {
               
                MessageBox.Show("Invaild Login", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Text = "";
                textBox2.Text = "";
              
                dr.Close();
                con.Close();
            }
          

        }

        private void Login_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = false;
            }
            else
            {
                textBox2.UseSystemPasswordChar = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Register R = new Register();
                R.Show();
        }
    }
}
