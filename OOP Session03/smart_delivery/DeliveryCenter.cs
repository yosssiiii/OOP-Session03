
using System;

namespace OOP_Session03.smart_delivery
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public Driver Driver { get; set; }

        public DeliveryCenter(int capacity)
        {
            shipments = new Shipment[capacity];
            count = 0;
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= shipments.Length)
                return false;

            shipments[count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[--count] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("Delivery Center");
            Console.WriteLine($"Driver: {(Driver != null ? Driver.FullName : "No Driver Assigned")}");
            Console.WriteLine();

            for (int i = 0; i < count; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine();
            }
        }
    }
}