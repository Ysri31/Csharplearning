using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDemo
{
    public class Swap
    {
        public static void Main() 
        {
            int x=10, y=20;
            Console.WriteLine($"Before Swapping x = {x}, y = {y}");
            swap1(x,y);
            Console.WriteLine($"After Swapping x = {x}, y = {y}");
            swap2(ref x,ref y);
            Console.WriteLine($"After Swapping x = {x}, y = {y}");
        }
        static void swap1(int a,int b)
        {
            int temp;
            temp = a;
            a = b;
            b = temp;
        }
        static void swap2(ref int a, ref int b)
        {
            int temp;
            temp = a;
            a = b;
            b = temp;
        }
    }
}
