using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_08
{
    internal class internationalShipment : Shipment, ITrackable, IInsurable
    {
        public internationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public decimal CustomsFee { get; set; }
        public override decimal EstimatedCost => DeliveryFee + CustomsFee + Weight * 19;

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} has been Delivered.";

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
            Console.WriteLine($"Customs Fee : {CustomsFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");

        }
    }
}
