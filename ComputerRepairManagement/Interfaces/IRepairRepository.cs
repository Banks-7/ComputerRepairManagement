using ComputerRepairManagement.Models;

namespace ComputerRepairManagement.Interfaces
{
    public interface IRepairRepository
    {
        List<RepairTicket> GetAllTickets();

        RepairTicket? GetTicket(int id);

        void AddTicket(RepairTicket ticket);

        void UpdateTicket(RepairTicket ticket);

        void DeleteTicket(int id);
    }
}