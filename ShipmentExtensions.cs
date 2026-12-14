using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal static  class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string shipmentType = shipment.GetType().Name;

            string status = ((ITrackable)shipment).GetTrackingStatus();

            return $"{shipment.TrackingCode} | {shipmentType} | {shipment.Weight} KG | {status}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            string status = ((ITrackable)shipment).GetTrackingStatus();

            return status == "Delivered";
        }
    }
}
