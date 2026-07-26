using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task06.DAL;
using Task06.Models;

namespace Task06.UI
{
    public partial class FrmLogin : Form
    {
        FrmMain frmMain;

        public FrmLogin(FrmMain frm)
        {
            InitializeComponent();
            this.frmMain = frm;
        }

        //Global Declar
        UserDAL dal = new UserDAL();

        //Login Button
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;

            User u = dal.Login(username, password);

            if (u != null)
            {
                MessageBox.Show("Login Success!","Login",MessageBoxButtons.OK,MessageBoxIcon.Information);
                frmMain.EnableMenu(true);
                frmMain.Text = "Welcome User : " + u.FullName;
                this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password","Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Enter on UserName
        private void txtUserName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                btnLogin_Click(sender, e);
            }
        }

        //Enter on Password
        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin_Click(sender, e);
            }
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
