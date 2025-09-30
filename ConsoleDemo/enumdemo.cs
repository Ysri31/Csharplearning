using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleDemo
{
    enum bank
    {
        account, savings=7, current
        }
    public class enumdemo
    {
        static void Main(string[] args)
        {
            bank bank = bank.current;
            Console.WriteLine(bank);
            Console.WriteLine((int)bank);
        }
    }
}
