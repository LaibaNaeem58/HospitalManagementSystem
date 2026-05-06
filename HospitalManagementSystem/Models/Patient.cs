using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    // OOP: Encapsulation - data properties with validation
    public class Patient
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient ka naam zaroori hai")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Range(0, 150)]
        public int Age { get; set; }

        public string Gender { get; set; } = "Male";

        [Required(ErrorMessage = "Disease/Condition zaroori hai")]
        public string Disease { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public DateTime AdmissionDate { get; set; } = DateTime.Now;

        // OOP: Method inside class
        public string GetSummary() => $"{Name} | Age: {Age} | {Disease}";
    }
}
