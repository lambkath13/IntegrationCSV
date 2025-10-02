namespace IntegrationApp.Models
{
    public class Employee
    {
        public int Id { get; set; }
        
        // note: Payroll number (unique ID in external system)
        public string PayrollNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;  
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }  // note: Format dd/MM/yyyy in CSV           
        public string Telephone { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Address2 { get; set; } = string.Empty;
        public string Postcode { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty; // note: Unique Index in DB      
        public DateTime StartDate { get; set; }   // note: Format dd/MM/yyyy in CSV
        

    }
}