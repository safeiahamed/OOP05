using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP05
{
    internal class StandardShipment : Shipment,ITrackable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            trackingStatus = "In Transit";
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Ready";
        //}

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------");
        }


        ////public override Shipment CopyShipment()
        ////{
        ////    return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee,
        ////        new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber)
        ////    );
        ////}
        ////public override Shipment DeepCopy()
        ////{
        ////    return new StandardShipment(TrackingCode, Description, Weight, DeliveryFee,
        ////        new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber));
        ////}
        ///
        public override Shipment CopyShipment()
        {
            StandardShipment copy = (StandardShipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        public override Shipment DeepCopy()
        {
            StandardShipment copy = (StandardShipment)this.MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }
    }
}
