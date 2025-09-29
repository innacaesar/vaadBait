using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace clothingStore
{
    public class Item
    {
        private int number;  // מספר קטלוגי
        private string name; // שם פריט
        private double price; //מחיר
        private int[] sizes; // מידות של פריט

        public Item(int number, string name, double price)
        {
            this.number = number;
            this.name = name;
            this.price = price;
            this.sizes = new int[51];
            for(int i = 28; i < 51;i+=2) 
                this.sizes[i] = 50;
        }
        public int GetNumber() { return number; }
        public string GetName() { return name; }
        public double GetPrice() { return price; }
        public int[] GetSizes() { return sizes; }
        public void UpdateStore(int size)
        {
            this.sizes[size]--;
        }
    }
}
