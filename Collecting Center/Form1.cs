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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }
        public SqlConnection con;
        public SqlCommand cmd;
        public SqlDataReader dr;
        public SqlDataAdapter da;

        public void GetCustomerNo()
        {
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";

            string cno;
            string query = "select CustomerNo from CollectingTeaLeaf order by CustomerNo desc";

            con.Open();
            cmd = new SqlCommand(query, con);
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int no = int.Parse(dr[0].ToString()) + 1;
                cno = no.ToString("0000");

            }
            else if (Convert.IsDBNull(dr))
            {

                cno = ("0001");
            }
            else
            {
                cno = ("0001");
            }

            con.Close();
            textBox1.Text = cno.ToString();

        }


        string cno;
        string cname;
        string cgender;
        string caddress;
        string cpno;
        int ppk;
        int lw;
        int pm;


        private void button1_Click(object sender, EventArgs e)
        {


            cno = textBox1.Text;
            cname = textBox2.Text;
            caddress = textBox6.Text;
            cpno = textBox7.Text;
            ppk = Convert.ToInt32(textBox4.Text);
            lw = Convert.ToInt32(textBox5.Text);
            pm = ppk * lw;
            textBox3.Text = pm.ToString();



        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            cgender = "Male";
            

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            cgender = "Female";

        }
        private void button3_Click(object sender, EventArgs e)
        {

            if (textBox2.Text.Length == 0)
            {
                MessageBox.Show("Name Can Not Blank", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            else if (textBox2.Text.Any(char.IsDigit))
            {
                MessageBox.Show("Name can not be have numbers", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
           else if (textBox6.Text.Length == 0)
            {
                MessageBox.Show("Address can not be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
            else if (textBox7.Text.Length == 0)
            {
                MessageBox.Show("PhoneNumber can not be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return;
            }
           else if (textBox7.Text.Length < 10)
            {

                MessageBox.Show(" Wrong PhoneNumber Please Checked The Number ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
         
           else if (textBox4.Text.Length ==0)
            {
                MessageBox.Show("Price Per Kilo can not be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (textBox5.Text.Length == 0)
            {
                MessageBox.Show("Last Weight can not be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           else if (textBox3.Text.Length==0)
            {
                MessageBox.Show("Payment can not be blank", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
            {
                con.Open();
                cmd = new SqlCommand("insert into  CollectingTeaLeaf values(@CustomerNo,@CustomerName,@CustomerGender,@CustomerAddress,@CustomerPhoneNumber,@PricePerKilo,@LastWeight,@Payment)", con);
                cmd.Parameters.AddWithValue("CustomerNo", cno);
                cmd.Parameters.AddWithValue("CustomerName", cname);
                cmd.Parameters.AddWithValue("CustomerGender", cgender);
                cmd.Parameters.AddWithValue("CustomerAddress", caddress);
                cmd.Parameters.AddWithValue("CustomerPhoneNumber", cpno);
                cmd.Parameters.AddWithValue("PricePerKilo", ppk);
                cmd.Parameters.AddWithValue("LastWeight", lw);
                cmd.Parameters.AddWithValue("Payment", pm);

                MessageBox.Show("Inserted Your Details on " + textBox1.Text, "Alert", MessageBoxButtons.OK, MessageBoxIcon.Information);
              
                cmd.ExecuteNonQuery();
                con.Close();




                GetCustomerNo();
                button2_Click(null, e);

            }




        
            

           
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            GetCustomerNo();
            con = new SqlConnection();
            con.ConnectionString = "data source=DESKTOP-FUGQNF4\\SQLEXPRESS;initial catalog=TeaLeaf;integrated security=true";
        }

        private void button2_Click(object sender, EventArgs e)
        {

            textBox2.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            textBox6.Text = "";
            textBox7.Text = "";
            textBox3.Text = "";
            

        }
        private void Numbersonly(object sender, KeyPressEventArgs e)
        {
            /*     if ((!char.IsControl(e.KeyChar) && (char.IsDigit(e.KeyChar)&&e.KeyChar!='.'))) {
                     e.Handled = true;
                 }
                 if ((e.KeyChar == '.') && ((sender as TextBox).Text).IndexOf('.') > -1) {
                     e.Handled = true;
                 }
             */
            Console.WriteLine(e.KeyChar);

          

        }

        private void textBox7_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '')
            {
                if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == ' ' || e.KeyChar == '.')
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar != '')
            {
                if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == ' ' || e.KeyChar == '.')
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void textBox5_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != '')
            {
                if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar == ' ' || e.KeyChar == '.')
                {
                    e.Handled = false;
                }
                else
                {
                    e.Handled = true;
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            menu m1 = new menu();
            m1.Show();

            this.Close();
        }
    }
        
      
    }

