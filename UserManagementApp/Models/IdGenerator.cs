namespace UserManagementApp.Models
{
    public static class IdGenerator
    {
        // Nota bene: returns a new unique text value.
        public static string getUniqIdValue() => Guid.NewGuid().ToString("N");
    }
}