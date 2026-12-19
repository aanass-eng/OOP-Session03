using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class ExpressShipment : Shipment
    {
        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
         
            this.ExtraFee = ExtraFee;
        }

        private decimal _ExtraFee;

        public decimal ExtraFee
        {
            get { return _ExtraFee; }
            set { _ExtraFee = value >= 0 ? value : throw new ArgumentException("value cannot be less than or equal 0"); }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment Details:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Extra Fee: " + ExtraFee + " EGP");
            Console.WriteLine(
                "Destination: " +
                Destination.GetFullAddress());
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");

        }

    }
}
