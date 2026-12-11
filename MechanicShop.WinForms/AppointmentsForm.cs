using MechanicShop.Services;
using MechanicShop.Services.Models;

namespace MechanicShop.WinForms
{
    public partial class AppointmentsForm : Form
    {
        private readonly AppointmentService appointmentService;
        private readonly CustomerService customerService;
        private readonly VehicleService vehicleService;
        private int selectedAppointmentId = 0;

        public AppointmentsForm()
        {
            InitializeComponent();
            appointmentService = new AppointmentService();
            customerService = new CustomerService();
            vehicleService = new VehicleService();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            try
            {
                cmbVehicle.DisplayMember = "Plate";
                cmbVehicle.ValueMember = "Id";
                cmbCustomer.DisplayMember = "Name";
                cmbCustomer.ValueMember = "Id";
                cmbCustomer.DataSource = customerService.GetAll();
                cmbCustomer.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }

            ResetDateAndTime();
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            try
            {
                ShowAppointments(appointmentService.GetAll());
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void ShowAppointments(List<AppointmentModel> appointments)
        {
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appointments;

            if (dgvAppointments.Columns.Contains("CustomerId"))
            {
                dgvAppointments.Columns["CustomerId"].Visible = false;
                dgvAppointments.Columns["VehicleId"].Visible = false;
                dgvAppointments.Columns["Date"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }

            lblTotal.Text = $"Total: {appointments.Count}";
        }

        private void cmbCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            var customer = cmbCustomer.SelectedItem as CustomerModel;
            if (customer == null)
            {
                cmbVehicle.DataSource = null;
                return;
            }

            try
            {
                cmbVehicle.DataSource = vehicleService.GetByCustomer(customer.Id);
                cmbVehicle.DisplayMember = "Plate";
                cmbVehicle.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private DateTime GetSelectedDate()
        {
            return dtpDate.Value.Date + dtpTime.Value.TimeOfDay;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            var customer = cmbCustomer.SelectedItem as CustomerModel;
            var vehicle = cmbVehicle.SelectedItem as VehicleModel;

            if (customer == null || vehicle == null)
            {
                MessageHelper.ShowWarning("Select a customer and one of their vehicles.");
                return;
            }

            try
            {
                appointmentService.Create(customer.Id, vehicle.Id, GetSelectedDate(), cmbService.Text);
                MessageHelper.ShowSuccess("Appointment created successfully.");
                ClearInputs();
                LoadAppointments();
            }
            catch (ArgumentException ex)
            {
                MessageHelper.ShowWarning(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageHelper.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void btnChangeSchedule_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageHelper.ShowWarning("Select an appointment from the list first.");
                return;
            }

            try
            {
                appointmentService.ChangeSchedule(selectedAppointmentId, GetSelectedDate());
                MessageHelper.ShowSuccess("The schedule was changed successfully.");
                ClearInputs();
                LoadAppointments();
            }
            catch (ArgumentException ex)
            {
                MessageHelper.ShowWarning(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageHelper.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void btnCancelAppointment_Click(object sender, EventArgs e)
        {
            if (selectedAppointmentId == 0)
            {
                MessageHelper.ShowWarning("Select an appointment from the list first.");
                return;
            }

            if (!MessageHelper.Confirm("Are you sure you want to cancel this appointment?"))
            {
                return;
            }

            try
            {
                appointmentService.Cancel(selectedAppointmentId);
                MessageHelper.ShowSuccess("Appointment cancelled successfully.");
                ClearInputs();
                LoadAppointments();
            }
            catch (InvalidOperationException ex)
            {
                MessageHelper.ShowWarning(ex.Message);
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text.Trim() == string.Empty)
            {
                LoadAppointments();
                return;
            }

            try
            {
                List<AppointmentModel> results = appointmentService.Search(txtSearch.Text.Trim());
                ShowAppointments(results);

                if (results.Count == 0)
                {
                    MessageHelper.ShowWarning("No appointments found.");
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void btnSearchDate_Click(object sender, EventArgs e)
        {
            try
            {
                List<AppointmentModel> results = appointmentService.Search(dtpSearchDate.Value);
                ShowAppointments(results);

                if (results.Count == 0)
                {
                    MessageHelper.ShowWarning("There are no appointments on that date.");
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadAppointments();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var appointment = dgvAppointments.Rows[e.RowIndex].DataBoundItem as AppointmentModel;
            if (appointment != null)
            {
                selectedAppointmentId = appointment.Id;
                cmbCustomer.SelectedValue = appointment.CustomerId;
                cmbVehicle.SelectedValue = appointment.VehicleId;
                dtpDate.Value = appointment.Date.Date;
                dtpTime.Value = appointment.Date;
                cmbService.Text = appointment.Service;
            }
        }

        private void ResetDateAndTime()
        {
            dtpDate.Value = DateTime.Today.AddDays(1);
            dtpTime.Value = DateTime.Today.AddHours(9);
        }

        private void ClearInputs()
        {
            selectedAppointmentId = 0;
            cmbCustomer.SelectedIndex = -1;
            cmbService.Text = string.Empty;
            ResetDateAndTime();
            dgvAppointments.ClearSelection();
        }
    }
}
