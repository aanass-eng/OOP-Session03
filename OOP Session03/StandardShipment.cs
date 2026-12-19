using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment Details:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");

            Console.WriteLine(
                "Destination: " +
                Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}
