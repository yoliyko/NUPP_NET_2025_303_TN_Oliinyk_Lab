namespace Company.Common
{
    public static class EmployeeExtensions
    {
        // Метод розширення
        public static string GetCompanyEmail(this Employee employee)
        {
            string sanitizedFirstName = employee.FirstName.ToLower().Replace(" ", "");
            string sanitizedLastName = employee.LastName.ToLower().Replace(" ", "");
            return $"{sanitizedFirstName}.{sanitizedLastName}@mycompany.com";
        }
    }
}