using System;
namespace CSharp_LambdaWithActionDelegate
{
    class Program
    {
        //delegate void Orderconfirmation(string orderdetails);
        static void Main()
        {
            Action<string> ordeconfm = (string orderName) =>
            {
                Console.WriteLine($"the ordered item is {orderName}");
            };
            //ordeconfm("pasta");
            ordeconfm("pasta");


            Action<string,string> OrderSummery_1 = (string orderitem, string orderdetails) =>
            {
                Console.WriteLine($"orderitem : {orderitem}, orderdetails {orderdetails}");
            };
            OrderSummery_1("Pasta", "Less Spicy");


            Action<string,string,int> OrderSummery_2 = (string orderitem, string orderdetails, int quantity) =>
            {
                Console.WriteLine($"orderitem : {orderitem}, orderdetails {orderdetails}, Quantity : {quantity}");
            };
            OrderSummery_2("Pasta", "Less Spicy",5);

            Action Orderstatus = () =>
            {
                Console.WriteLine("Order Confirmed....");
                Console.WriteLine("wait for your order ready");
            };
            Orderstatus();

        }
    }
}
