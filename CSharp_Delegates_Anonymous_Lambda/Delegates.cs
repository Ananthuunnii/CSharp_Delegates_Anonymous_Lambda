using System;
namespace CSharp_Delegates
{
    delegate void kitchenSection(string order);
    class Restaurant
    {
        public void MainCourseSection(string order)
        {
            Console.WriteLine($"Main Course is Preparing : {order}");
        }
        public void DessertSection(string order)
        {
            Console.WriteLine($"Dessert is Preparing : {order}");
        }
        public void DrinksSection(string order)
        {
            Console.WriteLine($"Drinks is Preparing : {order}");
        }
    }
    class Program
    {
        static void Main()
        {
            Restaurant rest = new Restaurant();
            //rest.MainCourseSection("pasta");
            //rest.DessertSection("ice cream");
            //rest.DrinksSection("Lime juice");

            Console.WriteLine($"Customer wait for the order pasta... 1");
            kitchenSection waiterMan;
            waiterMan = rest.MainCourseSection;
            waiterMan("pasta");

            Console.WriteLine($"Customer wait for the order pasta... 3");
            waiterMan = rest.DrinksSection;
            waiterMan("capichenno");

            Console.WriteLine($"Customer wait for the order pasta... 2");
            waiterMan = rest.DrinksSection;
            waiterMan("orange ice cream");



        }
    }
}
