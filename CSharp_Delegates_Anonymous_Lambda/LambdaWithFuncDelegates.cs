using System;

namespace LambdaWithFuncDelegates
{
    //Func Delegate
    /* func delegate is a build in delegate with pass 16 parameters, and
     * have multiple inputs and return a single value and return with Tresult
     it used for calculation and convertions , data processing */

    //delegate string OrderPreperation(string orderdetails);
    class Program
    {
        static void Main()
        {
            //OrderPreperation orderprep = (string order) =>
            //{
            //    return $"order is ready";
            //};
            //string ordereditem = "Pasta";
            //orderprep(ordereditem);


            // Func Delegate - 1
            Func<string,string> orderdetails = (string order) =>{
                return $"ordered Item is {order}";
            };

            string ordereditem = "Pasta";
            string ordermessage = orderdetails(ordereditem);
            Console.WriteLine(ordermessage);



            // Func Delegate - 2
            Func<int,decimal,decimal> FinePerDay = (int daylate, decimal fineperday) =>
            {
                return daylate * fineperday;
            };
            decimal totalfine = FinePerDay(5, 12.5m);
            Console.WriteLine($"totalfine {totalfine}");

            // Func Delegate - 3
            Func<int, string> EmployDetails = (int empid)=>
            {
                return $"Employ id is {empid}";
            };
            string empmessage = EmployDetails(1209);
            Console.WriteLine(empmessage);

            // Func Delegate - 3
            Func<int, int, int> add = (int a, int b) =>
            {
                return a + b;
            };
            int sum = add(45, 45);
            Console.WriteLine($"sum : {sum}");


            Func<string> orderItem = () =>
            {
                return " the order item is Pizza";
            };
            string orderthing = orderItem();
            Console.WriteLine(orderthing);




        }
    }
}
