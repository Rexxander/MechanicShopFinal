namespace MechanicShop.WinForms
{
    partial class CustomersForm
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
            grpCustomer = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            cmbSearchField = new ComboBox();
            btnSearch = new Button();
            btnShowAll = new Button();
            dgvCustomers = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
            grpCustomer.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Text = "Customers";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            // 
            // grpCustomer
            // 
            grpCustomer.Controls.Add(lblName);
            grpCustomer.Controls.Add(txtName);
            grpCustomer.Controls.Add(lblPhone);
            grpCustomer.Controls.Add(txtPhone);
            grpCustomer.Controls.Add(lblEmail);
            grpCustomer.Controls.Add(txtEmail);
            grpCustomer.Location = new Point(20, 60);
            grpCustomer.Name = "grpCustomer";
            grpCustomer.Size = new Size(300, 230);
            grpCustomer.Text = "Customer Information";
            // 
            // lblName
            // 
            lblName.Location = new Point(15, 30);
            lblName.Name = "lblName";
            lblName.AutoSize = true;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(15, 50);
            txtName.Name = "txtName";
            txtName.Size = new Size(270, 23);
            // 
            // lblPhone
            // 
            lblPhone.Location = new Point(15, 85);
            lblPhone.Name = "lblPhone";
            lblPhone.AutoSize = true;
            lblPhone.Text = "Phone";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(15, 105);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(270, 23);
            // 
            // lblEmail
            // 
            lblEmail.Location = new Point(15, 140);
            lblEmail.Name = "lblEmail";
            lblEmail.AutoSize = true;
            lblEmail.Text = "Email (optional)";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(15, 160);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(270, 23);
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(20, 305);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 35);
            btnAdd.Font = new Font("Segoe UI", 10F);
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(180, 305);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(140, 35);
            btnUpdate.Font = new Font("Segoe UI", 10F);
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(20, 350);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 35);
            btnDelete.Font = new Font("Segoe UI", 10F);
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(180, 350);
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
            txtSearch.Size = new Size(250, 23);
            // 
            // cmbSearchField
            // 
            cmbSearchField.Items.AddRange(new object[] { "All fields", "Name", "Phone", "Email" });
            cmbSearchField.Location = new Point(600, 82);
            cmbSearchField.Name = "cmbSearchField";
            cmbSearchField.Size = new Size(120, 23);
            cmbSearchField.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchField.FormattingEnabled = true;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(730, 80);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(815, 80);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(85, 27);
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvCustomers
            // 
            dgvCustomers.Location = new Point(340, 120);
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.Size = new Size(560, 395);
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomers.BackgroundColor = SystemColors.Window;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.ReadOnly = true;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.CellClick += dgvCustomers_CellClick;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(340, 525);
            lblTotal.Name = "lblTotal";
            lblTotal.AutoSize = true;
            lblTotal.Text = "Total: 0";
            // 
            // CustomersForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 570);
            Controls.Add(lblTotal);
            Controls.Add(dgvCustomers);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearch);
            Controls.Add(cmbSearchField);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(grpCustomer);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "CustomersForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customers";
            Load += CustomersForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
            grpCustomer.ResumeLayout(false);
            grpCustomer.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpCustomer;
        private Label lblName;
        private TextBox txtName;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private ComboBox cmbSearchField;
        private Button btnSearch;
        private Button btnShowAll;
        private DataGridView dgvCustomers;
        private Label lblTotal;
    }
}
