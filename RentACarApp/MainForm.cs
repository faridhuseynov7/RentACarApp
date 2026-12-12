using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using RentACarApp.Business;
using RentACarApp.DataAccess;
using RentACarApp.Entities;

namespace RentACarApp
{
    public partial class MainForm : Form
    {
        private readonly User _currentUser;
        private readonly RentalService _rentalService = new RentalService(
            new RentalRepository(),
            new CarRepository(),
            new CustomerRepository());

        private readonly ICarRepository _carRepo = new CarRepository();
        private readonly ICustomerRepository _customerRepo = new CustomerRepository();

        private List<Car> _cars = new List<Car>();

        public MainForm(User currentUser)
        {
            _currentUser = currentUser;
            InitializeComponent();
            StyleGrid();
        }

        private void StyleGrid()
        {
            dgvRentals.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvRentals.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgvRentals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvRentals.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);

            dgvRentals.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvRentals.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvRentals.DefaultCellStyle.BackColor = Color.White;
            dgvRentals.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvRentals.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 64, 175);
            dgvRentals.DefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
            dgvRentals.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 255);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUserBadge.Text = $"İstifadəçi: {_currentUser.FullName}  |  Rol: {_currentUser.Role}";

            // Yalnız Admin rolunda olan istifadəçilər Admin Paneli aça bilər
            if (!_currentUser.IsAdmin)
            {
                btnAdminPanel.BackColor = Color.FromArgb(100, 116, 139);
                btnAdminPanel.Text = "🔒 Admin Panel";
            }

            RefreshAll();
        }

        public void RefreshAll()
        {
            try
            {
                _cars = _carRepo.GetAll();
                cmbCar.DataSource = _cars;
                cmbCar.DisplayMember = "DisplayText";
                cmbCar.ValueMember = "CarId";

                cmbCustomer.DataSource = _customerRepo.GetAll();
                cmbCustomer.DisplayMember = "DisplayText";
                cmbCustomer.ValueMember = "CustomerId";

                var rentals = _rentalService.GetAllWithDetails();
                dgvRentals.DataSource = rentals;

                if (dgvRentals.Columns["CarId"] != null) dgvRentals.Columns["CarId"].Visible = false;
                if (dgvRentals.Columns["CustomerId"] != null) dgvRentals.Columns["CustomerId"].Visible = false;

                if (dgvRentals.Columns["RentalId"] != null) { dgvRentals.Columns["RentalId"].HeaderText = "№"; dgvRentals.Columns["RentalId"].FillWeight = 35; }
                if (dgvRentals.Columns["CarName"] != null) { dgvRentals.Columns["CarName"].HeaderText = "Avtomobil"; dgvRentals.Columns["CarName"].FillWeight = 110; }
                if (dgvRentals.Columns["PlateNumber"] != null) { dgvRentals.Columns["PlateNumber"].HeaderText = "Dövlət Nişanı"; dgvRentals.Columns["PlateNumber"].FillWeight = 85; }
                if (dgvRentals.Columns["CustomerName"] != null) { dgvRentals.Columns["CustomerName"].HeaderText = "Müştəri"; dgvRentals.Columns["CustomerName"].FillWeight = 110; }
                if (dgvRentals.Columns["RentDate"] != null)
                {
                    dgvRentals.Columns["RentDate"].HeaderText = "Verilmə Tarixi";
                    dgvRentals.Columns["RentDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dgvRentals.Columns["RentDate"].FillWeight = 95;
                }
                if (dgvRentals.Columns["Days"] != null) { dgvRentals.Columns["Days"].HeaderText = "Gün"; dgvRentals.Columns["Days"].FillWeight = 45; }
                if (dgvRentals.Columns["TotalPrice"] != null)
                {
                    dgvRentals.Columns["TotalPrice"].HeaderText = "Cəmi (AZN)";
                    dgvRentals.Columns["TotalPrice"].DefaultCellStyle.Format = "0.00";
                    dgvRentals.Columns["TotalPrice"].FillWeight = 75;
                }
                if (dgvRentals.Columns["ReturnDate"] != null)
                {
                    dgvRentals.Columns["ReturnDate"].HeaderText = "Qaytarılma";
                    dgvRentals.Columns["ReturnDate"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dgvRentals.Columns["ReturnDate"].FillWeight = 95;
                }
                if (dgvRentals.Columns["Status"] != null) { dgvRentals.Columns["Status"].HeaderText = "Status"; dgvRentals.Columns["Status"].FillWeight = 95; }

                // KPI Kartları yenilə
                lblTotalCarsValue.Text = $"{_cars.Count} avtomobil";
                lblAvailableCarsValue.Text = $"{_cars.Count(c => c.IsAvailable)} boş";
                decimal revenue = rentals.Sum(r => r.TotalPrice);
                lblTotalRevenueValue.Text = $"{revenue:0.00} AZN";

                UpdateEstimatedPrice(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Məlumatların yüklənməsi zamanı xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateEstimatedPrice(object sender, EventArgs e)
        {
            if (cmbCar.SelectedItem is Car selectedCar)
            {
                decimal total = selectedCar.DailyPrice * numDays.Value;
                lblEstimatedPrice.Text = $"Yekun məbləğ: {total:0.00} AZN";
            }
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            try
            {
                int carId = (int)(cmbCar.SelectedValue ?? 0);
                int customerId = (int)(cmbCustomer.SelectedValue ?? 0);
                int days = (int)numDays.Value;

                _rentalService.RentCar(carId, customerId, days);
                RefreshAll();
                MessageBox.Show("Avtomobil müştəriyə uğurla icarəyə verildi!", "Əməliyyat Uğurludur", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Qayda Xəbərdarlığı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvRentals.CurrentRow?.DataBoundItem is Rental selected)
                {
                    if (selected.ReturnDate != null)
                    {
                        MessageBox.Show("Bu avtomobil artıq təhvil alınıb.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    _rentalService.ReturnCar(selected.RentalId, selected.CarId);
                    RefreshAll();
                    MessageBox.Show("Avtomobil geri təhvil alındı və yenidən boş statusuna keçirildi.", "Əməliyyat Uğurludur", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Zəhmət olmasa cədvəldən aktiv icarə sətri seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (BusinessException ex)
            {
                MessageBox.Show(ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        private void btnCustomersForm_Click(object sender, EventArgs e)
        {
            using (var form = new CustomersForm())
            {
                form.ShowDialog(this);
                RefreshAll();
            }
        }

        private void btnAdminPanel_Click(object sender, EventArgs e)
        {
            if (!_currentUser.IsAdmin)
            {
                MessageBox.Show("Admin Panelə yalnız 'Admin' roluna malik istifadəçilər daxil ola bilər!", "İcazə Yoxdur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var adminForm = new AdminForm())
            {
                adminForm.ShowDialog(this);
                RefreshAll();
            }
        }

        private void dgvRentals_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvRentals.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string st = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = st.Contains("Aktiv")
                    ? Color.FromArgb(217, 119, 6)
                    : Color.FromArgb(5, 150, 105);
            }
        }
    }
}
