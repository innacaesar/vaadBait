using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace vaadBait
{
    public class Flat
    {
        private int num;
        private string landlord;
        private int persons;
        private int rooms;
        private int[] pay;

        public Flat(int num, string landlord, int persons, int rooms)
        {
            this.num = num;
            this.landlord = landlord;
            this.persons = persons;
            this.rooms = rooms;
            this.pay = new int[13];
        }
        public int GetNum() 
        { return num; }
        public string GetLandlord() 
        {  return landlord; }
        public int GetPersons() 
        { return persons; }
        public int GetRooms() 
        {  return rooms; }
       public void SetNum(int num)
        { this.num = num; }
        public void SetLandlord(string landlord)
        { this.landlord=landlord;}
        public void SetPersons(int persons)
        { this.persons = persons; }
        public void SetRooms(int rooms)
            { this.rooms = rooms;}
        public int ToPay()
        {
            return this.rooms * 20 + this.persons * 10;
        }
        public void AddPay(int month)
        {
            this.pay[month] = this.ToPay();
        }
        public int Debt()
        {
            int c = 0;
            for (int i = 0; i < this.pay.Length; i++)
                if (this.pay[i] == 0)
                    c++;
            return c*this.ToPay();
        }
        public override string ToString()
        {
            string s = $"N {num}\nLandlord {landlord}\nPersons {persons}\nRooms {rooms}\nTo pay {ToPay()}\nTotal debt {Debt()}\nPayments: ";
            for (int i = 1; i < 13; i++)
                s += this.pay[i].ToString()+" ";
            return s;
        }
    }
}
