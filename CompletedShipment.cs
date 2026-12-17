using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{

    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(
            string TrackingCode,
            decimal Weight,
            string Description,
            decimal DeliveryFee,
            DeliveryAddress Destination
        ) : base(TrackingCode, Weight, Description, DeliveryFee, Destination)
        {
        }

        // EstimatedCost
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        // PrintShipment
        public override void PrintShipment()
        {
            Console.WriteLine($"Completed Shipment: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        // CopyShipment
        public override Shipment CopyShipment()
        {
            return new CompletedShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                Destination
            );
        }

        // DeepCopy
        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(
                Destination.Street,
                Destination.City,
                Destination.BuildingNumber
            );

            return new CompletedShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                newAddress
            );
        }
    }

}
