namespace MechanicShop.WinForms
{
    partial class MainForm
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
            lblSubtitle = new Label();
            btnCustomers = new Button();
            btnVehicles = new Button();
            btnAppointments = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(60, 30);
            lblTitle.Name = "lblTitle";
            lblTitle.AutoSize = true;
            lblTitle.Text = "Mechanic Shop";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            // 
            // lblSubtitle
            // 
            lblSubtitle.Location = new Point(62, 70);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.AutoSize = true;
            lblSubtitle.Text = "Appointment Control for customers and vehicles";
            lblSubtitle.Font = new Font("Segoe UI", 9.75F);
            // 
            // btnCustomers
            // 
            btnCustomers.Location = new Point(100, 120);
            btnCustomers.Name = "btnCustomers";
            btnCustomers.Size = new Size(260, 45);
            btnCustomers.Font = new Font("Segoe UI", 10F);
            btnCustomers.Text = "Customers";
            btnCustomers.UseVisualStyleBackColor = true;
            btnCustomers.Click += btnCustomers_Click;
            // 
            // btnVehicles
            // 
            btnVehicles.Location = new Point(100, 180);
            btnVehicles.Name = "btnVehicles";
            btnVehicles.Size = new Size(260, 45);
            btnVehicles.Font = new Font("Segoe UI", 10F);
            btnVehicles.Text = "Vehicles";
            btnVehicles.UseVisualStyleBackColor = true;
            btnVehicles.Click += btnVehicles_Click;
            // 
            // btnAppointments
            // 
            btnAppointments.Location = new Point(100, 240);
            btnAppointments.Name = "btnAppointments";
            btnAppointments.Size = new Size(260, 45);
            btnAppointments.Font = new Font("Segoe UI", 10F);
            btnAppointments.Text = "Appointments";
            btnAppointments.UseVisualStyleBackColor = true;
            btnAppointments.Click += btnAppointments_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(100, 320);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(260, 45);
            btnExit.Font = new Font("Segoe UI", 10F);
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 420);
            Controls.Add(btnExit);
            Controls.Add(btnAppointments);
            Controls.Add(btnVehicles);
            Controls.Add(btnCustomers);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mechanic Shop Appointment Control";
            FormClosing += MainForm_FormClosing;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblSubtitle;
        private Button btnCustomers;
        private Button btnVehicles;
        private Button btnAppointments;
        private Button btnExit;
    }
}
