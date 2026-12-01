namespace routeTask1oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryCenter center = new DeliveryCenter();


            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine("Enter Shipment " + i + " Data");

                Console.Write("Tracking Code: ");
                string code = Console.ReadLine();
                Console.Write("Description: ");
                string desc = Console.ReadLine();
                Console.Write("Weight: ");
                double weight = double.Parse(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                decimal fee = decimal.Parse(Console.ReadLine());
                Console.Write("City: ");
                string city = Console.ReadLine();
                Console.Write("Street: ");
                string street = Console.ReadLine();
                Console.Write("Building Number: ");
                int building = int.Parse(Console.ReadLine() ?? "");

                Address address = new Address(city, street, building);
                Shipment shipment = new Shipment(code, desc, weight, fee, address);

                if (center.AddShipment(shipment))
                    Console.WriteLine("\nShipment added successfully.\n");
                else
                    Console.WriteLine("\nDelivery center is full.\n");
            }

            // طباعة الشحنات بالـ integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
                Console.WriteLine();
            }

            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine();
            if (searchCode != null)
            {
                Shipment found = center[searchCode];

                if (found.TrackingCode != null)
                    Console.WriteLine("Shipment found: " + found.TrackingCode + " - " + found.Description);
                else
                    Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine("\n--- Struct Copy Test ---");
            Address original = new Address("Cairo", "Tahrir Street", 15);
           Address copy = original;
            copy.Street = "Makram Bend Street";
            copy.BuildingNumber = 20;

            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());
        }
    }
    
}
