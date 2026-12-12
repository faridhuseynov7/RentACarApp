namespace RentACarApp
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSub;

        private System.Windows.Forms.Panel pnlFormCard;
        private System.Windows.Forms.Label lblFormHeader;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.TextBox txtBrand;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblYear;
        private System.Windows.Forms.NumericUpDown numYear;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numDailyPrice;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;

        private System.Windows.Forms.Button btnAddCar;
        private System.Windows.Forms.Button btnUpdateCar;
        private System.Windows.Forms.Button btnDeleteCar;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.Panel pnlGridCard;
        private System.Windows.Forms.Label lblGridHeader;
        private System.Windows.Forms.DataGridView dgvCars;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();

            this.pnlFormCard = new System.Windows.Forms.Panel();
            this.lblFormHeader = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.txtBrand = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblYear = new System.Windows.Forms.Label();
            this.numYear = new System.Windows.Forms.NumericUpDown();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numDailyPrice = new System.Windows.Forms.NumericUpDown();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();

            this.btnAddCar = new System.Windows.Forms.Button();
            this.btnUpdateCar = new System.Windows.Forms.Button();
            this.btnDeleteCar = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.pnlGridCard = new System.Windows.Forms.Panel();
            this.lblGridHeader = new System.Windows.Forms.Label();
            this.dgvCars = new System.Windows.Forms.DataGridView();

            this.pnlHeader.SuspendLayout();
            this.pnlFormCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyPrice)).BeginInit();
            this.pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Size = new System.Drawing.Size(960, 70);

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 14.5F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(251, 191, 36);
            this.lblTitle.Location = new System.Drawing.Point(24, 12);
            this.lblTitle.Text = "⚙ ADMIN PANEL — AVTOPARK VƏ TARİF İDARƏETMƏSİ";

            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblSub.Location = new System.Drawing.Point(25, 41);
            this.lblSub.Text = "Yeni avtomobil əlavə edin, günlük qiymətləri yeniləyin və ya avtoparkdan silin";

            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblSub);

            // pnlFormCard
            this.pnlFormCard.BackColor = System.Drawing.Color.White;
            this.pnlFormCard.Location = new System.Drawing.Point(24, 86);
            this.pnlFormCard.Size = new System.Drawing.Size(912, 165);

            this.lblFormHeader.AutoSize = true;
            this.lblFormHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblFormHeader.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblFormHeader.Location = new System.Drawing.Point(18, 12);
            this.lblFormHeader.Text = "Avtomobil Məlumatları (Redaktə etmək üçün aşağıdakı cədvəldən sətir seçin)";

            // Row 1 inputs
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblBrand.Location = new System.Drawing.Point(18, 42);
            this.lblBrand.Text = "Marka:";

            this.txtBrand.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBrand.Location = new System.Drawing.Point(18, 63);
            this.txtBrand.Size = new System.Drawing.Size(150, 26);

            this.lblModel.AutoSize = true;
            this.lblModel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblModel.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblModel.Location = new System.Drawing.Point(180, 42);
            this.lblModel.Text = "Model:";

            this.txtModel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtModel.Location = new System.Drawing.Point(180, 63);
            this.txtModel.Size = new System.Drawing.Size(160, 26);

            this.lblPlate.AutoSize = true;
            this.lblPlate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPlate.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPlate.Location = new System.Drawing.Point(352, 42);
            this.lblPlate.Text = "Dövlət Nişanı:";

            this.txtPlate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPlate.Location = new System.Drawing.Point(352, 63);
            this.txtPlate.Size = new System.Drawing.Size(130, 26);

            this.lblYear.AutoSize = true;
            this.lblYear.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblYear.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblYear.Location = new System.Drawing.Point(494, 42);
            this.lblYear.Text = "Buraxılış ili:";

            this.numYear.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numYear.Location = new System.Drawing.Point(494, 63);
            this.numYear.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            this.numYear.Minimum = new decimal(new int[] { 2000, 0, 0, 0 });
            this.numYear.Size = new System.Drawing.Size(90, 26);
            this.numYear.Value = new decimal(new int[] { 2023, 0, 0, 0 });

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblPrice.Location = new System.Drawing.Point(596, 42);
            this.lblPrice.Text = "Günlük Qiymət (AZN):";

            this.numDailyPrice.DecimalPlaces = 2;
            this.numDailyPrice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numDailyPrice.Increment = new decimal(new int[] { 5, 0, 0, 0 });
            this.numDailyPrice.Location = new System.Drawing.Point(596, 63);
            this.numDailyPrice.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
            this.numDailyPrice.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numDailyPrice.Size = new System.Drawing.Size(130, 26);
            this.numDailyPrice.Value = new decimal(new int[] { 80, 0, 0, 0 });

            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblCategory.Location = new System.Drawing.Point(738, 42);
            this.lblCategory.Text = "Kateqoriya:";

            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCategory.Location = new System.Drawing.Point(738, 63);
            this.cmbCategory.Size = new System.Drawing.Size(156, 28);

            // CRUD Buttons
            this.btnAddCar.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnAddCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddCar.FlatAppearance.BorderSize = 0;
            this.btnAddCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnAddCar.ForeColor = System.Drawing.Color.White;
            this.btnAddCar.Location = new System.Drawing.Point(18, 110);
            this.btnAddCar.Size = new System.Drawing.Size(145, 36);
            this.btnAddCar.Text = "+ Yeni Avtomobil";
            this.btnAddCar.UseVisualStyleBackColor = false;
            this.btnAddCar.Click += new System.EventHandler(this.btnAddCar_Click);

            this.btnUpdateCar.BackColor = System.Drawing.Color.FromArgb(16, 185, 129);
            this.btnUpdateCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateCar.FlatAppearance.BorderSize = 0;
            this.btnUpdateCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnUpdateCar.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCar.Location = new System.Drawing.Point(175, 110);
            this.btnUpdateCar.Size = new System.Drawing.Size(155, 36);
            this.btnUpdateCar.Text = "✓ Seçiləni Yenilə";
            this.btnUpdateCar.UseVisualStyleBackColor = false;
            this.btnUpdateCar.Click += new System.EventHandler(this.btnUpdateCar_Click);

            this.btnDeleteCar.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnDeleteCar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteCar.FlatAppearance.BorderSize = 0;
            this.btnDeleteCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCar.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDeleteCar.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCar.Location = new System.Drawing.Point(342, 110);
            this.btnDeleteCar.Size = new System.Drawing.Size(130, 36);
            this.btnDeleteCar.Text = "🗑 Sil";
            this.btnDeleteCar.UseVisualStyleBackColor = false;
            this.btnDeleteCar.Click += new System.EventHandler(this.btnDeleteCar_Click);

            this.btnClear.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnClear.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F);
            this.btnClear.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.btnClear.Location = new System.Drawing.Point(484, 110);
            this.btnClear.Size = new System.Drawing.Size(110, 36);
            this.btnClear.Text = "Təmizlə";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.pnlFormCard.Controls.Add(this.lblFormHeader);
            this.pnlFormCard.Controls.Add(this.lblBrand);
            this.pnlFormCard.Controls.Add(this.txtBrand);
            this.pnlFormCard.Controls.Add(this.lblModel);
            this.pnlFormCard.Controls.Add(this.txtModel);
            this.pnlFormCard.Controls.Add(this.lblPlate);
            this.pnlFormCard.Controls.Add(this.txtPlate);
            this.pnlFormCard.Controls.Add(this.lblYear);
            this.pnlFormCard.Controls.Add(this.numYear);
            this.pnlFormCard.Controls.Add(this.lblPrice);
            this.pnlFormCard.Controls.Add(this.numDailyPrice);
            this.pnlFormCard.Controls.Add(this.lblCategory);
            this.pnlFormCard.Controls.Add(this.cmbCategory);
            this.pnlFormCard.Controls.Add(this.btnAddCar);
            this.pnlFormCard.Controls.Add(this.btnUpdateCar);
            this.pnlFormCard.Controls.Add(this.btnDeleteCar);
            this.pnlFormCard.Controls.Add(this.btnClear);

            // pnlGridCard
            this.pnlGridCard.BackColor = System.Drawing.Color.White;
            this.pnlGridCard.Location = new System.Drawing.Point(24, 268);
            this.pnlGridCard.Size = new System.Drawing.Size(912, 315);

            this.lblGridHeader.AutoSize = true;
            this.lblGridHeader.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblGridHeader.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblGridHeader.Location = new System.Drawing.Point(18, 12);
            this.lblGridHeader.Text = "Avtopark Siyahısı";

            this.dgvCars.AllowUserToAddRows = false;
            this.dgvCars.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCars.BackgroundColor = System.Drawing.Color.White;
            this.dgvCars.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCars.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvCars.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvCars.ColumnHeadersHeight = 36;
            this.dgvCars.EnableHeadersVisualStyles = false;
            this.dgvCars.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            this.dgvCars.Location = new System.Drawing.Point(18, 42);
            this.dgvCars.MultiSelect = false;
            this.dgvCars.ReadOnly = true;
            this.dgvCars.RowHeadersVisible = false;
            this.dgvCars.RowTemplate.Height = 32;
            this.dgvCars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCars.Size = new System.Drawing.Size(876, 256);
            this.dgvCars.SelectionChanged += new System.EventHandler(this.dgvCars_SelectionChanged);
            this.dgvCars.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvCars_CellFormatting);

            this.pnlGridCard.Controls.Add(this.lblGridHeader);
            this.pnlGridCard.Controls.Add(this.dgvCars);

            // AdminForm
            this.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.ClientSize = new System.Drawing.Size(960, 605);
            this.Controls.Add(this.pnlGridCard);
            this.Controls.Add(this.pnlFormCard);
            this.Controls.Add(this.pnlHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RentACarApp — Admin Panel (Forma 4 / 4)";
            this.Load += new System.EventHandler(this.AdminForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlFormCard.ResumeLayout(false);
            this.pnlFormCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numYear)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDailyPrice)).EndInit();
            this.pnlGridCard.ResumeLayout(false);
            this.pnlGridCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.ResumeLayout(false);
        }
    }
}
