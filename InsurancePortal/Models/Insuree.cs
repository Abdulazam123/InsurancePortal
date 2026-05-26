using System.ComponentModel.DataAnnotations;

namespace InsurancePortal.Models
{
    public class Insuree
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string EmailAddress { get; set; }

        [Required]
        public string PhoneNumber { get; set; }
        public decimal Quote { get; set; }
    }
}