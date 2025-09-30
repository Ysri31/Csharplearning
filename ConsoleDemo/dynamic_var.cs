using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDemo
{
    public class dynamic_var
    {
        static void Main(string[] args)
        {
            dynamic result;
            result = 10;
            Console.WriteLine(result.GetType());
            result = 20.90f;
            Console.WriteLine(result.GetType());
            result = "Sita";
            Console.WriteLine(result.GetType());
        }
    }
}
