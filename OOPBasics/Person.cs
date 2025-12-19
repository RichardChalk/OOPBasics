using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace OOPBasics
{
    public class Person
    {
        public string Name { get; set; } = "";
        public int Age { get; set; }
        public bool IsAdult { get; set; }

        // Complex types
        public Address? Address { get; set; }
        public Person? Spouse { get; set; }   // Spouse is also a Person (as in the slides)
        public Car? Car { get; set; }

        public override string ToString()
        {
            var addressText = Address is null ? "Ingen adress" : Address.ToString();
            var spouseText = Spouse is null ? "Ingen" : $"{Spouse.Name} ({Spouse.Age} år)";
            var carText = Car is null ? "Ingen bil" : Car.ToString();

            return $"Namn: {Name}\nÅlder: {Age}\nVuxen: {IsAdult}\nAdress: {addressText}\nPartner: {spouseText}\nBil: {carText}";
        }
    }
}
