using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class StandardShipment : Shipment, ITrackable , IInsurable
    {
        public StandardShipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination) :base(TrackingCode , Weight,Description,DeliveryFee,Destination)
        { }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public string GetTrackingStatus()
        {
            return "Shipment SH001 is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return  EstimatedCost * 0.05m;
        }
        #region copy
        public override Shipment CopyShipment()
        {
            Shipment copy = new StandardShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                Destination
            );

            return copy;
        }
        #endregion

        #region DeepCopy
        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(
                Destination.Street,
                Destination.City,
                Destination.BuildingNumber
            );

            Shipment copy = new StandardShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                newAddress
            );

            return copy;
        }
        #endregion
    }
}
