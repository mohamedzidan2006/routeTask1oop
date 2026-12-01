using System;
using System.Collections.Generic;
using System.Text;

namespace routeTask1oop
{
  
        public struct Shipment
        {
            private string trackingCode;
            private string description;
            private double weight;
            private decimal deliveryFee;

            // الـ properties
            public string TrackingCode
            {
                get { return trackingCode; }
            }

            public string Description
            {
                get { return description; }
                set { if (!string.IsNullOrWhiteSpace(value)) description = value; }
            }

            public double Weight
            {
                get { return weight; }
                set { if (value > 0) weight = value; }
            }

            public decimal DeliveryFee
            {
                get { return deliveryFee; }
                private set { if (value > 0) deliveryFee = value; }
            }

            public Address Destination { get; set; }

            public decimal EstimatedCost
            {
                get { return DeliveryFee + (decimal)(Weight * 5); }
            }
            public Shipment(string trackingCode)
            {
                this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "UNKNOWN" : trackingCode;
                description = "Unknown";
                weight = 1;
                deliveryFee = 50;
                Destination = new Address("Unknown", "Unknown", 0);
            }
            public Shipment(string trackingCode, string description, double weight,
                            decimal deliveryFee, Address destination) : this(trackingCode)
            {
                Description = description;
                Weight = weight;
                DeliveryFee = deliveryFee;
                Destination = destination;
            }
            public void UpdateDeliveryFee(decimal newFee)
            {
                DeliveryFee = newFee;
            }

            public void PrintShipment()
            {
                Console.WriteLine("Tracking Code: " + TrackingCode);
                Console.WriteLine("Description: " + Description);
                Console.WriteLine("Weight: " + Weight + " KG");
                Console.WriteLine("Delivery Fee: " + DeliveryFee + " EGP");
                Console.WriteLine("Destination: " + Destination.GetFullAddress());
                Console.WriteLine("Estimated Cost: " + EstimatedCost + " EGP");
            }
        }
    }

