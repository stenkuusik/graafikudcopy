namespace Graafikud.Api.Models
{
    public class EmployeeRole
    {
        public int EmployeeId { get; set; }
        public Employee? Employee { get; set; }
        public int RoleId { get; set; }
        public JobRole? Role { get; set; }
    }
}