using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class InternationalShipment : Shipment
    {
        private string _destinationCountry;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set { _destinationCountry = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("value cannot be null") : value; }
        }


        private decimal _customsFee;

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set { _customsFee = value >= 0 ? value : throw new ArgumentException("value cannot be less than or equal 0"); }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal CustomsFee, string destinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.CustomsFee = CustomsFee;
            DestinationCountry = destinationCountry;
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report for International Shipment:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
        }

        public  override void PrintShipment()
        {
            Console.WriteLine("International Shipment Details:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
            Console.WriteLine(
                "Destination: " +
                Destination.GetFullAddress());
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
        }
    }
}
