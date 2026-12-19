using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class Shipment
    {
        protected string _trackingCode;
        protected string _description;
        protected decimal _weight;
        protected decimal _deliveryFee;
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode
        {
            get
            {
                return _trackingCode;
            }

            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }


        public string Description
        {
            get
            {
                return _description;
            }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
                else throw new ArgumentException("Description cannot be null");
            }
        }

        public void updateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                _weight = newWeight;
            }
            else
            {
                throw new ArgumentException("Weight must be greater than 0");
            }
        }

        public void updateWeight(decimal newWeight , decimal packageWeight)
        {
            if (newWeight > 0 && packageWeight > 0)
            {
                _weight = newWeight + packageWeight;
            }
            else
            {
                throw new ArgumentException("Weight must be greater than 0");
            }
        }


        public decimal Weight 
        {
            get
            {
                return _weight;
            }

            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public virtual decimal DeliveryFee
        {
            get
            {
                return _deliveryFee;
            }

            protected set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }



        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }
        public Shipment(string TrackingCode)
        {
            this.TrackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1.0m;
            DeliveryFee = 50.0m;
            Destination = new DeliveryAddress();
        }
        public Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) : this(TrackingCode)
        {
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.Destination = Destination;
        }




        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }


        public virtual void PrintShipment()
        {
            Console.WriteLine("shipment Details:");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Description: " + Description);
            Console.WriteLine("Weight: " + Weight + " KG");
            Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");

            Console.WriteLine(
                "Destination: " +
                Destination.GetFullAddress());

            Console.WriteLine(
                "Estimated Cost: " +
                EstimatedCost + " EGP");
        }
    }

}
