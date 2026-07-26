using System;
using System.Collections;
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
    public partial class FrmBooking : Form
    {
        public FrmBooking()
        {
            InitializeComponent();
        }
        //1-Global Declare
        BookingDAL dal = new BookingDAL();
        CustomerDAL customerDAL = new CustomerDAL();
        RoomDAL roomDAL = new RoomDAL();
        int id;

        //2-Method: LoadData
        private void LoadData()
        {
            dataGridView1.DataSource = dal.GetBookings()
                .Select(b => new
                {
                    b.BookingID,
                    CustomerName = b.Customer.Name,
                    RoomNumber = b.Room.RoomNumber,
                    b.CheckIn,
                    b.CheckOut
                }).ToList();
            dataGridView1.Columns["CheckIn"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.Columns["CheckOut"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //3-Method: LoadComboxBox
        private void LoadComboBox()
        {
            cmbCustomer.DataSource = customerDAL.GetCustomers();
            cmbCustomer.DisplayMember = "Name";        
            cmbCustomer.ValueMember = "CustomerID";
            cmbCustomer.SelectedIndex = -1;

            cmbRoom.DataSource = roomDAL.GetRooms();
            cmbRoom.DisplayMember = "RoomNumber";   
            cmbRoom.ValueMember = "RoomID";
            cmbRoom.SelectedIndex = -1;
        }

        //4-Form_Load
        private void FrmBooking_Load(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();  

            dtpCheckIn.Format = DateTimePickerFormat.Custom;
            dtpCheckIn.CustomFormat = "dd/MM/yyyy";

            dtpCheckOut.Format = DateTimePickerFormat.Custom;
            dtpCheckOut.CustomFormat = "dd/MM/yyyy";

            cmbField.Items.Clear();
            cmbField.Items.Add("--Select--");
            cmbField.Items.Add("Id");
            cmbField.Items.Add("Customer");
            cmbField.Items.Add("CheckIn");
            cmbField.SelectedIndex = 0;
        }

        //5-Button: Add
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Booking b = new Booking()
            {
                Customer = new Customer()
                {
                    CustomerID = (int)cmbCustomer.SelectedValue
                },

                Room = new Room()
                {
                    RoomID = (int)cmbRoom.SelectedValue
                },

                CheckIn = dtpCheckIn.Value,
                CheckOut = dtpCheckOut.Value
            };
            dal.AddBooking(b);
            LoadData();
        }

        //6-dataGridView: CellClick
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                // Booking ID
                id = int.Parse(row.Cells["BookingID"].Value.ToString());

                // Customer (match by Name)
                string customerName = row.Cells["CustomerName"].Value.ToString();
                cmbCustomer.Text = customerName;

                // Room (match by RoomNumber)
                string roomNumber = row.Cells["RoomNumber"].Value.ToString();
                cmbRoom.Text = roomNumber;

                // Dates
                dtpCheckIn.Value = Convert.ToDateTime(row.Cells["CheckIn"].Value);
                dtpCheckOut.Value = Convert.ToDateTime(row.Cells["CheckOut"].Value);
            }
        }

        //7-Button Update
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Booking b = new Booking()
            {
                BookingID =id,
                Customer = new Customer()
                {
                    CustomerID = Convert.ToInt32(cmbCustomer.SelectedValue)
                },
                Room = new Room()
                {
                    RoomID = Convert.ToInt32(cmbRoom.SelectedValue)
                },
                CheckIn = dtpCheckIn.Value,
                CheckOut = dtpCheckOut.Value
            };

            dal.UpdateBooking(b);
            LoadData();
        }

        //9-Button: Delete
        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Sure?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                dal.DeleteBooking(id);
                LoadData();
            }
        }

        //10-Button: Refresh
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadComboBox();
            LoadData();

        }

        //11-Button: Search
        private void btnSearch_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dal.SearchBooking(cmbField.SelectedIndex, txtSearch.Text)
                .Select(b => new
                {
                    b.BookingID,
                    CustomerName = b.Customer.Name,
                    RoomNumber = b.Room.RoomNumber,
                    b.CheckIn,
                    b.CheckOut
                }).ToList();
        }

        //12-Button: Sort
        private void btnSort_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = dal.SortBooking(cmbField.SelectedIndex)
               .Select(b => new
               {
                   b.BookingID,
                   CustomerName = b.Customer.Name,
                   RoomNumber = b.Room.RoomNumber,
                   b.CheckIn,
                   b.CheckOut
               }).ToList();
        }
    }
}
