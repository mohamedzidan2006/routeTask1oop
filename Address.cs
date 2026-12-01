using System;
using System.Collections.Generic;
using System.Text;

namespace routeTask1oop
{
    public struct Address
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public Address(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return BuildingNumber + " " + Street + ", " + City;
        }
    }
}
