using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{

    internal abstract partial class Shipment
    {

        //static field
        public static int TotalShipmentsCreated = 0;
        private string _description;

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }
        private decimal _weight;

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }

            }
        }
        private decimal _deliveryFee;

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }

            }
        }

        private string _trackingCode;
        public string TrackingCode
        {
            get { return _trackingCode; }
        }
        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost
        {
            get;
            
        }

        //static constructor 
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public Shipment(string TrackingCode)
        {
            _trackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
            //static field 
            TotalShipmentsCreated++;
        }

        public Shipment(string TrackingCode, decimal Weight, string Description, decimal DeliveryFee, DeliveryAddress Destination)
        {
            _trackingCode = TrackingCode;

            this.Weight = Weight;
            this.Description = Description;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;

            //static filed
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }

        }
        
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0 )
            {
                Weight = newWeight;
            }
        }

        public void UpdateWeight(decimal newWeight , decimal packingWeight)
        {
            if (newWeight > 0 &&packingWeight>0)
            {
                Weight = newWeight + packingWeight;
            }
        }

        public abstract void PrintShipment();
        //partial method 
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        //static method 
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        #region copying
        public abstract Shipment CopyShipment();
        #endregion

        #region shallowcopy
        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        #endregion

        #region DeepCopy
        public abstract Shipment DeepCopy();
        #endregion

    }
}
