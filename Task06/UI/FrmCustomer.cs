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
    public partial class FrmCustomer : Form
    {
        public FrmCustomer()
        {
            InitializeComponent();
        }
        //Create Object CustomerDAL
        CustomerDAL dal = new CustomerDAL();

        //Method LoadData
        private void LoadData()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = dal.GetCustomers();
        }

        //Form_Load
        private void FrmCustomer_Load(object sender, EventArgs e)
        {
            LoadData();
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        //Add Button
        private void btnAdd_Click(object sender, EventArgs e)
        {
            Customer c = new Customer()
            {
                Name = txtName.Text,
                Phone = txtPhone.Text
            };

            dal.AddCustomer(c);
            LoadData();
        }

        //Update Button
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Customer c = new Customer()
            {
                CustomerID = int.Parse(txtId.Text),
                Name = txtName.Text,
                Phone = txtPhone.Text
            };

            dal.UpdateCustomer(c);
            LoadData();
        }

        //Delete Button
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(txtId.Text);
            if(MessageBox.Show("Sure?","Confirm",MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dal.DeleteCustomer(id);
                LoadData();
            }
        }

        //Find Button
        private void btnFind_Click(object sender, EventArgs e)
        {
            Customer customer = dal.GetByID(int.Parse(txtId.Text));
            if(customer == null)
            {
                MessageBox.Show("Not Found","Result",MessageBoxButtons.OK,MessageBoxIcon.Error);
                txtName.Clear();
                txtPhone.Clear();
                return;
            } 
            txtName.Text = customer.Name;
            txtPhone.Text = customer.Phone;
        }
    }
}
