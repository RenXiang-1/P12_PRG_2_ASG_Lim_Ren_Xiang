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
    internal class OrderedFoodItem : FoodItem
    {
        //create OrderedFoodItem class properties
        private int qtyOrdered;
        public int QtyOrdered { get{ return qtyOrdered; } set{ qtyOrdered = value; } } 
        //inherit properties from FoodItem class
        private double subTotal;
        public double SubTotal {get {return SubTotal;} set{ subTotal = value; } }
        public OrderedFoodItem() : base() { }
        //create OrderedFoodItem class constructor
        public OrderedFoodItem(string name, string desc, double price, int qty, double sub_Total)
            : base(name, desc, price)
        {
            qtyOrdered = qty;
            SubTotal = sub_Total;
        }
        //class methods
        public double CalculateSubtotal()
        {
            return qtyOrdered * ItemPrice;
        }
        //ToString
        public override string ToString()
        {
            return $"{ItemName} x {qtyOrdered} = ${CalculateSubtotal():F2}";
        }
    }
}
