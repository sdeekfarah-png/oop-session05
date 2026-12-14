using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal sealed class CompletedShipment  : Shipment
    {
        public CompletedShipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode , Weight,Description ,DeliveryFee,Destination)
        { }
    }
}
