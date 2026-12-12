namespace RentACarApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblUserBadge;
        private System.Windows.Forms.Button btnCustomersForm;
        private System.Windows.Forms.Button btnAdminPanel;

        private System.Windows.Forms.Panel cardTotalCars;
        private System.Windows.Forms.Label lblTotalCarsTitle;
        private System.Windows.Forms.Label lblTotalCarsValue;

        private System.Windows.Forms.Panel cardAvailableCars;
        private System.Windows.Forms.Label lblAvailableCarsTitle;
        private System.Windows.Forms.Label lblAvailableCarsValue;

        private System.Windows.Forms.Panel cardTotalRevenue;
        private System.Windows.Forms.Label lblTotalRevenueTitle;
        private System.Windows.Forms.Label lblTotalRevenueValue;

        private System.Windows.Forms.Panel pnlControlsCard;
        private System.Windows.Forms.Label lblSectionControl;
        private System.Windows.Forms.Label lblCar;
        private System.Windows.Forms.ComboBox cmbCar;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblEstimatedPrice;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.Button btnReturn;
        private System.Windows.Forms.Button btnRefresh;

        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.Label lblGridTitle;
        private System.Windows.Forms.DataGridView dgvRentals;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblUserBadge = new System.Windows.Forms.Label();
            this.btnCustomersForm = new System.Windows.Forms.Button();
            this.btnAdminPanel = new System.Windows.Forms.Button();

            this.cardTotalCars = new System.Windows.Forms.Panel();
            this.lblTotalCarsTitle = new System.Windows.Forms.Label();
            this.lblTotalCarsValue = new System.Windows.Forms.Label();

            this.cardAvailableCars = new System.Windows.Forms.Panel();
            this.lblAvailableCarsTitle = new System.Windows.Forms.Label();
            this.lblAvailableCarsValue = new System.Windows.Forms.Label();

            this.cardTotalRevenue = new System.Windows.Forms.Panel();
            this.lblTotalRevenueTitle = new System.Windows.Forms.Label();
            this.lblTotalRevenueValue = new System.Windows.Forms.Label();

            this.pnlControlsCard = new System.Windows.Forms.Panel();
            this.lblSectionControl = new System.Windows.Forms.Label();
            this.lblCar = new System.Windows.Forms.Label();
            this.cmbCar = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblEstimatedPrice = new System.Windows.Forms.Label();
            this.btnRent = new System.Windows.Forms.Button();
            this.btnReturn = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();

            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.lblGridTitle = new System.Windows.Forms.Label();
            this.dgvRentals = new System.Windows.Forms.DataGridView();

            this.pnlHeader.SuspendLayout();
            this.cardTotalCars.SuspendLayout();
            this.cardAvailableCars.SuspendLayout();
            this.cardTotalRevenue.SuspendLayout();
            this.pnlControlsCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(1020, 74);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(24, 14);
            this.lblTitle.Text = "RENT-A-CAR ƏMƏLİYYAT PANELİ";

            this.lblUserBadge.AutoSize = true;
            this.lblUserBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblUserBadge.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblUserBadge.Location = new System.Drawing.Point(25, 44);
            this.lblUserBadge.Text = "Aktiv sessiya: —";

            // Navigation Button 1: Müştərilər (Forma 3)
            this.btnCustomersForm.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCustomersForm.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustomersForm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnCustomersForm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomersForm.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCustomersForm.ForeColor = System.Drawing.Color.White;
            this.btnCustomersForm.Location = new System.Drawing.Point(675, 19);
            this.btnCustomersForm.Size = new System.Drawing.Size(150, 36);
            this.btnCustomersForm.Text = "👥 Müştərilər";
            this.btnCustomersForm.UseVisualStyleBackColor = false;
            this.btnCustomersForm.Click += new System.EventHandler(this.btnCustomersForm_Click);

            // Navigation Button 2: Admin Panel (Forma 4)
            this.btnAdminPanel.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnAdminPanel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAdminPanel.FlatAppearance.BorderSize = 0;
            this.btnAdminPanel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAdminPanel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAdminPanel.ForeColor = System.Drawing.Color.White;
            this.btnAdminPanel.Location = new System.Drawing.Point(836, 19);
            this.btnAdminPanel.Size = new System.Drawing.Size(160, 36);
            this.btnAdminPanel.Text = "⚙ Admin Panel";
            this.btnAdminPanel.UseVisualStyleBackColor = false;
            this.btnAdminPanel.Click += new System.EventHandler(this.btnAdminPanel_Click);

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblUserBadge);
            this.pnlHeader.Controls.Add(this.btnCustomersForm);
            this.pnlHeader.Controls.Add(this.btnAdminPanel);

            // KPI Card 1: Ümumi Avtopark
            this.cardTotalCars.BackColor = System.Drawing.Color.White;
            this.cardTotalCars.Location = new System.Drawing.Point(24, 90);
            this.cardTotalCars.Size = new System.Drawing.Size(312, 76);

            this.lblTotalCarsTitle.AutoSize = true;
            this.lblTotalCarsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalCarsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalCarsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTotalCarsTitle.Text = "ÜMUMİ AVTOPARK";

            this.lblTotalCarsValue.AutoSize = true;
            this.lblTotalCarsValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalCarsValue.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblTotalCarsValue.Location = new System.Drawing.Point(14, 34);
            this.lblTotalCarsValue.Text = "0 avtomobil";

            this.cardTotalCars.Controls.Add(this.lblTotalCarsTitle);
            this.cardTotalCars.Controls.Add(this.lblTotalCarsValue);

            // KPI Card 2: İcarəyə Hazır (Boş)
            this.cardAvailableCars.BackColor = System.Drawing.Color.White;
            this.cardAvailableCars.Location = new System.Drawing.Point(354, 90);
            this.cardAvailableCars.Size = new System.Drawing.Size(312, 76);

            this.lblAvailableCarsTitle.AutoSize = true;
            this.lblAvailableCarsTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAvailableCarsTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblAvailableCarsTitle.Location = new System.Drawing.Point(16, 12);
            this.lblAvailableCarsTitle.Text = "İCARƏYƏ HAZIR AVTOMOBİLLƏR";

            this.lblAvailableCarsValue.AutoSize = true;
            this.lblAvailableCarsValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblAvailableCarsValue.ForeColor = System.Drawing.Color.FromArgb(5, 150, 105);
            this.lblAvailableCarsValue.Location = new System.Drawing.Point(14, 34);
            this.lblAvailableCarsValue.Text = "0 boş";

            this.cardAvailableCars.Controls.Add(this.lblAvailableCarsTitle);
            this.cardAvailableCars.Controls.Add(this.lblAvailableCarsValue);

            // KPI Card 3: Ümumi Dövriyyə
            this.cardTotalRevenue.BackColor = System.Drawing.Color.White;
            this.cardTotalRevenue.Location = new System.Drawing.Point(684, 90);
            this.cardTotalRevenue.Size = new System.Drawing.Size(312, 76);

            this.lblTotalRevenueTitle.AutoSize = true;
            this.lblTotalRevenueTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenueTitle.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblTotalRevenueTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTotalRevenueTitle.Text = "ÜMUMİ İCARƏ GƏLİRİ";

            this.lblTotalRevenueValue.AutoSize = true;
            this.lblTotalRevenueValue.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTotalRevenueValue.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblTotalRevenueValue.Location = new System.Drawing.Point(14, 34);
            this.lblTotalRevenueValue.Text = "0.00 AZN";

            this.cardTotalRevenue.Controls.Add(this.lblTotalRevenueTitle);
            this.cardTotalRevenue.Controls.Add(this.lblTotalRevenueValue);

            // pnlControlsCard
            this.pnlControlsCard.BackColor = System.Drawing.Color.White;
            this.pnlControlsCard.Location = new System.Drawing.Point(24, 182);
            this.pnlControlsCard.Size = new System.Drawing.Size(972, 116);

            this.lblSectionControl.AutoSize = true;
            this.lblSectionControl.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblSectionControl.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblSectionControl.Location = new System.Drawing.Point(18, 12);
            this.lblSectionControl.Text = "Yeni İcarə Müqaviləsi";

            this.lblEstimatedPrice.AutoSize = true;
            this.lblEstimatedPrice.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstimatedPrice.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.lblEstimatedPrice.Location = new System.Drawing.Point(775, 12);
            this.lblEstimatedPrice.Text = "Məbləğ: 0 AZN";

            this.lblCar.AutoSize = true;
            this.lblCar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCar.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCar.Location = new System.Drawing.Point(18, 42);
            this.lblCar.Text = "Avtomobil:";

            this.cmbCar.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCar.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCar.Location = new System.Drawing.Point(18, 64);
            this.cmbCar.Size = new System.Drawing.Size(270, 28);
            this.cmbCar.SelectedIndexChanged += new System.EventHandler(this.UpdateEstimatedPrice);

            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCustomer.Location = new System.Drawing.Point(302, 42);
            this.lblCustomer.Text = "Müştəri:";

            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCustomer.Location = new System.Drawing.Point(302, 64);
            this.cmbCustomer.Size = new System.Drawing.Size(250, 28);

            this.lblDays.AutoSize = true;
            this.lblDays.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDays.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblDays.Location = new System.Drawing.Point(566, 42);
            this.lblDays.Text = "Gün sayı:";

            this.numDays.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDays.Location = new System.Drawing.Point(566, 64);
            this.numDays.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            this.numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.Size = new System.Drawing.Size(75, 28);
            this.numDays.Value = new decimal(new int[] { 3, 0, 0, 0 });
            this.numDays.ValueChanged += new System.EventHandler(this.UpdateEstimatedPrice);

            this.btnRent.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnRent.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRent.FlatAppearance.BorderSize = 0;
            this.btnRent.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRent.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnRent.ForeColor = System.Drawing.Color.White;
            this.btnRent.Location = new System.Drawing.Point(658, 60);
            this.btnRent.Size = new System.Drawing.Size(120, 36);
            this.btnRent.Text = "İcarəyə ver";
            this.btnRent.UseVisualStyleBackColor = false;
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);

            this.btnReturn.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnReturn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturn.FlatAppearance.BorderSize = 0;
            this.btnReturn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturn.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReturn.ForeColor = System.Drawing.Color.White;
            this.btnReturn.Location = new System.Drawing.Point(788, 60);
            this.btnReturn.Size = new System.Drawing.Size(120, 36);
            this.btnReturn.Text = "Təhvil al";
            this.btnReturn.UseVisualStyleBackColor = false;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnRefresh.Location = new System.Drawing.Point(918, 60);
            this.btnRefresh.Size = new System.Drawing.Size(36, 36);
            this.btnRefresh.Text = "↻";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);

            this.pnlControlsCard.Controls.Add(this.lblSectionControl);
            this.pnlControlsCard.Controls.Add(this.lblEstimatedPrice);
            this.pnlControlsCard.Controls.Add(this.lblCar);
            this.pnlControlsCard.Controls.Add(this.cmbCar);
            this.pnlControlsCard.Controls.Add(this.lblCustomer);
            this.pnlControlsCard.Controls.Add(this.cmbCustomer);
            this.pnlControlsCard.Controls.Add(this.lblDays);
            this.pnlControlsCard.Controls.Add(this.numDays);
            this.pnlControlsCard.Controls.Add(this.btnRent);
            this.pnlControlsCard.Controls.Add(this.btnReturn);
            this.pnlControlsCard.Controls.Add(this.btnRefresh);

            // pnlGridCard
            this.pnlGridCard.BackColor = System.Drawing.Color.White;
            this.pnlGridCard.Location = new System.Drawing.Point(24, 314);
            this.pnlGridCard.Size = new System.Drawing.Size(972, 330);

            this.lblGridTitle.AutoSize = true;
            this.lblGridTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblGridTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGridTitle.Location = new System.Drawing.Point(18, 12);
            this.lblGridTitle.Text = "İcarə Müqavilələri Tarixçəsi";

            this.dgvRentals.AllowUserToAddRows = false;
            this.dgvRentals.AllowUserToResizeRows = false;
            this.dgvRentals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRentals.BackgroundColor = System.Drawing.Color.White;
            this.dgvRentals.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRentals.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvRentals.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvRentals.ColumnHeadersHeight = 38;
            this.dgvRentals.EnableHeadersVisualStyles = false;
            this.dgvRentals.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvRentals.Location = new System.Drawing.Point(18, 42);
            this.dgvRentals.MultiSelect = false;
            this.dgvRentals.ReadOnly = true;
            this.dgvRentals.RowHeadersVisible = false;
            this.dgvRentals.RowTemplate.Height = 34;
            this.dgvRentals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRentals.Size = new System.Drawing.Size(936, 272);
            this.dgvRentals.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvRentals_CellFormatting);

            this.pnlGridCard.Controls.Add(this.lblGridTitle);
            this.pnlGridCard.Controls.Add(this.dgvRentals);

            // MainForm
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(1020, 665);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlControlsCard);
            this.Controls.Add(this.cardTotalRevenue);
            this.Controls.Add(this.cardAvailableCars);
            this.Controls.Add(this.cardTotalCars);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RentACarApp — Əsas İcarə Paneli (Forma 2 / 4)";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.cardTotalCars.ResumeLayout(false);
            this.cardTotalCars.PerformLayout();
            this.cardAvailableCars.ResumeLayout(false);
            this.cardAvailableCars.PerformLayout();
            this.cardTotalRevenue.ResumeLayout(false);
            this.cardTotalRevenue.PerformLayout();
            this.pnlControlsCard.ResumeLayout(false);
            this.pnlControlsCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
