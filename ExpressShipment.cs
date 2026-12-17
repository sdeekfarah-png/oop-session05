using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class ExpressShipment: Shipment , ITrackable ,IInsurable
    {
        private decimal _ExtraFee;
        public decimal ExtraFee
        {
            set
            {
                if(value >=0) 
                    _ExtraFee = value;
            }

            get { return _ExtraFee; }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("ExpressShipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
            Console.WriteLine($"Extra Fee :{ExtraFee}");
        }

        public ExpressShipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination ,decimal _ExtraFee) : base(TrackingCode, Weight, Description, DeliveryFee, Destination)
        {
            this.ExtraFee = _ExtraFee;
        }

        public string GetTrackingStatus()
        {
            return "Shipment SH003 has been Delivered";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        #region Copy
        public override Shipment CopyShipment()
        {
            Shipment copy = new ExpressShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                Destination ,
                ExtraFee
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

            Shipment copy = new ExpressShipment(
                TrackingCode,
                Weight,
                Description,
                DeliveryFee,
                newAddress,
                ExtraFee
            );

            return copy;
        }
        #endregion

    }
}
