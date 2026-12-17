using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class InternationalShipment:Shipment , ITrackable , IInsurable
    {
        private string _destinationCountry;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
               
            }
        }
        private decimal _customsFee;

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
                
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) +CustomsFee;
            }
        }

        public InternationalShipment( string TrackingCode, decimal Weight,string Description, decimal DeliveryFee,  DeliveryAddress Destination, string DestinationCountry,  decimal CustomsFee)
    : base(TrackingCode, Weight, Description, DeliveryFee, Destination)
        {
            this.DestinationCountry = DestinationCountry;
            this.CustomsFee = CustomsFee;
        }



        public override void PrintShipment()
        {
            Console.WriteLine("InternationalShipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"CustomsFee :{CustomsFee}");
            Console.WriteLine($"Destination Country {DestinationCountry}");
        }




        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }

        public string GetTrackingStatus()
        {
            return "Shipment SH002 is Out for Delivery.";
        }
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        #region Copy
        public override Shipment CopyShipment()
        {
            Shipment copy = new InternationalShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                Destination,
                DestinationCountry,
                CustomsFee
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

            Shipment copy = new InternationalShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                newAddress,
                DestinationCountry,
                CustomsFee
            );

            return copy;
        }
        #endregion

    }



}
