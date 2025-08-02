using Microsoft.AspNetCore.Mvc;

namespace PRELIM_LAB2.Models
{
    public class Customer
    {
        public string FirstName { get; set; }   // First name
        public string LastName { get; set; }    // Last name
        public string MiddleName { get; set; }  // Middle name
        public string Title { get; set; }       // Mr, Ms., etc.
        public string Email { get; set; }       // Email address

        // Read-only FullName property
        public string FullName
        {
            get { return $"{FirstName} {LastName}"; }
        }
    }

}
