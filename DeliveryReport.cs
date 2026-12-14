using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class DeliveryReport
    {
        
        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine($"Shipment Traking Status : {shipment.GetTrackingStatus}");
        }
        public void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"nsurance cost of a shipment : {shipment.CalculateInsurance}");
        }
    }
}
