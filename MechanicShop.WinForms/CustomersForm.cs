using MechanicShop.Services;
using MechanicShop.Services.Models;

namespace MechanicShop.WinForms
{
    public partial class CustomersForm : Form
    {
        private readonly CustomerService customerService;
        private int selectedCustomerId = 0;

        public CustomersForm()
        {
            InitializeComponent();
            customerService = new CustomerService();
        }

        private void CustomersForm_Load(object sender, EventArgs e)
        {
            cmbSearchField.SelectedIndex = 0;
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            try
            {
                ShowCustomers(customerService.GetAll());
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError(ex);
            }
        }

        private void ShowCustomers(List<CustomerModel> customers)
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = customers;
            lblTotal.Text = $"Total: {customers.Count}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                customerService.Add(txtName.Text, txtPhone.Text, txtEmail.Text);
                MessageHelper.ShowSuccess("Customer added successfully.");
                ClearInputs();
                LoadCustomers();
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
            if (selectedCustomerId == 0)
            {
                MessageHelper.ShowWarning("Select a customer from the list first.");
                return;
            }

            try
            {
                customerService.Update(selectedCustomerId, txtName.Text, txtPhone.Text, txtEmail.Text);
                MessageHelper.ShowSuccess("Customer updated successfully.");
                ClearInputs();
                LoadCustomers();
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
            if (selectedCustomerId == 0)
            {
                MessageHelper.ShowWarning("Select a customer from the list first.");
                return;
            }

            if (!MessageHelper.Confirm($"Are you sure you want to delete {txtName.Text}?"))
            {
                return;
            }

            try
            {
                customerService.Delete(selectedCustomerId);
                MessageHelper.ShowSuccess("Customer deleted successfully.");
                ClearInputs();
                LoadCustomers();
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
                LoadCustomers();
                return;
            }

            try
            {
                List<CustomerModel> results = cmbSearchField.SelectedIndex == 0
                    ? customerService.Search(txtSearch.Text.Trim())
                    : customerService.Search(txtSearch.Text.Trim(), cmbSearchField.Text);

                ShowCustomers(results);

                if (results.Count == 0)
                {
                    MessageHelper.ShowWarning("No customers found.");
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
            LoadCustomers();
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            var customer = dgvCustomers.Rows[e.RowIndex].DataBoundItem as CustomerModel;
            if (customer != null)
            {
                selectedCustomerId = customer.Id;
                txtName.Text = customer.Name;
                txtPhone.Text = customer.Phone;
                txtEmail.Text = customer.Email;
            }
        }

        private void ClearInputs()
        {
            selectedCustomerId = 0;
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            dgvCustomers.ClearSelection();
        }
    }
}
