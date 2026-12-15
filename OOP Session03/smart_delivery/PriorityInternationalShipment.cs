
using System;

namespace OOP_Session03.smart_delivery
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customsFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, destination)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY Customs Report - Fast Track] Tracking: {TrackingCode} | Country: {DestinationCountry} | Customs Fee: {CustomsFee} EGP");
        }
    }

}