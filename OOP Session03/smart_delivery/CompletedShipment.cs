
using System;

namespace OOP_Session03.smart_delivery
{
    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletedDate { get; set; }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completedDate)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletedDate = completedDate;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment (Archived)");
            base.PrintShipment();
            Console.WriteLine($"Completed Date     : {CompletedDate:yyyy-MM-dd}");
        }
    }

}