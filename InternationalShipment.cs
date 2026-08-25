using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentOOP05
{
    internal class InternationalShipment : Shipment,ITrackable
    {
        private string destinationCountry;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }

            }
        }

        private decimal customsFee;

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }

            }
        }




        #region Contructor
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string DestinationCountry, decimal CustomsFee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            destinationCountry = DestinationCountry;
            customsFee = CustomsFee;
            trackingStatus = "Delivered";

        }
        #endregion

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code       : {TrackingCode}");
            Console.WriteLine($"Destination Country : {DestinationCountry}");
            Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
            Console.WriteLine();
            Console.WriteLine("=============================================");
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("International Customs Report");
        }

        //public string GetTrackingStatus()
        //{
        //    return $"Shipment {TrackingCode} has been Delivered";
        //}

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
        public override Shipment CopyShipment()
        {
            return new InternationalShipment(TrackingCode, Description,Weight,DeliveryFee,
                new DeliveryAddress(Destination.City, Destination.Street,Destination.BuildingNumber),DestinationCountry,CustomsFee);
        }
        public override Shipment DeepCopy()
        {
            return new InternationalShipment(TrackingCode, Description, Weight, DeliveryFee,
                new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber),
                DestinationCountry, CustomsFee);
        }
    }
}
