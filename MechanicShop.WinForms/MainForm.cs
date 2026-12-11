namespace MechanicShop.WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            using (var form = new CustomersForm())
            {
                form.ShowDialog();
            }
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            using (var form = new VehiclesForm())
            {
                form.ShowDialog();
            }
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            using (var form = new AppointmentsForm())
            {
                form.ShowDialog();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!MessageHelper.Confirm("Are you sure you want to exit?"))
            {
                e.Cancel = true;
            }
        }
    }
}
