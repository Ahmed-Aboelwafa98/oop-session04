using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_08
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
        public decimal ExtraFee { get; set; }
        public override decimal EstimatedCost => DeliveryFee + ExtraFee + Weight * 10;

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is out for delivery.";

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }
}
