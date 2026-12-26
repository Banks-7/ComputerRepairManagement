using System.ComponentModel.DataAnnotations;

namespace ComputerRepairManagement.Models
{
    public class RepairTicket
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Enter customer name.")]
        public string CustomerName { get; set; } = "";

        [Required(ErrorMessage = "Enter device name.")]
        public string Device { get; set; } = "";

        [Required(ErrorMessage = "Enter the issue.")]
        public string Issue { get; set; } = "";

        [Required(ErrorMessage = "Select a status.")]
        public string Status { get; set; } = "Pending";

        [Range(0, 100000, ErrorMessage = "Enter a valid repair cost.")]
        public decimal RepairCost { get; set; }
    }
}