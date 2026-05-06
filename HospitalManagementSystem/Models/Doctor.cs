using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    // OOP: Encapsulation
    public class Doctor
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Doctor ka naam zaroori hai")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Specialization { get; set; } = "General Physician";

        public string Phone { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Qualification { get; set; } = string.Empty;

        public bool IsAvailable { get; set; } = true;

        // OOP: Method
        public string GetDisplayName() => $"Dr. {Name} ({Specialization})";
    }
}
