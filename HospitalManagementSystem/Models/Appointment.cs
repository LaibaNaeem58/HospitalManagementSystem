using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient naam zaroori hai")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Doctor naam zaroori hai")]
        public string DoctorName { get; set; } = string.Empty;

        public DateTime Date { get; set; } = DateTime.Now;

        public string Reason { get; set; } = string.Empty;

        public string Status { get; set; } = "Scheduled";
    }
}
