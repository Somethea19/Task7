using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task06.UI;

namespace Task06
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        //Form_Load
        private void FrmMain_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
            this.WindowState = FormWindowState.Maximized;
           EnableMenu(false);
        }

        //Open Child Form
        public void OpenChild(Form child)
        {
            child.MdiParent = this;
            child.StartPosition = FormStartPosition.Manual;

            // center position
            int x = (this.ClientSize.Width - child.Width) / 2;
            int y = (this.ClientSize.Height - child.Height) / 2;

            child.Location = new Point(x, y);
            child.Show();
        }

        //Open FrmCustomer
        private void SubMenuCustomer_Click(object sender, EventArgs e)
        {
            OpenChild(new FrmCustomer());
        }

        //Open FrmRoom
        private void SubMenuRoom_Click(object sender, EventArgs e)
        {
            OpenChild(new FrmRoom());
        }

        //Open FrmBooking
        private void bookingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChild(new FrmBooking());
        }


        //Method EnableMenu()
        public void EnableMenu(bool status)
        {
            MenuData.Enabled = status;
            MenuTransaction.Enabled = status;
            MenuSetting.Enabled = status;
            MenuReport.Enabled = status;
            SubMenuCustomer.Enabled = status;
            SubMenuRoom.Enabled = status;
            SubMenuBooking.Enabled = status;
            SubMenuLogout.Enabled = status;
            SubMenuLogin.Enabled = !status;
        }

        //Open FrmLogin
        private void SubMenuLogin_Click(object sender, EventArgs e)
        {
            OpenChild(new FrmLogin(this));
        }

        //Logout
        private void SubMenuLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Logout?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Text = "No Login";
                EnableMenu(false);
            }
        }

        //Exit
        private void SubMenuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //User
        private void SubMenuUser_Click(object sender, EventArgs e)
        {
            OpenChild(new FrmUser());
        }

        private void paymentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void SubMenuPayment_Click(object sender, EventArgs e)
        {
            OpenChild(new Payment());
        }
    }
}
