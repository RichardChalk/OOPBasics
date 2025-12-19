using System;
using System.Collections.Generic;
using System.Text;

namespace OOPBasics
{
    public class Address
    {
        public string Street { get; set; } = "";
        public int StreetNumber { get; set; }
        public string ZipCode { get; set; } = "";
        public string City { get; set; } = "";
        public string Country { get; set; } = "";

        public override string ToString()
            => $"{Street} {StreetNumber}, {ZipCode} {City}, {Country}";
    }
}
