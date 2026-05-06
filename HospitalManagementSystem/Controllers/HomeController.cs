using HospitalManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            ViewBag.TotalPatients     = _context.Patients.Count();
            ViewBag.TotalDoctors      = _context.Doctors.Count();
            ViewBag.TotalAppointments = _context.Appointments.Count();
            ViewBag.AvailableDoctors  = _context.Doctors.Count(d => d.IsAvailable);

            // Recent records for dashboard
            ViewBag.RecentPatients     = _context.Patients
                                            .OrderByDescending(p => p.Id)
                                            .Take(5).ToList();
            ViewBag.RecentAppointments = _context.Appointments
                                            .OrderByDescending(a => a.Id)
                                            .Take(5).ToList();
            return View();
        }
    }
}
