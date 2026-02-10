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
    internal class FoodItem
    {
        //create FoodItem class properties
        private string itemName;
        public string ItemName { get { return itemName; }  set { itemName = value; } }
        private string itemDesc;
        public string ItemDesc { get { return itemDesc; } set { itemDesc = value; } }
        private double itemPrice;
        public double ItemPrice { get { return itemPrice; } set { itemPrice = value; } }
        private string customise;
        public string Customise { get { return customise; } set { customise = value; } }
        //create FoodItem class constructor
        public FoodItem (string item_name, string item_desc, double item_price)
        {
            itemName = item_name;
            itemDesc = item_desc;
            itemPrice = item_price;
        }
        //ToString
        public override string ToString()
        {
            return $" - {ItemName} - {ItemDesc} - ${ItemPrice:F2}";
        }
        //maake FoodItem class public for OrderedFoodItem class to inherit from
        public FoodItem() { }
    }
}
