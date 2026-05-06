using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class DoctorController : Controller
    {
        private readonly AppDbContext _context;

        public DoctorController(AppDbContext context)
        {
            _context = context;
        }

        // READ - GET /Doctor
        public IActionResult Index()
        {
            var doctors = _context.Doctors
                            .OrderByDescending(d => d.Id)
                            .ToList();
            return View(doctors);
        }

        // CREATE - GET /Doctor/Create
        public IActionResult Create()
        {
            return View(new Doctor());
        }

        // CREATE - POST /Doctor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Specialization,Phone,Email,Qualification,IsAvailable")] Doctor doctor)
        {
            if (string.IsNullOrWhiteSpace(doctor.Name))
            {
                ModelState.AddModelError("Name", "Doctor ka naam zaroori hai");
                return View(doctor);
            }

            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            TempData["Success"] = $"Dr. {doctor.Name} successfully add ho gaye!";
            return RedirectToAction(nameof(Index));
        }

        // DELETE CONFIRM PAGE - GET /Doctor/Delete/5
        public IActionResult Delete(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor == null)
            {
                TempData["Error"] = "Doctor nahi mila!";
                return RedirectToAction(nameof(Index));
            }
            return View(doctor);
        }

        // DELETE - POST /Doctor/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctor = _context.Doctors.Find(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
                TempData["Success"] = $"Dr. {doctor.Name} delete ho gaye!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
