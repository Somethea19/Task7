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
    public partial class FrmRoom : Form
    {
        public FrmRoom()
        {
            InitializeComponent();
        }

        RoomDAL dal = new RoomDAL();


        private void LoadData()
        {
            dataGridView1.DataSource = dal.GetRooms();
        }

        private void FrmRoom_Load(object sender, EventArgs e)
        {
            LoadData();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Room r = new Room()
            {
                RoomNumber = txtRoomNumber.Text,
                Price = double.Parse(txtPrice.Text),
                Description = txtDescription.Text
            };

            dal.AddRoom(r);
            LoadData();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            Room r = dal.GetByID(int.Parse(txtId.Text));

            if (r == null)
            {
                MessageBox.Show("Not Found");
                return;
            }

            txtRoomNumber.Text = r.RoomNumber;
            txtPrice.Text = r.Price.ToString();
            txtDescription.Text = r.Description;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Room r = new Room()
            {
                RoomID = int.Parse(txtId.Text),
                RoomNumber = txtRoomNumber.Text,
                Price = double.Parse(txtPrice.Text),
                Description = txtDescription.Text
            };

            dal.UpdateRoom(r);
            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);

            if (MessageBox.Show("Sure?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dal.DeleteRoom(id);
                LoadData();
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txtId.Text = row.Cells["RoomID"].Value.ToString();
                txtRoomNumber.Text = row.Cells["RoomNumber"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                txtDescription.Text = row.Cells["Description"].Value.ToString();
            }
        }
    }
}
