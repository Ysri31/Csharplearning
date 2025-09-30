using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoType
{
    public class hashtable1
    {
        public static void Main(string[] args)
        {
            Hashtable ht = new Hashtable();
            ht.Add("name", "Sri");
            ht.Add("id", 12);
            ht.Add("Sal", 2500000);

            Console.WriteLine(ht["name"]+ " with Salary of "+ ht["Sal"]+ " on ID of " + ht["id"]  );

            Console.WriteLine("All data");
            foreach (string key in ht.Keys) 
            {
                Console.WriteLine(ht[key] );
            }  
        }
    }
}
