using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Collecting_Center
{
    public partial class menu : Form
    {
        public menu()
        {
            InitializeComponent();
        }

        private void insertToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
            
              Form1 f2 = new Form1();
                f2.Show();

            this.Close();
            
        }

        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
                View v = new View();
                v.Show();
            this.Close();
            

        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Update U = new Update();
            U.Show();
            this.Close();
        }

     
        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void deleteCustermerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Delete D = new Delete();
            D.Show();
            this.Close();
        }

        private void deleteUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UDelete UD = new UDelete();
            UD.Show();
            this.Close();
        }

        
    }
}
