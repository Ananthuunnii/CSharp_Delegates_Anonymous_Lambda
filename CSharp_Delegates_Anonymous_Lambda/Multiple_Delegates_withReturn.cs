using System;
namespace CSharp_Delegates_withReturn
{
    public delegate string OrdersPreperation(string order);     // order preperation delegate

    public delegate void OrderConfirmation(string order); //order confirmation delegate

    public delegate bool OrderAvailability(string order); // order availability delegate

    public class Restaurant
    {
        // Returns preparation message as a string
        public string PrepareMainCourse(string order)
        {
            return $"Main Course Chef is preparing: {order}";
        }

        // Confirms the order (void delegate)
        public void ConfirmOrder(string order)
        {
            Console.WriteLine($"Order confirmed: {order}");
        }

        // Checks if the order is available using a foreach loop
        public bool CheckOrderAvailability(string order)
        {
            string[] availableItems = { "Pasta", "Ice Cream", "Mojito" };

            // Iterate through each item in the availableItems array
            foreach (string item in availableItems)
            {
                // Compare the current item with the requested order (ignoring case)
                if (item.Equals(order))
                {
                    return true;  // If a match is found, return true (item is available)
                }
            }
            return false;  // If no match is found, return false (item is not available)
        }
    }
    class Program
    {
        static void Main()
        {
            Restaurant restorent = new Restaurant();

            // One method to call delegate with method
            //OrdersPreperation orderpreDelegate;
            //orderpreDelegate = restorent.PrepareMainCourse;
            //orderpreDelegate("pasta");

            // Second method to call delegate with method

            OrdersPreperation orderpreDelegate = restorent.PrepareMainCourse;
            OrderConfirmation orderconfirmation = restorent.ConfirmOrder;
            OrderAvailability orderavailability = restorent.CheckOrderAvailability;



            string order = "pasta";
            Console.WriteLine("Checking order availability.......");
            bool isavail = orderavailability(order);
            if (isavail)
            {
                string status = orderpreDelegate(order);
                Console.WriteLine(status);
                orderconfirmation(order);
            }
            else
            {
                Console.WriteLine($"Sorry the order {order} is not available...");
            }




        }
    }
}
