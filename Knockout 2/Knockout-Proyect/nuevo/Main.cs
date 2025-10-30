using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_knockout
{
    public partial class Main : Form
    {
       
        public Main()
        {
            InitializeComponent();
        }

        private void addUserControl (UserControl userControl)
        {
            
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Ranking form = new Ranking();
            form.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Quiz quiz = new Quiz();
            quiz.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Information form = new Information();
            form.Show();
            this.Hide();
        }

        private void button3_MouseEnter(object sender, EventArgs e)
        {
            button3.Cursor = Cursors.Hand;
            button2.Cursor = Cursors.Hand;
            button1.Cursor = Cursors.Hand;
        }
    }
}
