using CsvHelper.Configuration;
using IntegrationApp.Models;

namespace IntegrationApp.CsvMaps
{
    public class EmployeeMap : ClassMap<Employee>
    {
        public EmployeeMap()
        {
            // note: map CSV headers to entity properties
            Map(m => m.PayrollNumber).Name("Personnel_Records.Payroll_Number");
            Map(m => m.FirstName).Name("Personnel_Records.Forenames");
            Map(m => m.LastName).Name("Personnel_Records.Surname");
            
            // nota bene: enforce date format dd/MM/yyyy
            Map(m => m.DateOfBirth)
                .Name("Personnel_Records.Date_of_Birth")
                .TypeConverterOption.Format("dd/M/yyyy") 
                .TypeConverterOption.Format("d/M/yyyy");
            
            Map(m => m.Telephone).Name("Personnel_Records.Telephone");
            Map(m => m.Mobile).Name("Personnel_Records.Mobile");
            Map(m => m.Address).Name("Personnel_Records.Address");
            Map(m => m.Address2).Name("Personnel_Records.Address_2");
            Map(m => m.Postcode).Name("Personnel_Records.Postcode");
            Map(m => m.Email).Name("Personnel_Records.EMail_Home");
            Map(m => m.StartDate).Name("Personnel_Records.Start_Date");
            
            Map(m => m.StartDate)
                .Name("Personnel_Records.Start_Date")
                .TypeConverterOption.Format("dd/M/yyyy")
                .TypeConverterOption.Format("d/M/yyyy");

            
        }
    }
}