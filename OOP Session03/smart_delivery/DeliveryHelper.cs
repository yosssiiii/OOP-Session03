using System;

namespace OOP_Session03.smart_delivery
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment cannot be null.");
                return;
            }

            // Dynamic Binding: بينفذ الـ Override المناسب لنوع الأوبجكت الفعلي في الـ Runtime
            shipment.PrintShipment();
        }
    }
}