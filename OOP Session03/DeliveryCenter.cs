using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session03
{
    public class DeliveryCenter()
    {
        private Shipment[] s1 = new Shipment[10];

        public Driver driver { get; set; }

        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= s1.Length)

                    throw new IndexOutOfRangeException("Index is out of range");

                return s1[index];
            }
            set
            {
                if (index < 0 || index >= s1.Length)

                    throw new IndexOutOfRangeException("Index is out of range");

                s1[index] = value;

            }
        }
        public Shipment this[string? index]
        {
            get
            {
                for (int i = 0; i < s1.Length; i++)
                {
                    if (s1[i] != null && s1[i].TrackingCode == index)
                    {
                        return s1[i];
                    }
                }
                throw new ArgumentException("Shipment with the specified tracking code not found");
            }
        }

        private string? _centerName;


       

        public bool AddShipment(Shipment shipment)
        {

            for (int i = 0; i < s1.Length; i++)
            {
                if (s1[i] == null)
                {
                    s1[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(Shipment shipment)
        {
            for (int i = 0; i < s1.Length; i++)
            {
                if (s1[i].TrackingCode == shipment.TrackingCode)
                {
                    s1[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < s1.Length; i++)
            {
                if (s1[i] != null)
                {
                    s1[i].PrintShipment();
                }
            }
        }

    }
}
