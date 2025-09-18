//Tasks + Delegates
using System;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Task_Methods
{
    internal class Program
    {

        public delegate int CalculateDelegate(int a, int b);

        public static int Sum(int a, int b) => a + b;
        public static int Subtract(int a, int b) => a - b;
        public static int Average(int a, int b) => (a + b) / 2;
        public static int Multiply(int a, int b) => a * b;
        public static int Divide(int a, int b) => a / b;
        static void Main(string[] args)
        {

            //var task1 = Task.Run(() => { Console.WriteLine("Task 1 is running"); });
            //var task2 = Task.Run(() => { Console.WriteLine("Task 2 is running"); });
            //var taks3 = Task.Run(() => { Console.WriteLine("Task 3 is running"); });

            //Task.WaitAll(task1, task2, taks3);
            //output:- Task 2 is running
            //Task 3 is running
            //Task 1 is running

            //output :- 
            //Task 1 is running
            //Task 3 is running
            //Task 2 is running

            //var FirstCompleted_Task = Task.WaitAny(task1, task2, taks3);
            //Console.WriteLine($"First Completed Task is : {FirstCompleted_Task}");
            //output := First Completed Task is : 0

            //Task.Delay(2000).Wait();

            //Task.WhenAll(task1, task2, taks3).Wait();

            //Output ka order random ho sakta hai(Task 1, Task 2, Task 3 kis order me chale, ye depend karta hai OS scheduler pe).

            //Task.WaitAll = block karega jab tak tino tasks complete nahi ho jaate.

            //Task.WaitAny = jaise hi ek complete hoga, turant return karega aur us task ka index(0, 1, 2) dega.

            //Task.WhenAll / Task.WhenAny(await version) = non - blocking, async friendly approach.

            //==============================================
            // Events
            // ===== Delegate Example =====
            int a = 25, b = 5;

            var calc = new CalculateDelegate(Sum);
            calc += Subtract;
            calc += Average;
            calc += Multiply;
            calc += Divide;

            foreach (CalculateDelegate cd in calc.GetInvocationList())
            {
                Console.WriteLine(cd(a, b));
            }

        }
}
}
