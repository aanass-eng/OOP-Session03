using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal class PrioritylnternationalShipment : InternationalShipment
    {
        public PrioritylnternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal CustomsFee, string destinationCountry) : base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, destinationCountry)
        {
        }
        public sealed override void GenerateCustomsReport()
        {
           Console.WriteLine("Priority International Shipment Customs Report:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee + " EGP");
            Console.WriteLine("Priority Handling: This shipment is prioritized for faster customs processing.");
        }
        }

    }

