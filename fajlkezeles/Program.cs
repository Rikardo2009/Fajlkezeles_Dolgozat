using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace fajlkezeles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            File.WriteAllText("doga.txt", "Szeretem a gyakorlati munkákat!");
            Console.WriteLine("A fájllétrehozás megtörtént");
            Console.ReadKey();
        }     
    }
}
