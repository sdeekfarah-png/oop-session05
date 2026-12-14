using System;
using System.Collections.Generic;
using System.Text;

namespace oopAssiment2Demo
{
    internal abstract partial class Shipment
    {
        // Tracking Field
        private string _trackingStatus = "Pending";

       
        public string TrackingStatus
        {
            get { return _trackingStatus; }
            private set { _trackingStatus = value; }
        }

        
        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        //partial method
        partial void OnTrackingStatusChanged(string newStatus);
        public void UpdateTrackingStatus(string newStatus)
        {
            if (!string.IsNullOrWhiteSpace(newStatus))
            {
                TrackingStatus = newStatus;
                OnTrackingStatusChanged(newStatus);
            }
        }
    }
}
