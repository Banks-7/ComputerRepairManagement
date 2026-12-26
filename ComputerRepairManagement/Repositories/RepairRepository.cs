using ComputerRepairManagement.Models;
using ComputerRepairManagement.Interfaces;

namespace ComputerRepairManagement.Repositories
{
    public class RepairRepository : IRepairRepository
    {
        private List<RepairTicket> tickets = new List<RepairTicket>();
        private int nextId = 1;

        public RepairRepository()
        {
            AddTicket(new RepairTicket
            {
                CustomerName = "John Smith",
                Device = "Dell Laptop",
                Issue = "Slow performance",
                Status = "Pending",
                RepairCost = 50
            });

            AddTicket(new RepairTicket
            {
                CustomerName = "Mary Jones",
                Device = "MacBook Air",
                Issue = "Broken screen",
                Status = "In Progress",
                RepairCost = 200
            });
        }

        public void UpdateTicket(RepairTicket ticket)
        {
            RepairTicket? existingTicket = GetTicket(ticket.Id);

            if (existingTicket != null)
            {
                existingTicket.CustomerName = ticket.CustomerName;
                existingTicket.Device = ticket.Device;
                existingTicket.Issue = ticket.Issue;
                existingTicket.Status = ticket.Status;
                existingTicket.RepairCost = ticket.RepairCost;
            }
        }

        public void DeleteTicket(int id)
        {
            RepairTicket? ticket = GetTicket(id);

            if (ticket != null)
            {
                tickets.Remove(ticket);
            }
        }

        public List<RepairTicket> GetAllTickets()
        {
            return tickets;
        }

        public RepairTicket? GetTicket(int id)
        {
            foreach (RepairTicket ticket in tickets)
            {
                if (ticket.Id == id)
                {
                    return ticket;
                }
            }

            return null;
        }

        public void AddTicket(RepairTicket ticket)
        {
            ticket.Id = nextId;
            nextId++;
            tickets.Add(ticket);
        }
    }
}
