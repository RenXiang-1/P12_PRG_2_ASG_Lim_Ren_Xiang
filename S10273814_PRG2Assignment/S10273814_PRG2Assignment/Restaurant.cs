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
    internal class Restaurant
    {
        //create Restaurant class properties
        private string restaurantId;
        public string RestaurantId { get { return restaurantId; } set { restaurantId = value; } }
        private string restaurantName;
        public string RestaurantName { get { return restaurantName; } set { restaurantName = value; } }
        private string restaurantEmail;
        public string RestaurantEmail { get { return restaurantEmail; } set { restaurantEmail = value; } }
        //create association between Restaurant and Menu classes
        private List<Menu> menus = new();
        //create association between Restaurant and SpecialOffer classes
        private List<SpecialOffer> specialOffers = new();
        //create association between Restaurant and Order classes
        public Queue<Order> orders { get; set; } = new();
        //create Restaurant class constructor
        public Restaurant (string restaurant_ID, string restaurant_Name, string restaurant_Email)
        {
            restaurantId = restaurant_ID;
            restaurantName = restaurant_Name;
            restaurantEmail = restaurant_Email;
        }
        //class methods
        public void AddMenu(Menu menu)
        {
            menus.Add(menu);
        }

        public bool RemoveMenu(Menu menu)
        {
            return menus.Remove(menu);
        }

        public void DisplayMenu()
        {
            foreach (var menu in menus)
            {
                Console.WriteLine(menu);
                menu.DisplayFoodItems();
            }
        }

        public void DisplaySpecialOffers()
        {
            foreach (var offer in specialOffers)
                Console.WriteLine(offer);
        }
        public void DisplayOrders()
        {
            foreach (var order in orders)
                Console.WriteLine(order);
        }
        //ToString
        public override string ToString()
        {
            return $"Restaurant: {RestaurantName} ({RestaurantId}) Email: {RestaurantEmail}";
        }
    }
}
