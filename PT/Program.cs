//Applying all 
using PT.Libraries;
using System;

namespace PT
{
    class Program
    {
        public static void Main(string [] args)
        {
            Shield ironShield = new Shield("Iron Shield", 100); //declaring variable named ironshield
            Potion healthPotion = new Potion("Health Potion", 50);

            //calling showinfo and useitem
            ironShield.ShowInfo();
            ironShield.UseItem();
            Console.WriteLine("===============================");
            healthPotion.ShowInfo();
            healthPotion.UseItem();
            Console.WriteLine("===============================");
            Console.WriteLine("Enter your age: ");
            int age = int.Parse(Console.ReadLine()); //used parse to change the variable from string to int
            Console.WriteLine("Hi! you're " +age + " years old!");

        }
    }
}