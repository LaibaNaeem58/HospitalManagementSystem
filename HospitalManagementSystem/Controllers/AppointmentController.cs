using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly AppDbContext _context;

        public AppointmentController(AppDbContext context)
        {
            _context = context;
        }

        // READ - GET /Appointment
        public IActionResult Index()
        {
            var appointments = _context.Appointments
                                .OrderByDescending(a => a.Id)
                                .ToList();
            return View(appointments);
        }

        // CREATE - GET /Appointment/Create
        public IActionResult Create()
        {
            // Pass doctors list for dropdown
            ViewBag.Doctors = _context.Doctors
                                .Where(d => d.IsAvailable)
                                .OrderBy(d => d.Name)
                                .ToList();
            ViewBag.Patients = _context.Patients
                                .OrderBy(p => p.Name)
                                .ToList();
            return View(new Appointment());
        }

        // CREATE - POST /Appointment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("PatientName,DoctorName,Date,Reason,Status")] Appointment appointment)
        {
            ModelState.Remove("Date");

            if (string.IsNullOrWhiteSpace(appointment.PatientName))
            {
                ModelState.AddModelError("PatientName", "Patient naam zaroori hai");
            }
            if (string.IsNullOrWhiteSpace(appointment.DoctorName))
            {
                ModelState.AddModelError("DoctorName", "Doctor naam zaroori hai");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Doctors  = _context.Doctors.Where(d => d.IsAvailable).ToList();
                ViewBag.Patients = _context.Patients.OrderBy(p => p.Name).ToList();
                return View(appointment);
            }

            if (appointment.Date == default)
                appointment.Date = DateTime.Now;

            if (string.IsNullOrEmpty(appointment.Status))
                appointment.Status = "Scheduled";

            _context.Appointments.Add(appointment);
            _context.SaveChanges();

            TempData["Success"] = "Appointment successfully book ho gayi!";
            return RedirectToAction(nameof(Index));
        }

        // DELETE CONFIRM PAGE - GET /Appointment/Delete/5
        public IActionResult Delete(int id)
        {
            var appt = _context.Appointments.Find(id);
            if (appt == null)
            {
                TempData["Error"] = "Appointment nahi mili!";
                return RedirectToAction(nameof(Index));
            }
            return View(appt);
        }

        // DELETE - POST /Appointment/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var appt = _context.Appointments.Find(id);
            if (appt != null)
            {
                _context.Appointments.Remove(appt);
                _context.SaveChanges();
                TempData["Success"] = "Appointment cancel ho gayi!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
