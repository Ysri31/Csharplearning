using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoType
{
    public class Collection3
    {
        static void Main(string[] args)
        {
            ArrayList arr = new ArrayList();
            Console.WriteLine(arr.Capacity);//0
            arr.Add(56);
            Console.WriteLine(arr.Capacity);//4
            arr.Add("ooohhh");
            arr.Add("hehehe");
            arr.Add("45");
            Console.WriteLine(arr.Capacity);//4
            arr.Add(11);
            Console.WriteLine(arr.Capacity);//8
            arr.Add(9.8f);
            arr.Add('j');
            arr.Add("Sri");//
            arr.Add(17);
            Console.WriteLine(arr.Capacity);//16
        }
    }
}
