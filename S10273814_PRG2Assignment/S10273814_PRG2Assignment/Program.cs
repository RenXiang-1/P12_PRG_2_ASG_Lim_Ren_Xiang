//========================================================== 
// Student Number : S10273814 
// Student Name : Lim Ren Xiang
// Individual Student
//========================================================== 
using S10273814_PRG2Assignment;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection.Metadata.Ecma335;
using System.Transactions;
//Feature 1
//create restaurants and food items lists for counting
List<Restaurant> Restaurants = new List<Restaurant>();
List<FoodItem> Items = new List<FoodItem>();
//create dictionaries for restaurants and menu
Dictionary<string, Restaurant> restaurant_dict = new Dictionary<string, Restaurant>();
Dictionary<string, Menu> menu_dict = new Dictionary<string, Menu>();
//read restaurants.csv file
using (StreamReader sr = new StreamReader("restaurants.csv"))
{
    //skip the header
    string? line;
    sr.ReadLine();
    //loop
    while ((line = sr.ReadLine()) != null)
    {
        string[] data = line.Split(',');
        string restaurantID = data[0];
        string restaurantName = data[1];
        string restaurantEmail = data[2];
        //create Restaurant class objects and add to list and dictionary
        Restaurant restaurant = new Restaurant(restaurantID, restaurantName, restaurantEmail);
        Restaurants.Add(restaurant);
        restaurant_dict.Add(restaurantID, restaurant);
    }
}
//create unique menu for each Restaurant class object
foreach (var pair in restaurant_dict)
{
    string restaurantId = pair.Key;
    Restaurant restaurant = pair.Value;

    Menu menu = new Menu("M-" + restaurantId, "Main Menu");
    restaurant.AddMenu(menu);
    menu_dict.Add(restaurantId, menu);
}
//read fooditems_Copy.csv
using (StreamReader sr = new StreamReader("fooditems_Copy.csv"))
{
    //skip the header
    string? line;
    sr.ReadLine();
    //loop
    while ((line = sr.ReadLine()) != null)
    {
        string[] data = line.Split(",");
        string restaurant_id = data[0];
        string item_name = data[1];
        string item_desc = data[2];
        double item_price = double.Parse(data[3]);
        //create FoodItem class objects and add to list
        FoodItem fooditem = new FoodItem(item_name, item_desc, item_price);
        Items.Add(fooditem);
        //add FoodItem object to Restaurant object with matching IDs
        if (menu_dict.ContainsKey(restaurant_id))
        {
            menu_dict[restaurant_id].AddFoodItem(fooditem);
        }
    }
}
//count Restaurant and FoodItem class objects
int restaurant_count = 0;
int food_item_count = 0;
foreach (var food in Restaurants)
{ restaurant_count++; }
foreach (var item in Items)
{ food_item_count++; }
//Feature 2
//create customers and orders lists for counting
List<Customer> customers = new List<Customer>();
List<Order> orders = new List<Order>();
//create dictionary for customer
Dictionary<string, Customer> customer_dict = new Dictionary<string, Customer>();
//read customers.csv file
using (StreamReader sr = new StreamReader("customers.csv"))
{
    string? line;
    //skip the header
    sr.ReadLine(); 

    while ((line = sr.ReadLine()) != null)
    {
        string[] data = line.Split(',');

        string name = data[0];
        string email = data[1];
        //create Customer class object and add to list and dictionary
        Customer customer = new Customer(email, name);
        customers.Add(customer);
        customer_dict.Add(email, customer);
    }
}

//read orders_Copy file
using (StreamReader sr = new StreamReader("orders_Copy.csv"))
{
    sr.ReadLine(); // skip header

    while (!sr.EndOfStream)
    {
        string? line = sr.ReadLine();
        if (string.IsNullOrWhiteSpace(line)) continue;

        string[] cols = line.Split(',');

        int orderId = int.Parse(cols[0]);
        string customerEmail = cols[1];
        string restaurantId = cols[2];
        string deliveryDate = cols[3];
        string deliveryTime = cols[4];
        string deliveryAddress = cols[5];
        string createdDateTimeStr = cols[6];
        double totalAmount = double.Parse(cols[7]);
        string status = cols[8];
        // Combine Delivery Date + Time
        DateTime deliveryDateTime = Convert.ToDateTime($"{deliveryDate} {deliveryTime}");
        //create the DateTime
        DateTime createdDateTime = DateTime.Parse(createdDateTimeStr);
        // Create Order
        Order order = new Order(orderId, createdDateTime, totalAmount, status, deliveryDateTime, deliveryAddress, false, null);
        orders.Add( order );
        if (restaurant_dict.ContainsKey(restaurantId))
        {
            restaurant_dict[restaurantId].orders.Enqueue( order );
        }
        if (customer_dict.ContainsKey(customerEmail))
        {
            customer_dict[customerEmail].AddOrder(orderId, order );
        }
    }
}
//count Customer and Order class objects
int customer_count = 0;
int order_count = 0;
foreach (var customer in customers)
    { customer_count++; }
foreach (var item in orders)
{
    order_count++;
}
Console.WriteLine("Welcome to Gruberoo Food Delivery System");
Console.WriteLine($"{restaurant_count} restaurants loaded!");
Console.WriteLine($"{food_item_count} food items loaded!");
Console.WriteLine($"{customer_count} customers loaded!");
Console.WriteLine($"{order_count} orders loaded!");
while (true)
{
    Console.WriteLine("===== Gruberoo Food Delivery System ===== ");
    Console.WriteLine("1. List all restaurants and menu items");
    Console.WriteLine("2. List all orders");
    Console.WriteLine("3. Create a new order");
    Console.WriteLine("4. Check Gruberoo earnings");
    Console.WriteLine("0. Exit");
    Console.Write("Enter your choice: ");
    int option = Convert.ToInt32(Console.ReadLine());
    if (option == 0)
    {
        break;
    }
    else if (option == 1)
    {
        Console.WriteLine("All Restaurants and Menu Items ");
        Console.WriteLine("==============================");
        //Call DisplayRestaurantandfooditem method for Feature 3
        DisplayRestaurantandfooditem(Restaurants);
    }
    else if (option == 2)
    {
        Console.WriteLine("All Orders");
        Console.WriteLine("==========");
        //Call DisplayAllOrders method for Feature 4
        DisplayAllOrders(orders, Restaurants);
    }
    else if (option == 3)
    {
        //Call NewOrder method for Feature 5
        NewOrder(orders);
        continue;
    }
    else if (option == 4)
    {
        //Call CheckEarnings method for Advanced Feature (b)
        CheckEarnings(orders);
        continue;
    }
    //input validation
    else
    { 
        Console.WriteLine("This is not an option. Please try again.");
        continue;
    }
}
//Feature 3
void DisplayRestaurantandfooditem(List<Restaurant> restaurants)
{
    //use foreach loop to display restaurants and their menus
    foreach (var restaurant in Restaurants)
    {
        Console.WriteLine(restaurant.ToString());
        restaurant.DisplayMenu();
    }
}
//Feature 4
void DisplayAllOrders(List<Order> orders, List<Restaurant> restaurants)
{
    Console.WriteLine("{0,-12} {1,-15} {2,-15} {3,-21} {4,-10} {5,-7}", "Order ID", "Customer", "Restaurant", "Delivery Date/Time", "Amount", "Status");
    Console.WriteLine("{0,-12} {1,-15} {2,-15} {3,-21} {4,-10} {5,-7}", "--------", "--------", "----------", "------------------", "-----", "------");
    foreach (var restaurant in restaurants)
    {
        //add nested foreach loop to access each Order class object
        foreach (var order in restaurant.orders)
        {
            //add nested foreach loop to access each Customer class object to obtain name to corresponding Order class Object
            foreach(var customer in customer_dict.Values)
            {
                if (customer.Orders.ContainsKey(order.OrderId))
                {
                    string customer_name = customer.CustomerName;
                    Console.WriteLine("{0,-12} {1,-15} {2,-15} {3,-21} {4,-10} {5,-7}", order.OrderId, customer_name, restaurant.RestaurantName, order.DeliveryDatetime, $"${order.OrderTotal:F2}", order.OrderStatus);
                }
            }
        }
    }
}
//Feature 5
void NewOrder(List<Order> orders)
{
    try
    {
        //ask for customer email
        Console.Write("Enter Customer Email: ");
        string email = Console.ReadLine();

        if (!email.Contains("@"))
        {
            Console.WriteLine("Invalid email.");
            return;
        }

        //ask for restaurant ID to order from
        Console.Write("Enter Restaurant ID: ");
        string id = Console.ReadLine();

        if (!restaurant_dict.ContainsKey(id))
        {
            Console.WriteLine("This restaurant does not exist.");
            return;
        }
        //load restaurant object
        Restaurant restaurant = restaurant_dict[id];

        //create delivery date and time
        Console.Write("Enter Delivery Date (dd/MM/yyyy): ");
        string date_of_delivery = Console.ReadLine();
        DateTime deliveryDate = DateTime.Parse(date_of_delivery);

        Console.Write("Enter Delivery Time (hh:mm): ");
        string time_of_delivery = Console.ReadLine();
        DateTime deliveryTime = DateTime.Parse(time_of_delivery);
        DateTime deliveryDateTime = DateTime.Parse($"{date_of_delivery} {time_of_delivery}");

        //create address
        Console.Write("Enter Delivery Address: ");
        string deliveryAddress = Console.ReadLine();       
        //create Order
        List<int> orderids = new List<int>();
        foreach (var orderid in orders)
        {
            orderids.Add(orderid.OrderId);
        }
        int newOrderId = orderids.Max() + 1;
        Order order = new Order(newOrderId, DateTime.Now, 0, "Pending", deliveryDateTime, deliveryAddress, false, null);
        //display menu items
        Menu menu = menu_dict[id];
        Console.WriteLine("Available Food Items:");
        int i = 0;
        while (i < menu.foodItems.Count)
        {
            Console.WriteLine($"{i + 1}. {menu.foodItems[i].ItemName} - ${menu.foodItems[i].ItemPrice:F2}");
            i++;
        }
        //select food items
        while (true)
        {
            Console.Write("Enter item number (0 to finish): ");
            int option = int.Parse(Console.ReadLine());

            if (option == 0)
            { break; }
            else if (option > i)
            {
                Console.WriteLine("Item number is out of range");
                continue;
            }
            FoodItem selectedItem = menu.foodItems[option - 1];

            Console.Write("Enter quantity: ");
            int qty = int.Parse(Console.ReadLine());
            OrderedFoodItem ordered_food_item = new OrderedFoodItem(selectedItem.ItemName, selectedItem.ItemDesc, selectedItem.ItemPrice, qty, selectedItem.ItemPrice * qty);
            order.AddOrderedFoodItem(ordered_food_item);
        }
        //ask user if they have a special request
        Console.Write("Add special request? [Y/N]: ");
        if (Console.ReadLine().ToUpper() == "Y")
        {
            Console.Write("Enter special request (1 per order only): ");
            string request = Console.ReadLine();
            order.Customize = request;
        }
        //calculate total order cost
        double deliveryFee = 5.00;
        double totalCost = order.CalculateOrderTotal() + deliveryFee;
        Console.WriteLine($"{order.ToString()}");
        //payment
        if (!Payment(totalCost, order))
        { return; }
        Console.WriteLine(order.ToString());
        //add order to respective restaurant queue and register customer as new with this order
        restaurant.orders.Enqueue(order);
        Console.Write("Enter your name here: ");
        string name = Console.ReadLine();
        Customer new_customer = new Customer(email, name);
        customer_dict.Add(email, new_customer);
        customer_dict[email].AddOrder(newOrderId, order);
        //Write to orders_Copy.csv
        using (StreamWriter sw = new StreamWriter("orders_Copy.csv", true))
        {
            sw.WriteLine($"{newOrderId},{email},{id},{deliveryDate},{deliveryTime},{deliveryAddress},{DateTime.Now},{totalCost},Pending");
        }

        Console.WriteLine($"Order {order.OrderId} created successfully! Status: Pending");
    }
    catch (FormatException)
    {
        Console.WriteLine("Invalid input.");
    }
}
bool Payment(double totalCost, Order order)
{
    Console.WriteLine($"Order Total: ${totalCost - 5:F2} + $5.00 (delivery) = {totalCost:F2}");
    Console.Write("Proceed to payment? [Y/N]: ");

    if (Console.ReadLine().ToUpper() != "Y")
        return false;

    Console.WriteLine("[CC] Credit Card / [PP] PayPal / [CD] Cash on Delivery:");
    string payment_method= Console.ReadLine();
    order.OrderPaid = true;

    return true;
}
//Advanced Feature (b)
void CheckEarnings(List<Order> orders)
{
    //create double and int variables
    double money_made = 0;
    double money_refunded = 0;
    int orders_successful = 0;
    int orders_refunded = 0;
    //foreach loop
    foreach (var order in orders)
    {
        if (order.OrderStatus == "Delivered")
        {
            //add to money_made variable and increase orders_successful by 1
            money_made += order.OrderTotal;
            orders_successful++;
        }
        else if (order.OrderStatus == "Cancelled" || order.OrderStatus == "Rejected")
        {
            //add to money_refunded variable and increase orders_refunded by 1
            money_refunded += order.OrderTotal;
            orders_refunded++;
        }
    }
    Console.WriteLine($"Number of successful orders: {orders_successful}");
    Console.WriteLine($"Number of refunded orders: {orders_refunded}");
    Console.WriteLine($"Total amount earned from from orders: ${money_made:F2}");
    Console.WriteLine($"Total amount refunded: ${money_refunded:F2}");
    Console.WriteLine($"Gruberoo has made a total of ${money_made - money_refunded:F2}.");
}