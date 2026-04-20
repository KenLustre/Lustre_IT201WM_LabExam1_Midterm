using Lustre_IT201WM_LabExam1_Midterm.NewFolder1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lustre_IT201WM_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        private void OpenChild<T>() where T : Form, new()
        {
            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    child.Activate();
                    return;
                }
            }

            T form = new T();
            form.MdiParent = this;
            form.Show();
        }
        public MainForm()
        {
            InitializeComponent();
        }

        private void userToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Inc>();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Ordering>();
        }

        private void jeeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Inc>();
        }

        private void jeeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Ordering>();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<SimplePOS>();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void jeePOSIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<POS_Admin>();
        }

        private void jeePOSOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<OrderingPOS_Admin>();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild<User_AccountFrm>();
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }
    }
}
