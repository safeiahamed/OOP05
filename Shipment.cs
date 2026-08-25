using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP05
{
    internal abstract partial class Shipment:ITrackable
    {

        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;
        private static int TotalShipmentsCreated = 0;

        #region Property

        public string TrackingCode
        {
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;

            }
            get { return trackingCode; }

        }
        public string Description
        {
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;

            }
            get { return description; }

        }
        public decimal Weight
        {
            set { if (value > 0) weight = value; }
            get { return weight; }
        }
        public decimal DeliveryFee
        {
            private set
            {
                if (value > 0) deliveryFee = value;

            }
            get
            {
                return deliveryFee;
            }
        }
        public DeliveryAddress Destination
        {
            set { destination = value; }
            get { return destination; }

        }
        public abstract decimal EstimatedCost
        {
            get;
        }
        #endregion

        #region Constructor Overloading

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }
        public Shipment(string TrackingCode)
        {
            trackingCode = TrackingCode;
            description = "Unknown";
            weight = 1;
            deliveryFee = 50;
            destination = new DeliveryAddress("Cairo", "Nasr City", 10);
            TotalShipmentsCreated++;
        }

        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            this.trackingCode = trackingCode;
            this.description = description;
            this.weight = weight;
            this.deliveryFee = deliveryFee;
            this.destination = destination;
            TotalShipmentsCreated++;
        }

        #endregion

        #region Methods
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }

        public abstract void PrintShipment();

        public abstract Shipment CopyShipment();


        // Method Overloading
        public void UpdateWeight(decimal Weight)
        {
            weight = Weight;
        }

        public void UpdateWeight(decimal Weight, decimal ExtraPackingWeight)
        {
            weight = Weight + ExtraPackingWeight;
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)this.MemberwiseClone();
        }
        public abstract Shipment DeepCopy();
        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
        #endregion
    }
}
