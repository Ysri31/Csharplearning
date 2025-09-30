using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoType
{
    public class Collection1
    {
        public static void Main(string[] args)
        {
            Stopwatch watch1 = new Stopwatch();
            Stopwatch watch2 = new Stopwatch();
            Stopwatch watch3 = new Stopwatch();

            watch3.Start();
            Hashtable ht = new Hashtable();
            for (int i = 0; i <= 10000; i++)
            {
                ht.Add(i,DateTime.Now.Second);
            }
            watch3.Stop();
            Console.WriteLine("hashtable" + watch3.Elapsed.TotalSeconds);

            watch1.Start();
            ArrayList array = new ArrayList();
            for (int i = 0; i <= 10000; i++)
            {
                array.Add(DateTime.Now.Second);
            }
            watch1.Stop();
            Console.WriteLine("ArrayList"+ watch1.Elapsed.TotalSeconds);
            
            watch2.Start();
            int[] arr = new int[10000];
            for (int i = 0; i < 10000; i++)
            {
                arr[i] = DateTime.Now.Second;
            }
            watch2.Stop();
            Console.WriteLine("array"+ watch2.Elapsed.TotalSeconds);

        }
    }
}
