using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clothingStore
{
    
    internal class Program
    {
        const int N = 3;
        static Item[] items = new Item[N]; //גלובלי 

        static Item find(int catalog)
        {
            foreach (Item it in items)
            {
                if (it.GetNumber() == catalog)
                    return it;
            }
            return null;
        }
        
        static void Buying()
        {
            Console.WriteLine("Enter the catalog number of the purchased garment");
            int cat = int.Parse(Console.ReadLine());
            double total = 0;
            while (cat != -1) //זקיף
            {
                Item item = find(cat);
                total += item.GetPrice();
                Console.WriteLine("Enter the size of the purchased item");
                int s = int.Parse(Console.ReadLine());
                item.UpdateStore(s);

                Console.WriteLine("Enter the catalog number of the purchased garment");
                cat = int.Parse(Console.ReadLine());
            }
            Console.WriteLine("to pay "+total);
        }
        static void Main(string[] args)
        {
            //קליטת נתונים למערך גלובלי 
            for (int i = 0; i < N; i++)
            { Console.WriteLine("enter catalog N, name and price");
              items[i]=new Item(int.Parse(Console.ReadLine()), Console.ReadLine(), double.Parse(Console.ReadLine())); 
            }

            Buying();
            
            Console.WriteLine("enter catalog N for checking");
            int cat = int.Parse(Console.ReadLine());
            Item item = find(cat);

            for (int i = 28;i < 51;i+=2)
                    {
                        if(item.GetSizes()[i] < 10)
                        {
                            Console.WriteLine($"Need order {50-item.GetSizes()[i]} of size  {i}");
                        }
                    }
        }
           
       
    }
}
