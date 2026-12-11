using MechanicShop.Persistence;

namespace MechanicShop.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseInitializer.EnsureDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to the MySQL database. Check that MySQL is running and that the connection data in DatabaseSettings.cs is correct.\n\nDetails: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
