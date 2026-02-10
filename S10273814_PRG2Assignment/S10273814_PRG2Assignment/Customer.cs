using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//========================================================== 
// Student Number : S10273814 
// Student Name : Lim Ren Xiang
// Individual Student
//========================================================== 
namespace S10273814_PRG2Assignment
{
    internal class Customer
    {
        //create Customer class properties
        private string emailAddress;
        public string EmailAddress {get {return emailAddress;} set { emailAddress = value; } }
        private string customerName;
        public string CustomerName {get { return customerName; } set { customerName = value; } }
        //create association between Customer and Order classes
        public Dictionary<int, Order> Orders { get; set; } = new();
        //create Customer class constructor
        public Customer(string email_Address, string customer_Name)
        {
            emailAddress = email_Address;
            customerName = customer_Name;
        }
        //class methods
        public void AddOrder(int OrderId, Order order)
        {
            Orders.Add(OrderId, order);
        }

        public bool RemoveOrder(int OrderId, Order order)
        {
            return Orders.Remove(OrderId);
        }

        public void DisplayAllOrders()
        {
            foreach (var order in Orders)
                Console.WriteLine(order);
        }
        //ToString
        public override string ToString()
        {
            return $"{customerName} ({emailAddress})";
        }
    }
}
