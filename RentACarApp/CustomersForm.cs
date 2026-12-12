using System;
using System.Drawing;
using System.Windows.Forms;
using RentACarApp.DataAccess;
using RentACarApp.Entities;

namespace RentACarApp
{
    public partial class CustomersForm : Form
    {
        private readonly ICustomerRepository _customerRepo = new CustomerRepository();

        public CustomersForm()
        {
            InitializeComponent();
            StyleGrid();
        }

        private void StyleGrid()
        {
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvCustomers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 64, 175);
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            dgvCustomers.DataSource = _customerRepo.GetAll();
            if (dgvCustomers.Columns["DisplayText"] != null) dgvCustomers.Columns["DisplayText"].Visible = false;
            if (dgvCustomers.Columns["CustomerId"] != null) { dgvCustomers.Columns["CustomerId"].HeaderText = "ID"; dgvCustomers.Columns["CustomerId"].FillWeight = 35; }
            if (dgvCustomers.Columns["FullName"] != null) dgvCustomers.Columns["FullName"].HeaderText = "Ad və Soyad";
            if (dgvCustomers.Columns["Phone"] != null) dgvCustomers.Columns["Phone"].HeaderText = "Telefon";
            if (dgvCustomers.Columns["DriverLicense"] != null) dgvCustomers.Columns["DriverLicense"].HeaderText = "Sürücülük Vəsiqəsi";
        }

        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtPhone.Text) ||
                    string.IsNullOrWhiteSpace(txtLicense.Text))
                {
                    MessageBox.Show("Bütün xanaları doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _customerRepo.Add(new Customer
                {
                    FullName = txtFullName.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    DriverLicense = txtLicense.Text.Trim().ToUpper()
                });

                txtFullName.Clear();
                txtPhone.Clear();
                txtLicense.Clear();
                LoadCustomers();
                MessageBox.Show("Yeni müştəri bazaya əlavə edildi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta (vəsiqə nömrəsi təkrar ola bilməz): " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCustomers.CurrentRow?.DataBoundItem is Customer selected)
                {
                    if (MessageBox.Show($"'{selected.FullName}' adlı müştərini silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _customerRepo.Delete(selected.CustomerId);
                        LoadCustomers();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu müştərinin icarə tarixçəsi olduğu üçün silinə bilməz: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
