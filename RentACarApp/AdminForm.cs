using System;
using System.Drawing;
using System.Windows.Forms;
using RentACarApp.DataAccess;
using RentACarApp.Entities;

namespace RentACarApp
{
    public partial class AdminForm : Form
    {
        private readonly ICarRepository _carRepo = new CarRepository();
        private readonly ICategoryRepository _categoryRepo = new CategoryRepository();
        private int _selectedCarId = 0;

        public AdminForm()
        {
            InitializeComponent();
            StyleGrid();
        }

        private void StyleGrid()
        {
            dgvCars.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvCars.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(71, 85, 105);
            dgvCars.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
            dgvCars.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvCars.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            dgvCars.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 64, 175);
        }

        private void AdminForm_Load(object sender, EventArgs e)
        {
            cmbCategory.DataSource = _categoryRepo.GetAll();
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryId";

            LoadCars();
        }

        private void LoadCars()
        {
            dgvCars.DataSource = _carRepo.GetAll();

            if (dgvCars.Columns["CategoryId"] != null) dgvCars.Columns["CategoryId"].Visible = false;
            if (dgvCars.Columns["IsAvailable"] != null) dgvCars.Columns["IsAvailable"].Visible = false;
            if (dgvCars.Columns["DisplayText"] != null) dgvCars.Columns["DisplayText"].Visible = false;

            if (dgvCars.Columns["CarId"] != null) { dgvCars.Columns["CarId"].HeaderText = "ID"; dgvCars.Columns["CarId"].FillWeight = 35; }
            if (dgvCars.Columns["Brand"] != null) dgvCars.Columns["Brand"].HeaderText = "Marka";
            if (dgvCars.Columns["Model"] != null) dgvCars.Columns["Model"].HeaderText = "Model";
            if (dgvCars.Columns["PlateNumber"] != null) dgvCars.Columns["PlateNumber"].HeaderText = "Dövlət Nişanı";
            if (dgvCars.Columns["Year"] != null) { dgvCars.Columns["Year"].HeaderText = "İl"; dgvCars.Columns["Year"].FillWeight = 55; }
            if (dgvCars.Columns["DailyPrice"] != null)
            {
                dgvCars.Columns["DailyPrice"].HeaderText = "Günlük (AZN)";
                dgvCars.Columns["DailyPrice"].DefaultCellStyle.Format = "0.00";
            }
            if (dgvCars.Columns["CategoryName"] != null) dgvCars.Columns["CategoryName"].HeaderText = "Kateqoriya";
            if (dgvCars.Columns["AvailabilityText"] != null) dgvCars.Columns["AvailabilityText"].HeaderText = "Vəziyyət";
        }

        private void dgvCars_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow?.DataBoundItem is Car car)
            {
                _selectedCarId = car.CarId;
                txtBrand.Text = car.Brand;
                txtModel.Text = car.Model;
                txtPlate.Text = car.PlateNumber;
                numYear.Value = car.Year;
                numDailyPrice.Value = car.DailyPrice;
                cmbCategory.SelectedValue = car.CategoryId;
            }
        }

        private void btnAddCar_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtBrand.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtPlate.Text))
                {
                    MessageBox.Show("Marka, Model və Dövlət Nişanı boş ola bilməz!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _carRepo.Add(new Car
                {
                    Brand = txtBrand.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    PlateNumber = txtPlate.Text.Trim().ToUpper(),
                    Year = (int)numYear.Value,
                    DailyPrice = numDailyPrice.Value,
                    CategoryId = (int)(cmbCategory.SelectedValue ?? 1)
                });

                LoadCars();
                ClearFields();
                MessageBox.Show("Yeni avtomobil avtoparka əlavə edildi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta (dövlət nişanı unikal olmalıdır): " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateCar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_selectedCarId <= 0)
                {
                    MessageBox.Show("Yeniləmək üçün cədvəldən avtomobil seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _carRepo.Update(new Car
                {
                    CarId = _selectedCarId,
                    Brand = txtBrand.Text.Trim(),
                    Model = txtModel.Text.Trim(),
                    PlateNumber = txtPlate.Text.Trim().ToUpper(),
                    Year = (int)numYear.Value,
                    DailyPrice = numDailyPrice.Value,
                    CategoryId = (int)(cmbCategory.SelectedValue ?? 1)
                });

                LoadCars();
                MessageBox.Show("Avtomobil məlumatları və günlük qiymət yeniləndi.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Yeniləmə xətası: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCars.CurrentRow?.DataBoundItem is Car selected)
                {
                    if (!selected.IsAvailable)
                    {
                        MessageBox.Show("Hazırda icarədə olan avtomobili silmək olmaz!", "Qadağandır", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    if (MessageBox.Show($"'{selected.Brand} {selected.Model} ({selected.PlateNumber})' avtomobilini silmək istəyirsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        _carRepo.Delete(selected.CarId);
                        LoadCars();
                        ClearFields();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bu avtomobil üzrə keçmiş icarə qeydləri olduğu üçün silinə bilməz: " + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            _selectedCarId = 0;
            txtBrand.Clear();
            txtModel.Clear();
            txtPlate.Clear();
            numYear.Value = 2023;
            numDailyPrice.Value = 80;
        }

        private void dgvCars_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCars.Columns[e.ColumnIndex].Name == "AvailabilityText" && e.Value != null)
            {
                string val = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI Semibold", 9.5F, FontStyle.Bold);
                e.CellStyle.ForeColor = val.Contains("Boşdur")
                    ? Color.FromArgb(5, 150, 105)
                    : Color.FromArgb(217, 119, 6);
            }
        }
    }
}
