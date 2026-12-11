using MechanicShop.Services;
using MechanicShop.Services.Models;

namespace MechanicShop.WinForms
{
    public partial class VehiclesForm : Form
    {
        private readonly VehicleService vehicleService;
        private readonly CustomerService customerService;
        private int selectedVehicleId = 0;

        public VehiclesForm()
        {
            InitializeComponent();
            vehicleService = new VehicleService();
            customerService = new CustomerService();
        }

        private void VehiclesForm_Load(object sender, EventArgs e)
        {
            cmbSearchField.SelectedIndex = 0;
            nudYear.Value = DateTime.Now.Year;

            try
            {
                cmbOwner.DisplayMember = "Name";
                cmbOwner.ValueMember = "Id";
                cmbOwner.DataSource = customerService.GetAll();
                cmbOwner.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }

            LoadVehicles();
        }

        private void LoadVehicles()
        {
            try
            {
                ShowVehicles(vehicleService.GetAll());
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void ShowVehicles(List<VehicleModel> vehicles)
        {
            dgvVehicles.DataSource = null;
            dgvVehicles.DataSource = vehicles;

            if (dgvVehicles.Columns.Contains("CustomerId"))
            {
                dgvVehicles.Columns["CustomerId"].Visible = false;
            }

            lblTotal.Text = $"Total: {vehicles.Count}";
        }

        private int GetSelectedOwnerId()
        {
            var owner = cmbOwner.SelectedItem as CustomerModel;
            return owner == null ? 0 : owner.Id;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                vehicleService.Add(txtPlate.Text, txtBrand.Text, txtModel.Text, (int)nudYear.Value, GetSelectedOwnerId());
                MessageHelper.ShowSuccess("Vehicle added successfully.");
                ClearInputs();
                LoadVehicles();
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId == 0)
            {
                MessageHelper.ShowWarning("Select a vehicle from the list first.");
                return;
            }

            try
            {
                vehicleService.Update(selectedVehicleId, txtPlate.Text, txtBrand.Text, txtModel.Text, (int)nudYear.Value, GetSelectedOwnerId());
                MessageHelper.ShowSuccess("Vehicle updated successfully.");
                ClearInputs();
                LoadVehicles();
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedVehicleId == 0)
            {
                MessageHelper.ShowWarning("Select a vehicle from the list first.");
                return;
            }

            if (!MessageHelper.Confirm($"Are you sure you want to delete the vehicle {txtPlate.Text}?"))
            {
                return;
            }

            try
            {
                vehicleService.Delete(selectedVehicleId);
                MessageHelper.ShowSuccess("Vehicle deleted successfully.");
                ClearInputs();
                LoadVehicles();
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
                LoadVehicles();
                return;
            }

            try
            {
                List<VehicleModel> results = cmbSearchField.SelectedIndex == 0
                    ? vehicleService.Search(txtSearch.Text.Trim())
                    : vehicleService.Search(txtSearch.Text.Trim(), cmbSearchField.Text);

                ShowVehicles(results);

                if (results.Count == 0)
                {
                    MessageHelper.ShowWarning("No vehicles found.");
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
            LoadVehicles();
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var vehicle = dgvVehicles.Rows[e.RowIndex].DataBoundItem as VehicleModel;
            if (vehicle != null)
            {
                selectedVehicleId = vehicle.Id;
                txtPlate.Text = vehicle.Plate;
                txtBrand.Text = vehicle.Brand;
                txtModel.Text = vehicle.Model;
                nudYear.Value = vehicle.Year;
                cmbOwner.SelectedValue = vehicle.CustomerId;
            }
        }

        private void ClearInputs()
        {
            selectedVehicleId = 0;
            txtPlate.Clear();
            txtBrand.Clear();
            txtModel.Clear();
            nudYear.Value = DateTime.Now.Year;
            cmbOwner.SelectedIndex = -1;
            dgvVehicles.ClearSelection();
        }
    }
}
