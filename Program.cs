using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace genric_delegates
{
    public class addition
    {
        public int add(int a, int b)
        {
            int c = a + b;
            return c;
            // Console.WriteLine("sum is :" + c);

        }
        public int subtract(int a, int b, int c)
        {
            int d = a + b - c;
            return d;
            // Console.WriteLine("sum is : " + d);
        }
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            //we no need to create a delegate class and method to call the add and subtract method of addition class 
            // and even number of parameters we can pass to the method and we can use the same delegate type Action and Func
            addition result = new addition();
            Func<int, int, int> a1 = result.add;//First two are for inputs and third is for output
            int result2 = a1(10, 20);
            Console.WriteLine("sum is :" + result2);
            Func<int, int, int, int> a2 = result.subtract;
            int result3 = a2(10, 20, 5);
            Console.WriteLine("sum is : " + result3);
        }
    }
}
