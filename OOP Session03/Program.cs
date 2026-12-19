namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            // a) What is the difference between Method Overloading and Method Overriding?

            // Method Overloading allows multiple methods with the same name but different parameters within the same class or a derived class.

            // Method Overriding is implemented in a child class that inherits from a base class containing a virtual or abstract method.
            // It allows the child class to provide a different implementation of that method to suit its specific needs.

            // b) What is the difference between Static Binding and Dynamic Binding?

            // Static Binding occurs at compile time, where the method to be called is determined based on the reference type of the object.
            // It is associated with method overloading and early binding.

            // Dynamic Binding occurs at runtime, where the method to be called is determined based on the actual object type.
            // It is associated with method overriding and late binding.

            #endregion

            #region q2

            //a) What is the purpose of the sealed keyword when applied to a class?
            // The sealed keyword is used to prevent a class from being inherited.

            // b) What is the difference between a sealed class and a sealed method?
            // A sealed class cannot be inherited by any other class,
            // while a sealed method can be overridden in a derived class but cannot be further overridden in any subclass.

            //c) Can a sealed method be overridden? Why?
            // No, a sealed method cannot be overridden because it is marked as final and cannot be further modified in any subclass.

            #endregion

            Driver driver= new Driver() {
                DriverId = 1,
                FullName = "Ahmed Mohamed",
                PhoneNumber = 1234567890
            };

            DeliveryCenter center = new DeliveryCenter();

            center.driver = driver;

            StandardShipment stSH01 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("NewYork", "Cityville", 12345));

            ExpressShipment exSH01 = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Los Angeles", "Hollywood", 67890), 30);

            InternationalShipment inSH01 = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("London", "UK", 54321), 100, "Germany");

            stSH01.PrintShipment();
            exSH01.PrintShipment();
            inSH01.PrintShipment();

            DeliveryHelper.PrintShipmentDetails(stSH01);
            DeliveryHelper.PrintShipmentDetails(exSH01);
            DeliveryHelper.PrintShipmentDetails(inSH01);

            Console.WriteLine($"Original Weight for Standard Shipment: {stSH01.Weight} KG");

            stSH01.updateWeight(5);

            Console.WriteLine($"Updated Weight for Standard Shipment: {stSH01.Weight} KG");


            stSH01.updateWeight(5m,0.5m);

            Console.WriteLine($"Updated Weight After Packing for Standard Shipment: {stSH01.Weight} KG");

            Shipment[] shipments = new Shipment[]
            {
                new StandardShipment("A9F22", "STSH09", 10.8m, 50, new DeliveryAddress("NewYork", "Cityville", 369)),
                new ExpressShipment("B9G98", "EXSH08", 15.5m, 75.9m, new DeliveryAddress("Los Angeles", "Hollywood", 657), 2.3m),
                new InternationalShipment("C1H784", "INSH023", 20.2m, 100.5m, new DeliveryAddress("London", "UK", 67), 15.0m, "United Kingdom")
        };
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
                
            }


        }
    }
}
