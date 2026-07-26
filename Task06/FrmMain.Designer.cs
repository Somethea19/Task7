namespace Task06
{
    partial class FrmMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.MenuSystem = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuLogin = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripSeparator();
            this.SubMenuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuData = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuCustomer = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuRoom = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuTransaction = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuBooking = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuPayment = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuSetting = new System.Windows.Forms.ToolStripMenuItem();
            this.SubMenuUser = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuReport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.MenuSystem,
            this.MenuData,
            this.MenuTransaction,
            this.MenuSetting,
            this.MenuReport});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1133, 36);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // MenuSystem
            // 
            this.MenuSystem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SubMenuLogin,
            this.SubMenuLogout,
            this.toolStripMenuItem1,
            this.SubMenuExit});
            this.MenuSystem.Name = "MenuSystem";
            this.MenuSystem.Size = new System.Drawing.Size(88, 32);
            this.MenuSystem.Text = "System";
            // 
            // SubMenuLogin
            // 
            this.SubMenuLogin.Image = global::Task06.Properties.Resources.Login1;
            this.SubMenuLogin.Name = "SubMenuLogin";
            this.SubMenuLogin.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D1)));
            this.SubMenuLogin.Size = new System.Drawing.Size(229, 32);
            this.SubMenuLogin.Text = "Login";
            this.SubMenuLogin.Click += new System.EventHandler(this.SubMenuLogin_Click);
            // 
            // SubMenuLogout
            // 
            this.SubMenuLogout.Image = global::Task06.Properties.Resources.Logout;
            this.SubMenuLogout.Name = "SubMenuLogout";
            this.SubMenuLogout.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D2)));
            this.SubMenuLogout.Size = new System.Drawing.Size(229, 32);
            this.SubMenuLogout.Text = "Logout";
            this.SubMenuLogout.Click += new System.EventHandler(this.SubMenuLogout_Click);
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(226, 6);
            // 
            // SubMenuExit
            // 
            this.SubMenuExit.Image = global::Task06.Properties.Resources.Exit;
            this.SubMenuExit.Name = "SubMenuExit";
            this.SubMenuExit.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.SubMenuExit.Size = new System.Drawing.Size(229, 32);
            this.SubMenuExit.Text = "Exit";
            this.SubMenuExit.Click += new System.EventHandler(this.SubMenuExit_Click);
            // 
            // MenuData
            // 
            this.MenuData.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SubMenuCustomer,
            this.SubMenuRoom});
            this.MenuData.Name = "MenuData";
            this.MenuData.Size = new System.Drawing.Size(67, 32);
            this.MenuData.Text = "Data";
            // 
            // SubMenuCustomer
            // 
            this.SubMenuCustomer.Image = global::Task06.Properties.Resources.customer;
            this.SubMenuCustomer.Name = "SubMenuCustomer";
            this.SubMenuCustomer.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.SubMenuCustomer.Size = new System.Drawing.Size(252, 32);
            this.SubMenuCustomer.Text = "Customer";
            this.SubMenuCustomer.Click += new System.EventHandler(this.SubMenuCustomer_Click);
            // 
            // SubMenuRoom
            // 
            this.SubMenuRoom.Image = global::Task06.Properties.Resources.room;
            this.SubMenuRoom.Name = "SubMenuRoom";
            this.SubMenuRoom.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.B)));
            this.SubMenuRoom.Size = new System.Drawing.Size(252, 32);
            this.SubMenuRoom.Text = "Room";
            this.SubMenuRoom.Click += new System.EventHandler(this.SubMenuRoom_Click);
            // 
            // MenuTransaction
            // 
            this.MenuTransaction.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SubMenuBooking,
            this.SubMenuPayment});
            this.MenuTransaction.Name = "MenuTransaction";
            this.MenuTransaction.Size = new System.Drawing.Size(124, 32);
            this.MenuTransaction.Text = "Transaction";
            // 
            // SubMenuBooking
            // 
            this.SubMenuBooking.Image = global::Task06.Properties.Resources.Booking;
            this.SubMenuBooking.Name = "SubMenuBooking";
            this.SubMenuBooking.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.SubMenuBooking.Size = new System.Drawing.Size(242, 32);
            this.SubMenuBooking.Text = "Booking";
            this.SubMenuBooking.Click += new System.EventHandler(this.bookingToolStripMenuItem_Click);
            // 
            // SubMenuPayment
            // 
            this.SubMenuPayment.Image = global::Task06.Properties.Resources.Payment;
            this.SubMenuPayment.Name = "SubMenuPayment";
            this.SubMenuPayment.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.SubMenuPayment.Size = new System.Drawing.Size(242, 32);
            this.SubMenuPayment.Text = "Payment";
            this.SubMenuPayment.Click += new System.EventHandler(this.SubMenuPayment_Click);
            // 
            // MenuSetting
            // 
            this.MenuSetting.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.SubMenuUser});
            this.MenuSetting.Name = "MenuSetting";
            this.MenuSetting.Size = new System.Drawing.Size(89, 32);
            this.MenuSetting.Text = "Setting";
            // 
            // SubMenuUser
            // 
            this.SubMenuUser.Image = global::Task06.Properties.Resources.User;
            this.SubMenuUser.Name = "SubMenuUser";
            this.SubMenuUser.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.SubMenuUser.Size = new System.Drawing.Size(208, 32);
            this.SubMenuUser.Text = "User";
            this.SubMenuUser.Click += new System.EventHandler(this.SubMenuUser_Click);
            // 
            // MenuReport
            // 
            this.MenuReport.Name = "MenuReport";
            this.MenuReport.Size = new System.Drawing.Size(85, 32);
            this.MenuReport.Text = "Report";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1133, 634);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmMain";
            this.Text = "Main Form";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem MenuSystem;
        private System.Windows.Forms.ToolStripMenuItem MenuData;
        private System.Windows.Forms.ToolStripMenuItem MenuTransaction;
        private System.Windows.Forms.ToolStripMenuItem SubMenuLogin;
        private System.Windows.Forms.ToolStripMenuItem SubMenuLogout;
        private System.Windows.Forms.ToolStripSeparator toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem SubMenuExit;
        private System.Windows.Forms.ToolStripMenuItem SubMenuCustomer;
        private System.Windows.Forms.ToolStripMenuItem SubMenuRoom;
        private System.Windows.Forms.ToolStripMenuItem SubMenuBooking;
        private System.Windows.Forms.ToolStripMenuItem MenuSetting;
        private System.Windows.Forms.ToolStripMenuItem SubMenuUser;
        private System.Windows.Forms.ToolStripMenuItem MenuReport;
        private System.Windows.Forms.ToolStripMenuItem SubMenuPayment;
    }
}

