using System;
using System.Collections.Generic;
using System.Text;

namespace OOPBasics
{
    public class Car
    {
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public int Year { get; set; }
        public int Mileage { get; set; }
        public decimal Price { get; set; }

        public override string ToString()
            => $"{Brand} {Model} ({Year}), {Mileage} mil, {Price:0.00} kr";
    }
}
