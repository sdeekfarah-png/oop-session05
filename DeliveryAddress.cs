using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{

    public  class DeliveryAddress
    {
        public string Street;
        public string City;

        public int BuildingNumber;

        public DeliveryAddress(string Street, string City, int BuildingNumber)
        {

            this.Street = Street;
            this.City = City;
            this.BuildingNumber = BuildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{City}, {Street}, Building {BuildingNumber}";
        }
    }
}
