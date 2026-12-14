using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal class DeliveryCenter
    {
        //new

        public Driver Driver { get; set; }
        public string CenterName { get; set; }

        private Shipment[] _shipments = new Shipment[20];

        public DeliveryCenter()
        {
            _shipments = new Shipment[20];
        }

        
        private Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    return _shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        
        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in _shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null &&
                    _shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < _shipments.Length - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_shipments.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    _shipments[i].PrintShipment();
                    
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (ITrackable t in _shipments)
            {
                if (t != null)
                {
                    Console.WriteLine(t.GetTrackingStatus());
                }
            }
        }

        public void PrintInsuranceCosts()
        {
            foreach (IInsurable i in _shipments)
            {
                if (i != null)
                {
                    Console.WriteLine($"Insurance Cost: {i.CalculateInsurance()}");
                }
            }
        }
    }
}
