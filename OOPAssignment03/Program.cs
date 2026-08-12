namespace OOPAssignment03
{
    internal class Program
    {
        static void Main()
        {
            #region Question01
            //Q1 Overloading, Overriding, and Binding
            /*a) What is the difference between Method Overloading and Method Overriding?
                    Method Overloading -> It means the same method name but different parameters
                                          and it will be inside the same class.

                    Method Overriding  -> It means the Child class changes the behavior of a method
                                          that inherited from the Parent class.
            */
            /*b) What is the difference between Static Binding and Dynamic Binding?
                    Static Binding -> This means specifying the method that will be executed at Compile Time.
                    Dynamic Binding-> This means specifying the method that will be executed at runtime based on the object.
            */
            #endregion
            #region Question02
            //Q2 Sealed Classes and Methods
            /* a) What is the purpose of the sealed keyword when applied to a class?
                      No other class is allowed to inherit from it.
            */
            /*b) What is the difference between a sealed class and a sealed method?
                    sealed class -> It prevents the inheritance of the entire class.
                    sealed method-> It can be inherited, but it prevents the method from being override
                                    only in the Child class.
             */
            /*c) Can a sealed method be overridden? Why?
                    It cannot be override.
                    Why? Because the word "sealed" means
                        that it locks the method against any further overriding in the classes that follow it.            
            */
            #endregion

            Driver driver = new Driver()
            {
                DriverId = 13848203,
                FullName = "Mohamed Asker",
                PhoneNumber = "01025091878"
            };

            Console.WriteLine("Enter Delivery Center Name: ");
            DeliveryCenter center = new(20, Console.ReadLine());

            center.Driver = driver;
           
            DeliveryAddress deliveryAddress1 = new("Naser", "Abas", 12);
            StandardShipment standardShipment = new("aa_11", "Phon", 0.250, 60, deliveryAddress1);

            DeliveryAddress deliveryAddress2 = new("Alex", "halawlaw", 15);
            ExpressShipment expressShipment = new("bb_22", "laptop", 4, 80, deliveryAddress2, 30);

            DeliveryAddress deliveryAddress3 = new("Geza", "Haram", 9);
            InternationalShipment internationalShipment = new("cc_33", "Screen", 9, 110, deliveryAddress3, "Germany", 100);



            if (center.AddShipment(standardShipment))
                Console.WriteLine("\nShipment added successfullu.");

            if (center.AddShipment(expressShipment))
                Console.WriteLine("Shipment added successfullu.");

            if (center.AddShipment(internationalShipment))
                Console.WriteLine("Shipment added successfullu.\n");

            Console.WriteLine("=========================================");
            Console.WriteLine($"Delivery Center : {center.CenterName}");
            Console.WriteLine("=========================================");

            center.PrintAllShipments();

            Console.WriteLine(" ===================================================");
            Console.WriteLine("* Print Shipment Details from DeliveryHelper Class *");
            Console.WriteLine(" ===================================================");

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            DeliveryHelper.PrintShipmentDetails(expressShipment);
            DeliveryHelper.PrintShipmentDetails(internationalShipment);

            center[1].UpdateWeight(14);
            center[2].UpdateWeight(7,5);



            Shipment[] shipment=
            {
                standardShipment,
                expressShipment,
                internationalShipment
            };

            Console.WriteLine(" ========================");
            Console.WriteLine("* Print Shipments Array *");
            Console.WriteLine(" ========================");

            foreach (Shipment s in shipment)
            {
                s.PrintShipment();
            }
            
        }
    }
}
