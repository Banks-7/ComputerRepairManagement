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

        [HttpGet]
        public IActionResult Edit(int id)
        {
            RepairTicket? ticket = repository.GetTicket(id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(RepairTicket ticket)
        {
            if (repository.GetTicket(ticket.Id) == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(ticket);
            }

            repository.UpdateTicket(ticket);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            RepairTicket? ticket = repository.GetTicket(id);

            if (ticket == null)
            {
                return NotFound();
            }

            return View(ticket);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            repository.DeleteTicket(id);

            return RedirectToAction("Index");
        }

        public IActionResult Index(string? search)
        {
            List<RepairTicket> tickets = repository.GetAllTickets();

            if (!string.IsNullOrEmpty(search))
            {
                tickets = tickets.Where(ticket =>
                    ticket.CustomerName.ToLower().Contains(search.ToLower()) ||
                    ticket.Device.ToLower().Contains(search.ToLower()) ||
                    ticket.Issue.ToLower().Contains(search.ToLower()) ||
                    ticket.Status.ToLower().Contains(search.ToLower())
                ).ToList();
            }

            ViewBag.Search = search;

            return View(tickets);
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
