namespace MechanicShop.WinForms
{
    partial class AppointmentsForm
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
            grpAppointment = new GroupBox();
            lblCustomer = new Label();
            cmbCustomer = new ComboBox();
            lblVehicle = new Label();
            cmbVehicle = new ComboBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblTime = new Label();
            dtpTime = new DateTimePicker();
            lblService = new Label();
            cmbService = new ComboBox();
            lblHours = new Label();
            btnCreate = new Button();
            btnChangeSchedule = new Button();
            btnCancelAppointment = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lblSearchDate = new Label();
            dtpSearchDate = new DateTimePicker();
            btnSearchDate = new Button();
            btnShowAll = new Button();
            dgvAppointments = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).BeginInit();
            grpAppointment.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Text = "Appointments";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            // 
            // grpAppointment
            // 
            grpAppointment.Controls.Add(lblCustomer);
            grpAppointment.Controls.Add(cmbCustomer);
            grpAppointment.Controls.Add(lblVehicle);
            grpAppointment.Controls.Add(cmbVehicle);
            grpAppointment.Controls.Add(lblDate);
            grpAppointment.Controls.Add(dtpDate);
            grpAppointment.Controls.Add(lblTime);
            grpAppointment.Controls.Add(dtpTime);
            grpAppointment.Controls.Add(lblService);
            grpAppointment.Controls.Add(cmbService);
            grpAppointment.Controls.Add(lblHours);
            grpAppointment.Location = new Point(20, 60);
            grpAppointment.Name = "grpAppointment";
            grpAppointment.Size = new Size(320, 330);
            grpAppointment.Text = "Appointment Information";
            // 
            // lblCustomer
            // 
            lblCustomer.Location = new Point(15, 30);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.AutoSize = true;
            lblCustomer.Text = "Customer";
            // 
            // cmbCustomer
            // 
            cmbCustomer.Location = new Point(15, 50);
            cmbCustomer.Name = "cmbCustomer";
            cmbCustomer.Size = new Size(290, 23);
            cmbCustomer.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCustomer.FormattingEnabled = true;
            cmbCustomer.SelectedIndexChanged += cmbCustomer_SelectedIndexChanged;
            // 
            // lblVehicle
            // 
            lblVehicle.Location = new Point(15, 85);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.AutoSize = true;
            lblVehicle.Text = "Vehicle";
            // 
            // cmbVehicle
            // 
            cmbVehicle.Location = new Point(15, 105);
            cmbVehicle.Name = "cmbVehicle";
            cmbVehicle.Size = new Size(290, 23);
            cmbVehicle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVehicle.FormattingEnabled = true;
            // 
            // lblDate
            // 
            lblDate.Location = new Point(15, 140);
            lblDate.Name = "lblDate";
            lblDate.AutoSize = true;
            lblDate.Text = "Date";
            // 
            // dtpDate
            // 
            dtpDate.Location = new Point(15, 160);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(140, 23);
            dtpDate.Format = DateTimePickerFormat.Short;
            // 
            // lblTime
            // 
            lblTime.Location = new Point(165, 140);
            lblTime.Name = "lblTime";
            lblTime.AutoSize = true;
            lblTime.Text = "Time";
            // 
            // dtpTime
            // 
            dtpTime.Location = new Point(165, 160);
            dtpTime.Name = "dtpTime";
            dtpTime.Size = new Size(140, 23);
            dtpTime.CustomFormat = "HH:mm";
            dtpTime.Format = DateTimePickerFormat.Custom;
            dtpTime.ShowUpDown = true;
            // 
            // lblService
            // 
            lblService.Location = new Point(15, 195);
            lblService.Name = "lblService";
            lblService.AutoSize = true;
            lblService.Text = "Service";
            // 
            // cmbService
            // 
            cmbService.Items.AddRange(new object[] { "Oil change", "Brake check", "Tire rotation", "Engine diagnosis", "General maintenance" });
            cmbService.Location = new Point(15, 215);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(290, 23);
            cmbService.FormattingEnabled = true;
            // 
            // lblHours
            // 
            lblHours.Location = new Point(15, 255);
            lblHours.Name = "lblHours";
            lblHours.AutoSize = true;
            lblHours.Text = "Shop hours: 8:00 to 18:00";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(20, 405);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(155, 35);
            btnCreate.Font = new Font("Segoe UI", 10F);
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnChangeSchedule
            // 
            btnChangeSchedule.Location = new Point(185, 405);
            btnChangeSchedule.Name = "btnChangeSchedule";
            btnChangeSchedule.Size = new Size(155, 35);
            btnChangeSchedule.Font = new Font("Segoe UI", 10F);
            btnChangeSchedule.Text = "Change Schedule";
            btnChangeSchedule.UseVisualStyleBackColor = true;
            btnChangeSchedule.Click += btnChangeSchedule_Click;
            // 
            // btnCancelAppointment
            // 
            btnCancelAppointment.Location = new Point(20, 450);
            btnCancelAppointment.Name = "btnCancelAppointment";
            btnCancelAppointment.Size = new Size(155, 35);
            btnCancelAppointment.Font = new Font("Segoe UI", 10F);
            btnCancelAppointment.Text = "Cancel Appointment";
            btnCancelAppointment.UseVisualStyleBackColor = true;
            btnCancelAppointment.Click += btnCancelAppointment_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(185, 450);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(155, 35);
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(360, 62);
            lblSearch.Name = "lblSearch";
            lblSearch.AutoSize = true;
            lblSearch.Text = "Search by customer, plate or service";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(360, 82);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(230, 23);
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(600, 80);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lblSearchDate
            // 
            lblSearchDate.Location = new Point(690, 62);
            lblSearchDate.Name = "lblSearchDate";
            lblSearchDate.AutoSize = true;
            lblSearchDate.Text = "Search by date";
            // 
            // dtpSearchDate
            // 
            dtpSearchDate.Location = new Point(690, 82);
            dtpSearchDate.Name = "dtpSearchDate";
            dtpSearchDate.Size = new Size(110, 23);
            dtpSearchDate.Format = DateTimePickerFormat.Short;
            // 
            // btnSearchDate
            // 
            btnSearchDate.Location = new Point(810, 80);
            btnSearchDate.Name = "btnSearchDate";
            btnSearchDate.Size = new Size(75, 27);
            btnSearchDate.Text = "Search";
            btnSearchDate.UseVisualStyleBackColor = true;
            btnSearchDate.Click += btnSearchDate_Click;
            // 
            // btnShowAll
            // 
            btnShowAll.Location = new Point(895, 80);
            btnShowAll.Name = "btnShowAll";
            btnShowAll.Size = new Size(85, 27);
            btnShowAll.Text = "Show All";
            btnShowAll.UseVisualStyleBackColor = true;
            btnShowAll.Click += btnShowAll_Click;
            // 
            // dgvAppointments
            // 
            dgvAppointments.Location = new Point(360, 120);
            dgvAppointments.Name = "dgvAppointments";
            dgvAppointments.Size = new Size(620, 465);
            dgvAppointments.AllowUserToAddRows = false;
            dgvAppointments.AllowUserToDeleteRows = false;
            dgvAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAppointments.BackgroundColor = SystemColors.Window;
            dgvAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAppointments.MultiSelect = false;
            dgvAppointments.ReadOnly = true;
            dgvAppointments.RowHeadersVisible = false;
            dgvAppointments.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAppointments.CellClick += dgvAppointments_CellClick;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(360, 595);
            lblTotal.Name = "lblTotal";
            lblTotal.AutoSize = true;
            lblTotal.Text = "Total: 0";
            // 
            // AppointmentsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 640);
            Controls.Add(lblTotal);
            Controls.Add(dgvAppointments);
            Controls.Add(btnShowAll);
            Controls.Add(btnSearchDate);
            Controls.Add(dtpSearchDate);
            Controls.Add(lblSearchDate);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(btnClear);
            Controls.Add(btnCancelAppointment);
            Controls.Add(btnChangeSchedule);
            Controls.Add(btnCreate);
            Controls.Add(grpAppointment);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "AppointmentsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Appointments";
            Load += AppointmentsForm_Load;
            ((System.ComponentModel.ISupportInitialize)dgvAppointments).EndInit();
            grpAppointment.ResumeLayout(false);
            grpAppointment.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private GroupBox grpAppointment;
        private Label lblCustomer;
        private ComboBox cmbCustomer;
        private Label lblVehicle;
        private ComboBox cmbVehicle;
        private Label lblDate;
        private DateTimePicker dtpDate;
        private Label lblTime;
        private DateTimePicker dtpTime;
        private Label lblService;
        private ComboBox cmbService;
        private Label lblHours;
        private Button btnCreate;
        private Button btnChangeSchedule;
        private Button btnCancelAppointment;
        private Button btnClear;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lblSearchDate;
        private DateTimePicker dtpSearchDate;
        private Button btnSearchDate;
        private Button btnShowAll;
        private DataGridView dgvAppointments;
        private Label lblTotal;
    }
}
