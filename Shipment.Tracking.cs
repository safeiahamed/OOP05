using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP05
{
    internal abstract partial class Shipment
    {
        protected string trackingStatus;
        public string GetTrackingStatus()
        {
            return trackingStatus;
        }
        public void UpdateTrackingStatus(string newStatus)
        {
            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }
        partial void OnTrackingStatusChanged(string newStatus);
    }
}

