namespace ComputerRepairManagement.Models
{
    public class RepairTicket
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } = "";
        public string Device { get; set; } = "";
        public string Issue { get; set; } = "";
        public string Status { get; set; } = "Pending";
        public decimal RepairCost { get; set; }
    }
}
