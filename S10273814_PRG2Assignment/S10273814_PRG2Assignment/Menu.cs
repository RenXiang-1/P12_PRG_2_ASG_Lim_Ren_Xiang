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
    internal class Menu
    {
        //create Menu class constructor
        private string menuId;
        public string MenuId { get { return menuId; } set { menuId = value; } }
        private string menuName;
        public string MenuName { get { return menuName; } set {menuName = value; } }
        //create association between Menu and FoodItem classes
        public List<FoodItem> foodItems { get; set; } = new List<FoodItem>();
        //create Menu class constructor
        public Menu (string menu_id, string menu_Name)
        {
            menuId = menu_id;
            menuName = menu_Name;
        }
        //class methods
        public void AddFoodItem(FoodItem item)
        {
            foodItems.Add(item);
        }

        public bool RemoveFoodItem(FoodItem item)
        {
            return foodItems.Remove(item);
        }

        public void DisplayFoodItems()
        {
            foreach (var item in foodItems)
                Console.WriteLine(item);
        }
        //ToString
        public override string ToString()
        {
            return $"{MenuId} {MenuName}";
        }
    }

}

