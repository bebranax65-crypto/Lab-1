using System;

namespace Lab1
{
    class Firm
    {
       
        public string Name;
        public string Address;
        public int FoundationYear;
    }

    class Program
    {
        static void Main(string[] args)
        {
           
            Firm myFirm = new Firm();
            myFirm.Name = "ООО Ромашка";
            myFirm.Address = "ул. Ленина, д. 42";
            myFirm.FoundationYear = 2026;

            
            Console.WriteLine("Фирма: " + myFirm.Name);
            Console.WriteLine("Год основания: " + myFirm.FoundationYear);
        }
    }
}