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
