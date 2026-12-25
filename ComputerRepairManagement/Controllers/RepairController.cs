using Microsoft.AspNetCore.Mvc;
using ComputerRepairManagement.Models;
using ComputerRepairManagement.Interfaces;

namespace ComputerRepairManagement.Controllers
{
    public class RepairController : Controller
    {
        private readonly IRepairRepository repository;

        public RepairController(IRepairRepository repository)
        {
            this.repository = repository;
        }

        public IActionResult Index()
        {
            return View(repository.GetAllTickets());
        }

        public IActionResult Details(int id)
        {
            RepairTicket? ticket = repository.GetTicket(id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(RepairTicket ticket)
        {
            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            repository.AddTicket(ticket);
            return RedirectToAction("Index");
        }
    }
}
