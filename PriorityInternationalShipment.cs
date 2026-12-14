using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string TrackingCode, decimal Weight, string Description,decimal DeliveryFee,DeliveryAddress Destination,string DestinationCountry,
    decimal CustomsFee) :base(TrackingCode, Weight, Description,DeliveryFee,Destination,DestinationCountry,CustomsFee)
     
        { }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority International Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine("Priority Handling: Yes");
        }
    }
    }
