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

namespace Task06.UI
{
    public partial class Payment : Form
    {
        public Payment()
        {
            InitializeComponent();
        }
        private PaymentDAL paymentDAL = new PaymentDAL();

        private void Payment_Load(object sender, EventArgs e)
        {
            dtpPaymentDate.Format = DateTimePickerFormat.Custom;
            dtpPaymentDate.CustomFormat = "yyyy-MM-dd HH:mm:ss";

            LoadPaymentData();
        }
        private void LoadPaymentData()
        {
            List<Task06.Models.Payment> list = paymentDAL.GetAll();
            dataGridView1.DataSource = list;
        }
        private void ClearInputs()
        {
            txtPaymentId.Clear();
            txtBookingId.Clear();
            txtAmount.Clear();
            dtpPaymentDate.Value = DateTime.Now;
            if (cmbPaymentMethod.Items.Count > 0)
            {
                cmbPaymentMethod.SelectedIndex = -1;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtBookingId.Text, out int bookingId))
            {
                MessageBox.Show("Please enter a valid numeric Booking ID.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid numeric Amount.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbPaymentMethod.SelectedItem == null && string.IsNullOrWhiteSpace(cmbPaymentMethod.Text))
            {
                MessageBox.Show("Please select or enter a Payment Method.", "Validation Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Explicitly use Task06.Models.Payment to avoid name conflict with Form class
            Task06.Models.Payment p = new Task06.Models.Payment()
            {
                BookingID = bookingId,
                Amount = amount,
                PaymentDate = dtpPaymentDate.Value,
                PaymentMethod = cmbPaymentMethod.Text.Trim()
            };

            if (paymentDAL.Create(p))
            {
                MessageBox.Show("Payment recorded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPaymentData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Failed to save payment. Ensure Booking ID exists in database.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPaymentId.Text, out int id))
            {
                MessageBox.Show("Please enter a valid numeric Payment ID to search.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Task06.Models.Payment p = paymentDAL.FindById(id);

            if (p != null)
            {
                txtBookingId.Text = p.BookingID.ToString();
                txtAmount.Text = p.Amount.ToString("0.00");
                dtpPaymentDate.Value = p.PaymentDate;
                cmbPaymentMethod.Text = p.PaymentMethod;
            }
            else
            {
                MessageBox.Show("Payment record not found.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPaymentId.Text, out int paymentId))
            {
                MessageBox.Show("Please select or enter a valid Payment ID to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtBookingId.Text, out int bookingId) || !decimal.TryParse(txtAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter valid Booking ID and Amount values.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Task06.Models.Payment p = new Task06.Models.Payment()
            {
                PaymentID = paymentId,
                BookingID = bookingId,
                Amount = amount,
                PaymentDate = dtpPaymentDate.Value,
                PaymentMethod = cmbPaymentMethod.Text.Trim()
            };

            if (paymentDAL.Update(p))
            {
                MessageBox.Show("Payment record updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadPaymentData();
                ClearInputs();
            }
            else
            {
                MessageBox.Show("Update failed. Payment ID might not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPaymentId.Text, out int paymentId))
            {
                MessageBox.Show("Please enter or select a Payment ID to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this payment record?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (paymentDAL.Delete(paymentId))
                {
                    MessageBox.Show("Payment record deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadPaymentData();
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

                txtPaymentId.Text = row.Cells["PaymentID"].Value?.ToString();
                txtBookingId.Text = row.Cells["BookingID"].Value?.ToString();
                txtAmount.Text = row.Cells["Amount"].Value?.ToString();

                if (row.Cells["PaymentDate"].Value != null && DateTime.TryParse(row.Cells["PaymentDate"].Value.ToString(), out DateTime pDate))
                {
                    dtpPaymentDate.Value = pDate;
                }

                cmbPaymentMethod.Text = row.Cells["PaymentMethod"].Value?.ToString();
            }
        }
    }
}
