using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    // OOP: Controller class inherits from Controller base class
    public class PatientController : Controller
    {
        private readonly AppDbContext _context;

        // OOP: Constructor Injection (Dependency Injection)
        public PatientController(AppDbContext context)
        {
            _context = context;
        }

        // READ - GET /Patient
        public IActionResult Index()
        {
            var patients = _context.Patients
                            .OrderByDescending(p => p.Id)
                            .ToList();
            return View(patients);
        }

        // CREATE - GET /Patient/Create
        public IActionResult Create()
        {
            return View(new Patient());
        }

        // CREATE - POST /Patient/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Name,Age,Gender,Disease,Phone,Address")] Patient patient)
        {
            // Remove fields not in form
            ModelState.Remove("AdmissionDate");

            if (string.IsNullOrWhiteSpace(patient.Name))
            {
                ModelState.AddModelError("Name", "Patient ka naam zaroori hai");
                return View(patient);
            }

            if (string.IsNullOrWhiteSpace(patient.Disease))
            {
                ModelState.AddModelError("Disease", "Bimari likhna zaroori hai");
                return View(patient);
            }

            patient.AdmissionDate = DateTime.Now;
            _context.Patients.Add(patient);
            _context.SaveChanges();

            TempData["Success"] = $"{patient.Name} successfully add ho gaya!";
            return RedirectToAction(nameof(Index));
        }

        // DELETE CONFIRM PAGE - GET /Patient/Delete/5
        public IActionResult Delete(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
            {
                TempData["Error"] = "Patient nahi mila!";
                return RedirectToAction(nameof(Index));
            }
            return View(patient);
        }

        // DELETE - POST /Patient/DeleteConfirmed/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
                TempData["Success"] = $"{patient.Name} delete ho gaya!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
