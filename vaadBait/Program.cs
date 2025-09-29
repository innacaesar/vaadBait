using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vaadBait
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Flat[] flats = new Flat[4];
            flats[0] = new Flat(1, "Levy", 6, 4);
            flats[1] = new Flat(2, "Dan", 3, 4);
            flats[2] = new Flat(3, "Ben", 4, 3);
            flats[3] = new Flat(4, "Dov", 3, 6);
            flats[0].AddPay(1); flats[0].AddPay(2);
            flats[1].AddPay(2); flats[1].AddPay(3);
            flats[2].AddPay(1);
            foreach (Flat flat in flats)
            {
                Console.WriteLine(flat);
            }
            


        }
    }
}
