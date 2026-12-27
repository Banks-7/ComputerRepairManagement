using Microsoft.VisualStudio.TestTools.UnitTesting;
using ComputerRepairManagement.Models;
using ComputerRepairManagement.Repositories;

namespace ComputerRepairManagementTests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void TestGetAllTickets()
        {
            RepairRepository repository = new RepairRepository();

            Assert.AreEqual(2, repository.GetAllTickets().Count);
        }

        [TestMethod]
        public void TestGetTicket()
        {
            RepairRepository repository = new RepairRepository();

            RepairTicket? ticket = repository.GetTicket(1);

            Assert.IsNotNull(ticket);
            Assert.AreEqual("John Smith", ticket.CustomerName);
        }

        [TestMethod]
        public void TestInvalidTicket()
        {
            RepairRepository repository = new RepairRepository();

            Assert.IsNull(repository.GetTicket(999));
        }

        [TestMethod]
        public void TestAddTicket()
        {
            RepairRepository repository = new RepairRepository();

            RepairTicket ticket = new RepairTicket
            {
                CustomerName = "David Brown",
                Device = "HP Desktop",
                Issue = "Not powering on",
                Status = "Pending",
                RepairCost = 75
            };

            repository.AddTicket(ticket);

            Assert.AreEqual(3, repository.GetAllTickets().Count);
            Assert.AreEqual(3, ticket.Id);
        }

        [TestMethod]
        public void TestUpdateTicket()
        {
            RepairRepository repository = new RepairRepository();

            RepairTicket ticket = new RepairTicket
            {
                Id = 2,
                CustomerName = "Mary Jones",
                Device = "MacBook Air",
                Issue = "Broken screen",
                Status = "Completed",
                RepairCost = 300
            };

            repository.UpdateTicket(ticket);

            RepairTicket? updatedTicket = repository.GetTicket(2);

            Assert.IsNotNull(updatedTicket);
            Assert.AreEqual("Completed", updatedTicket.Status);
            Assert.AreEqual(300m, updatedTicket.RepairCost);
        }

        [TestMethod]
        public void TestDeleteTicket()
        {
            RepairRepository repository = new RepairRepository();

            repository.DeleteTicket(1);

            Assert.IsNull(repository.GetTicket(1));
            Assert.AreEqual(1, repository.GetAllTickets().Count);
        }

        [TestMethod]
        public void TestDeleteInvalidTicket()
        {
            RepairRepository repository = new RepairRepository();

            repository.DeleteTicket(999);

            Assert.AreEqual(2, repository.GetAllTickets().Count);
        }
    }
}