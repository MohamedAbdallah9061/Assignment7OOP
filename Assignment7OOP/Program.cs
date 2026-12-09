using System.Security.AccessControl;
using static Assignment7OOP.Program;

namespace Assignment7OOP
{
    internal class Program
    {
        public struct DelliveryAddress
        {
            public string City { get; set; }
            public string Street { get; set; }
            public int BuildingNumber { get; set; }
            public DelliveryAddress(string city, string street, int buildingNumber)
            {
                this.City = city;
                this.Street = street;
                this.BuildingNumber = buildingNumber;
            }
            public String GetFullAddress()
            {
                return $"{BuildingNumber} {Street}, {City}";
            }

        }
      
        public class Shipment
        {
            //public string Description;
            //public double weight;
            //public decimal deliveryFee;

            // Any code outside the struct can directly access and modify these fields.
            //This allows invalid values, such as negative weight and negative delivery fees.
            //No control over how data is modified
            #region Q2
            private string? description;
            private double weight;
            private double deliveryFee;

            private string? trackingCode;

            private DelliveryAddress Destination;
            public string? TrackingCode
            {
                get { return trackingCode; }
                private set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        trackingCode = value;
                }
            }
            public string? Description
            {
                get { return description; }
                set
                {
                    if (!string.IsNullOrWhiteSpace(value))
                        description = value;
                }
            }

            public double Weight
            {
                get { return weight; }
                set
                {
                    if (value > 0)
                        weight = value;
                }
            }

            public double DeliveryFee
            {
                get { return deliveryFee; }
                private set
                {
                    if (value >= 0)
                        deliveryFee = value;
                }
            }
            public double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5); }
            }

            public override string ToString()
            {
                return $"Description: {Description}, Weight: {Weight}, Delivery Fee: {DeliveryFee}";
            }
            #endregion
            //public string Destination(DelliveryAddress address) {

            //    return $"Shipment will be delivered to: {address.GetFullAddress()}";

            //}
            public Shipment()
            {
                this.TrackingCode = "Unknown";
                this.description = "Unknown";
                this.weight = 1;
                this.deliveryFee = 50;
                this.Destination = default;
            }
            public Shipment(string trackingCode)
            {
                this.TrackingCode = trackingCode;
                this.description = "Unknown";
                this.weight = 1;
                this.deliveryFee = 50;
                this.Destination = default;
            }
            public Shipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
            {
                this.TrackingCode = trackingCode;
                this.Description = description;
                this.Weight = weight;
                this.DeliveryFee = deliveryFee;
                this.Destination = address;
            }

            public void updateDeliveryFee(double newFee)
            {
                if (newFee > 0)
                    DeliveryFee = newFee;
            }
            public void printShipmentDetails()
            {
                Console.WriteLine($"Tracking Code: {TrackingCode}");
                Console.WriteLine($"Description: {Description}");
                Console.WriteLine($"Weight: {Weight}");
                Console.WriteLine($"Delivery Fee: {DeliveryFee}");
                Console.WriteLine($"Estimated Cost: {EstimatedCost}");
                Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            }

        }

        public class StandardShipment : Shipment
        {
            public StandardShipment() : base()
            {
            }
            public StandardShipment(string trackingCode) : base(trackingCode)

            {
            }
            public StandardShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
                : base(trackingCode, description, weight, deliveryFee, address)
            {
            }
        }
        public class ExpressShipment : Shipment
        {
            private decimal extraFee;
            public decimal ExtraFee { get { return extraFee; } set { 
                    if(value >= 0) { 
                    extraFee = value; } }
                    }

            public double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + (double)ExtraFee; }
            }

            public ExpressShipment() : base()
            {
                this.ExtraFee = 0;
               
            }
            public ExpressShipment(string trackingCode ,decimal extraFee) : base(trackingCode)
            {
                this.extraFee = extraFee;
            }
            public ExpressShipment(decimal extraFee,string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address)
                : base(trackingCode, description, weight, deliveryFee, address)
            {
                this.extraFee=extraFee;
            }

        }
       
        public class InternationalShipment : Shipment
        {
            private string destinationCountry;
            private decimal customFee;
            public string DestinationCountry { get {
                   
                    return destinationCountry; 
                } 
                set {
                    if (string.IsNullOrEmpty(destinationCountry))
                    {
                        destinationCountry = value;
                    }
                   
                }
            }

            public decimal CustomFee { get { 
                    
                        return customFee;
                   
                } set {
                    if (customFee >= 0)
                        customFee = value;
                } }
            public InternationalShipment() : base()
            {
                this.customFee = 0;
                this.destinationCountry = "Unknown";
            }
            public InternationalShipment(string trackingCode, string destinationCountry) : base(trackingCode)
            {
                this.destinationCountry = destinationCountry;
            }
            public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, DelliveryAddress address, string destinationCountry, decimal customFee)
                : base(trackingCode, description, weight, deliveryFee, address)
            {
                this.destinationCountry = destinationCountry;
                this.customFee = customFee;
            }
            public double EstimatedCost
            {
                get { return DeliveryFee + (Weight * 5) + (double)customFee; }
            }

        }
        public class DeliveryCenter
        {
            private Shipment[] shipments;
            private int shipmentCount;
            private string centerName;

            public string CenterName
            {
                get { return centerName; }
                set {
                    if(!string.IsNullOrEmpty(value))
                    centerName = value; 
                }
            }


            public int ShipmentCount
            {
                get { return shipmentCount; }
            }
            public DeliveryCenter(int size)
            {
                if (size > 0 && size <= 20)
                {
                    this.shipmentCount = size;
                    this.shipments = new Shipment?[this.shipmentCount];

                }
                else
                {
                    throw new ArgumentException("Size must be between 1 and 20.");
                }


            }

            public DeliveryCenter()
            {


                this.shipmentCount = 20;
                this.shipments = new Shipment?[this.shipmentCount];




            }
            public Shipment? this[string trackingCode]
            {
                get
                {
                    if (shipments != null)
                    {
                        foreach (var shipment in shipments)
                        {
                            if (shipment != null && shipment.TrackingCode == trackingCode)
                            {
                                return shipment;
                            }
                        }
                    }
                    return default;
                }
            }
            public Shipment? this[int postion]
            {
                get
                {
                    if (shipments != null && postion >= 0 && postion < shipments.Length)
                    {
                        return shipments[postion];
                    }
                    return default;


                }
                set
                {
                    if (shipments != null && postion >= 0 && postion < shipments.Length)
                    {
                        shipments[postion] = value;
                        return;
                    }
                    return;
                }
            }

            public bool AddShipment(Shipment shipment)
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i] == null)
                    {
                        shipments[i] = shipment;
                        return true;
                    }
                }
                return false; // No empty slot found
            }
            public bool RemoveShipment(string trackingCode)
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                    {
                        shipments[i] = null;
                        return true;
                    }
                }
                return false; // Shipment with the given tracking code not found
            }
            public void PrintAllShipments()
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i] != null)
                    {
                        Console.WriteLine($"Shipment at position {i}:");
                        shipments[i]!.printShipmentDetails();
                    }
                }
            }
        }
        static void Main(string[] args)
        {
            #region  Q1
            //a)
            //class                                                      struct 

            //reference type                                              value type
            // doesn't support inheritance                             supports inheritance    
            //Usually allocated on the stack                            Allocated on the heap
            //                                                     (managed by garbage collection or reference counting). 

            //b)
            //Classes are more suitable for large applications because they support inheritance,
            //protect data through encapsulation, and pass references rather than copying large amounts of data.

            #endregion

            #region Q2
            //a) Shipment is the parent class.
            //b) Express Shipment is the child class.
            //c)    Tracking Code 
            //d)  it centralizes shared logic in one place,
            //making your codebase easier to maintain, less prone to bugs, and simpler to extend.

            #endregion

            #region Q3
            DelliveryAddress d1 = new DelliveryAddress("Los Angeles", "Sunset Blvd", 123);
            DelliveryAddress d2 = d1;
            Console.WriteLine(d1.GetFullAddress());
            d2.City = "San Francisco";
            d2.Street = "Market Street";
            d2.BuildingNumber = 2;
            Console.WriteLine(d2.GetFullAddress());
            #endregion

            #region practical question
            Console.WriteLine("Enter Center Name:");
            string centerName = Console.ReadLine() ?? "";
            DeliveryCenter center = new DeliveryCenter();
            center.CenterName = centerName;
            StandardShipment standardShipment;
            ExpressShipment expressShipment;
            InternationalShipment internationalShipment;
            int count = 3;
            while (count > 0)
            {
                Console.WriteLine("Enter shipment details:");
                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? "";
                Console.Write("Description: ");
                string description = Console.ReadLine() ?? "";
                Console.Write("Weight: ");
                double weight = Convert.ToDouble(Console.ReadLine());
                Console.Write("Delivery Fee: ");
                double deliveryFee = Convert.ToDouble(Console.ReadLine());
                Console.Write("Destination City: ");
                string city = Console.ReadLine() ?? "";
                Console.Write("Destination Street: ");
                string street = Console.ReadLine() ?? "";
                Console.Write("Destination Building Number: ");
                int buildingNumber = Convert.ToInt32(Console.ReadLine());

                DelliveryAddress address1 = new DelliveryAddress(city, street, buildingNumber);

                Console.WriteLine("choose the type of");
                Console.WriteLine("1-Standard");
                Console.WriteLine("2-Express");
                Console.WriteLine("3-International");
                string choose = Console.ReadLine() ?? "";
                bool success = false;
                if (choose == "1")
                {

                
                  standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, address1);
                   success= center.AddShipment(standardShipment);
                }
                else if (choose == "2")
                {
                    Console.WriteLine("Enter the Extra fee:");
                    decimal extraafee = Convert.ToDecimal(Console.ReadLine());
                    expressShipment = new ExpressShipment(extraafee, trackingCode, description, weight, deliveryFee, address1);
                     success = center.AddShipment(expressShipment);
                }
                else if (choose == "3")
                {
                    Console.WriteLine("Enter the Extra fee:");
                    decimal extrafee = Convert.ToDecimal(Console.ReadLine());
                    Console.WriteLine("Enter the DestinationCountry:");
                    string destination = Console.ReadLine()??"";
                    internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, address1,destination, extrafee);
                    success = center.AddShipment(internationalShipment);
                }

                if (success)
                {
                    Console.WriteLine("Shipment added successfully.");
                    count--;
                }
                else
                {
                    Console.WriteLine("Failed to add shipment. Delivery center is full.");
                    break;
                }

                



            }
            for (int i = 0; i < center.ShipmentCount; i++)
            {
                Shipment? shipmentAtPosition = center[i];
                if (center[i] != null)
                {
                    Console.WriteLine($"Shipment at position {i}:");
                    center[i]!.printShipmentDetails();
                }
                Console.WriteLine("---------------------------------------------------");
            }

            Console.WriteLine("Enter a Tracking Code to search for a shipment:");
            string? trackingCodeToSearch = Console.ReadLine() ?? "";

            if (center[trackingCodeToSearch] != null)
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} found:");
                center[trackingCodeToSearch]!.printShipmentDetails();
                Console.WriteLine("-------------------------------------------------");
            }
            else
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} not found.");
            }
            

            Console.WriteLine("Enter a Tracking Code to remove from a shipments:");
            string? trackingCodeToremove = Console.ReadLine() ?? "";
            if (center[trackingCodeToremove] != null)
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} found:");
                center.RemoveShipment(trackingCodeToremove);
            }
            else
            {
                Console.WriteLine($"Shipment with Tracking Code {trackingCodeToSearch} not found.");
            }
            for (int i = 0; i < center.ShipmentCount; i++)
            {
                Shipment? shipmentAtPosition = center[i];
                if (center[i] != null)
                {
                    Console.WriteLine($"Shipment at position {i}:");
                    center[i]!.printShipmentDetails();
                }
            }



            #endregion


        }
    }
}
