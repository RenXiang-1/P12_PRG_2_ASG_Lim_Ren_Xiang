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
    internal class Order
    {
        //create Order class properties
        private int orderid;
        public int OrderId { get { return orderid; } set { orderid = value; } }
        private DateTime orderDateTime;
        public DateTime OrderDateTime { get { return orderDateTime; } set {orderDateTime = value; } }
        private double orderTotal;
        public double OrderTotal { get { return orderTotal; } set { orderTotal = value; } }
        private string orderStatus;
        public string OrderStatus { get { return orderStatus; } set { orderStatus = value; } }
        private DateTime deliveryDatetime;
        public DateTime DeliveryDatetime { get { return deliveryDatetime; } set { deliveryDatetime = value; } }
        private string address;
        public string Address { get { return address; } set { address = value; } }
        private bool orderPaid;
        public bool OrderPaid { get { return orderPaid; } set { orderPaid = value; } }
        private string customize;
        public string Customize { get { return customize; } set { customize = value; } }
        //create association between Order and OrderedFoodItem classes
        public List<OrderedFoodItem> orderedFoodItems { get; set; } = new();
        //create Order class constructor
        public Order(int order_id,  DateTime orderDateTime,  double order_Total,  string order_Status, DateTime delivery_Datetime, string _address, bool order_Paid, string customize)
        {
            orderid = order_id;
            OrderDateTime = orderDateTime;
            OrderTotal = order_Total;
            OrderStatus = order_Status;
            DeliveryDatetime = delivery_Datetime;
            Address = _address;
            OrderPaid = order_Paid;
            Customize = customize;
        }
        //class methods
        public double CalculateOrderTotal()
        {
            orderTotal = 0;
            foreach (var item in orderedFoodItems)
                orderTotal += item.CalculateSubtotal();

            return orderTotal;
        }

        public void AddOrderedFoodItem(OrderedFoodItem item)
        { orderedFoodItems.Add(item); }
        public bool RemoveOrderedFoodItem(OrderedFoodItem item)
        {
            return orderedFoodItems.Remove(item);
        }
        public void DisplayOrderedFoodItems()
        {
            foreach (var item in orderedFoodItems)
            {
                Console.WriteLine(item);
            }
        }
        //ToString
        public override string ToString()
        {
            return $"Order ID: {OrderId} Date of order: {OrderDateTime} Total: ${OrderTotal:F2} Status: {OrderStatus}";
        }
    }
}
