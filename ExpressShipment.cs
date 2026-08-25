using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP05
{
    internal class ExpressShipment : Shipment,ITrackable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                {
                    extraFee = value;
                }
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extrafee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            extraFee = extrafee;
            trackingStatus = "Out for Delivery";

        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine();
            Console.WriteLine("---------------------------------------------");
        }

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} is Out for Delivery";
        //}

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
        public override Shipment CopyShipment()
        {
            return new ExpressShipment(TrackingCode, Description,Weight,DeliveryFee,
                new DeliveryAddress(Destination.City,Destination.Street,Destination.BuildingNumber), ExtraFee);
        }
        public override Shipment DeepCopy()
        {
            return new ExpressShipment(TrackingCode, Description, Weight, DeliveryFee,
                new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber), ExtraFee);
        }
    }
}
