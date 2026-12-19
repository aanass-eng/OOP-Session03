using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            
        }
    }
}
