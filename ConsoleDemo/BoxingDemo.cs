using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDemo
{
    public class BoxingDemo
    {
        public static void Main()
        {
            int a = 10;
            Object obj = a;
            Console.WriteLine(obj.GetType());
            Console.WriteLine(obj);
            int b = (int)obj;
            Console.WriteLine(obj.GetType());
        }
    }
}
