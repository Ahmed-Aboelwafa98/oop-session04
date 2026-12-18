using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_08
{
    internal class DeliveryReport
    {
        public void PrintShipment(ITrackable Shipment) 
        {
            Console.WriteLine(Shipment.GetTrackingStatus());
        }

        public void PrintInsurance(IInsurable Shipment)
        {
            string name = Shipment switch
            {
                standardShipment => "standard Shipment",
                ExpressShipment => "Express Shipment",
                internationalShipment => "International Shipment",
                _ => "Shipment"
            };
            Console.WriteLine($"{name} Insurance : {Shipment.CalculateInsurance()} EGP");
        }
       }
}
