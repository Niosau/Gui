using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gui
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void idk_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            SixSeven41.Visible = false;
            imgCharacter.Visible = true;
            


        }

        private void button1_Click(object sender, EventArgs e)
        {
            imgCharacter.Visible = false;
            SixSeven41.Visible = true;
        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            
        }
    }
}
