using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoType
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arr = new ArrayList();
            arr.Add(12);
            arr.Add(10.9f);
            arr.Add("Sri");
            arr.Add('q');

            //foreach (var i in arr)
            //{ 
            //    Console.WriteLine(i);
            //}

            ArrayList arr2 = new ArrayList();
            arr2.Add(1);
            arr2.Add("hehehe");
            arr.AddRange(arr2);

            arr.Insert(1, 9);

            foreach (var i in arr)
            {
                Console.WriteLine(i);
            }
        }
    }
}
