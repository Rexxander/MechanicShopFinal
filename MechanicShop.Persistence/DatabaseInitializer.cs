namespace MechanicShop.Persistence
{
    public static class DatabaseInitializer
    {
        public static void EnsureDatabase()
        {
            using (var context = new DataContext())
            {
                context.Database.EnsureCreated();
            }
        }
    }
}
