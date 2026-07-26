using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Task06.DAL;
using Task06.Models;

namespace Task06.UI
{
    public partial class FrmUser : Form
    {
        private UserDAL userDAL = new UserDAL();
        public FrmUser()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Please enter Full Name and User Name.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User u = new User()
            {
                FullName = txtFullName.Text.Trim(),
                UserName = txtUserName.Text.Trim(),
                Password = txtPassword.Text
            };

            if (userDAL.Create(u))
            {
                MessageBox.Show("User added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Failed to add user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FrmUser_Load(object sender, EventArgs e)
        {
            LoadUserData();
        }
        // ---------------------------------------------------------
        // HELPER METHODS
        // ---------------------------------------------------------
        private void LoadUserData()
        {
            List<User> list = userDAL.GetAll();
            dataGridView1.DataSource = list; // Uses dataGridView1
        }
        private void ClearInputs()
        {
            txtUserID.Clear();
            txtFullName.Clear();
            txtUserName.Clear();
            txtPassword.Clear();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUserID.Text, out int id))
            {
                MessageBox.Show("Please enter a valid numeric User ID.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User u = userDAL.FindById(id);

            if (u != null)
            {
                txtFullName.Text = u.FullName;
                txtUserName.Text = u.UserName;
                txtPassword.Text = u.Password; // Populates password text box
            }
            else
            {
                MessageBox.Show("User not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUserID.Text, out int id))
            {
                MessageBox.Show("Select a user to update or enter a valid User ID.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User u = new User()
            {
                UserId = id,
                FullName = txtFullName.Text.Trim(),
                UserName = txtUserName.Text.Trim()
            };

            if (userDAL.Update(u))
            {
                MessageBox.Show("User updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadUserData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Update failed. User ID might not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtUserID.Text, out int id))
            {
                MessageBox.Show("Please enter or select a User ID to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this user?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (userDAL.Delete(id))
                {
                    MessageBox.Show("User deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUserData();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Delete failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtUserID.Text = row.Cells["UserId"].Value?.ToString();
                txtFullName.Text = row.Cells["FullName"].Value?.ToString();
                txtUserName.Text = row.Cells["UserName"].Value?.ToString();
                txtPassword.Text = row.Cells["Password"]?.Value?.ToString(); // Reads password column from grid row
            }
        }
       
        }
    }

