
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDemo
{
    public class methoddemo
    {
        static void add(int a, params double[] arr)
        {
            double sum = 0;
           
            foreach (double  i in arr)
            {
                sum += i;
            }
            Console.WriteLine(sum);
            Console.WriteLine(a);
        }
        static void sentence(string name, params string[] str)
        {
            foreach (string str2 in str) 
            {
                Console.WriteLine(str2);
            }
        }
        public static void Main(string[] args)
        {
            add(12,54,44,224,23,5.8D);
            sentence("hello", "my", "name", "is", "sri");
        }
    }
}
