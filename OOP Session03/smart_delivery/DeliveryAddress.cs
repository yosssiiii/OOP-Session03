using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03.smart_delivery
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        public string Street { get; set; }
        public int BuildingNumber { get; set; }
        public DeliveryAddress(string city, string street, int buildingnumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingnumber;

        }

        public string GetFullAddress() => $"full adress : City {City} , street {Street} , build number{BuildingNumber}";


    }
}
