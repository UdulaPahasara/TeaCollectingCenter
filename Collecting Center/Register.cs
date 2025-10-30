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
    public partial class Register : Form
    {
        public Register()
        {
            InitializeComponent();
        }
        public SqlConnection con;
        public SqlCommand cmd;

        string Un;
        string pd;

        private void button1_Click(object sender, EventArgs e)
        {if (textBox1.Text.Length==0)
            {
                MessageBox.Show("User Name Can Not Blank", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        else if(textBox2.Text.Length==0)
            {
                MessageBox.Show("Password Can Not Blank", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        else if(textBox3.Text.Length==0)
            {
                MessageBox.Show("Conferm Password  Can Not Blank", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        else
            {

                Un = textBox1.Text;
                pd = textBox2.Text;

                if (string.Equals(textBox2.Text, textBox3.Text))
                {
                    con.Open();
                    cmd = new SqlCommand("insert into login values (@UN,@pwd)", con);
                    cmd.Parameters.AddWithValue("UN", Un);
                    cmd.Parameters.AddWithValue("pwd", pd);

                    cmd.ExecuteNonQuery();
                    con.Close();
             
                    MessageBox.Show("Registetion Successfuly", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBox1.Text = "";
                    textBox3.Text = "";
                    textBox2.Text = "";
                }
                else
                {
                    MessageBox.Show("Password doesn't match  !", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Text = "";
                    textBox2.Text = "";
                }

            }








        }

        private void Register_Load(object sender, EventArgs e)
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                textBox2.UseSystemPasswordChar = true;
            }
            else
            {
                textBox2.UseSystemPasswordChar = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
