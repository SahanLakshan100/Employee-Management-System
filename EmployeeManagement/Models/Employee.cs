namespace EmployeeManagement.Models
{
    public class Employee: User
    {
        public int Id { get; set; }

        public string Username { get; set; }

        public string Name { get; set; }

        public string Address { get; set; }

        public string PN { get; set; }

        public int Mobile { get; set; }

        public string NIC { get; set; }

        public string EmployeeGrade { get; set; }

    }
}
