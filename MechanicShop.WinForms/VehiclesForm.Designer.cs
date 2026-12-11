namespace MechanicShop.WinForms
{
    partial class VehiclesForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpVehicle = new GroupBox();
            lblOwner = new Label();
            cmbOwner = new ComboBox();
            lblPlate = new Label();
            txtPlate = new TextBox();
            lblBrand = new Label();
            txtBrand = new TextBox();
            lblModel = new Label();
            txtModel = new TextBox();
            lblYear = new Label();
            nudYear = new NumericUpDown();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            cmbSearchField = new ComboBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            dgvVehicles = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)nudYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).BeginInit();
            grpVehicle.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Text = "Vehicles";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            // 
            // grpVehicle
            // 
            grpVehicle.Controls.Add(lblOwner);
            grpVehicle.Controls.Add(cmbOwner);
            grpVehicle.Controls.Add(lblPlate);
            grpVehicle.Controls.Add(txtPlate);
            grpVehicle.Controls.Add(lblBrand);
            grpVehicle.Controls.Add(txtBrand);
            grpVehicle.Controls.Add(lblModel);
            grpVehicle.Controls.Add(txtModel);
            grpVehicle.Controls.Add(lblYear);
            grpVehicle.Controls.Add(nudYear);
            grpVehicle.Location = new Point(20, 60);
            grpVehicle.Name = "grpVehicle";
            grpVehicle.Size = new Size(300, 330);
            grpVehicle.Text = "Vehicle Information";
            // 
            // lblOwner
            // 
            lblOwner.Location = new Point(15, 30);
            lblOwner.Name = "lblOwner";
            lblOwner.AutoSize = true;
            lblOwner.Text = "Owner";
            // 
            // cmbOwner
            // 
            cmbOwner.Location = new Point(15, 50);
            cmbOwner.Name = "cmbOwner";
            cmbOwner.Size = new Size(270, 23);
            cmbOwner.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbOwner.FormattingEnabled = true;
            // 
            // lblPlate
            // 
            lblPlate.Location = new Point(15, 85);
            lblPlate.Name = "lblPlate";
            lblPlate.AutoSize = true;
            lblPlate.Text = "License Plate";
            // 
            // txtPlate
            // 
            txtPlate.Location = new Point(15, 105);
            txtPlate.Name = "txtPlate";
            txtPlate.Size = new Size(270, 23);
            // 
            // lblBrand
            // 
            lblBrand.Location = new Point(15, 140);
            lblBrand.Name = "lblBrand";
            lblBrand.AutoSize = true;
            lblBrand.Text = "Brand";
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(15, 160);
            txtBrand.Name = "txtBrand";
            txtBrand.Size = new Size(270, 23);
            // 
            // lblModel
            // 
            lblModel.Location = new Point(15, 195);
            lblModel.Name = "lblModel";
            lblModel.AutoSize = true;
            lblModel.Text = "Model";
            // 
            // txtModel
            // 
            txtModel.Location = new Point(15, 215);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(270, 23);
            // 
            // lblYear
            // 
            lblYear.Location = new Point(15, 250);
            lblYear.Name = "lblYear";
            lblYear.AutoSize = true;
            lblYear.Text = "Year";
            // 
            // nudYear
            // 
            nudYear.Location = new Point(15, 270);
            nudYear.Name = "nudYear";
            nudYear.Size = new Size(120, 23);
            nudYear.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            nudYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            nudYear.Value = new decimal(new int[] { 2020, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 405);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 35);
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(180, 405);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 35);
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 450);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 35);
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(180, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(140, 35);
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(340, 62);
            lblSearch.Name = "lblSearch";
            lblSearch.AutoSize = true;
            lblSearch.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(340, 82);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(290, 23);
            // 
            // cmbSearchField
            // 
            cmbSearchField.Items.AddRange(new object[] { "All fields", "Plate", "Brand", "Owner" });
            cmbSearchField.Location = new Point(640, 82);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new Size(120, 23);
            cmbSearchField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchField.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(770, 80);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(855, 80);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(85, 27);
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvVehicles
            // 
            dgvVehicles.Location = new Point(340, 120);
            dgvVehicles.Name = "dgvVehicles";
            dgvVehicles.Size = new Size(600, 435);
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.AllowUserToDeleteRows = false;
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVehicles.BackgroundColor = SystemColors.Window;
            dgvVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvVehicles.MultiSelect = false;
            dgvVehicles.ReadOnly = true;
            dgvVehicles.RowHeadersVisible = false;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.CellClick += dgvVehicles_CellClick;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(340, 565);
            lblTotal.Name = "lblTotal";
            lblTotal.AutoSize = true;
            lblTotal.Text = "Total: 0";
            // 
            // VehiclesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(960, 610);
            Controls.Add(lblTotal);
            Controls.Add(dgvVehicles);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(cmbSearchField);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(grpVehicle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "VehiclesForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vehicles";
            Load += VehiclesForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvVehicles).EndInit();
            grpVehicle.ResumeLayout(false);
            grpVehicle.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpVehicle;
        private Label lblOwner;
        private ComboBox cmbOwner;
        private Label lblPlate;
        private TextBox txtPlate;
        private Label lblBrand;
        private TextBox txtBrand;
        private Label lblModel;
        private TextBox txtModel;
        private Label lblYear;
        private NumericUpDown nudYear;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private ComboBox cmbSearchField;
        private Button btnSearch;
        private Button btnShowAll;
        private DataGridView dgvVehicles;
        private Label lblTotal;
    }
}
