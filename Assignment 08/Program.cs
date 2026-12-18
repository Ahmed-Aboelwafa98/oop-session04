namespace Assignment_08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01
            //a) What is Abstraction in Object-Oriented Programming?
            //Abstraction is a fundamental concept in OOP that allows developers to hide the complex implementation details of a class or object and expose only the essential features and behaviors.
            //b) Why is abstraction considered one of the four pillars of OOP?
            //because it promotes modularity, reusability, and maintainability of code. By focusing on the essential features and behaviors of an object, developers can create more flexible and adaptable software systems.
            #endregion
            #region Question 02
            //a) What is the difference between an Abstract Class and an Interface?
            //An abstract class can have both abstract and concrete methods, while an interface can only have abstract methods. An abstract class can also have fields and constructors, while an interface cannot.
            //b) When would you choose an Interface instead of an Abstract Class?
            //You would choose an interface when you want to define a contract that multiple classes can implement, regardless of their inheritance hierarchy. Interfaces are also useful when you want to achieve multiple inheritance in C#.
            //c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //No, a class cannot inherit from multiple abstract classes in C#. However, a class can implement multiple interfaces, allowing it to inherit behavior from multiple sources.
            #endregion
            #region Question 08
            standardShipment standar = new standardShipment("SH001", "Standard Shipment", 5.0m, 10.0m, new DeliveryAddress("123 Main St", "Cityville", 123));
            ExpressShipment express = new ExpressShipment("SH002", "Express Shipment", 2.0m, 20.0m, new DeliveryAddress("456 Elm St", "Townsville", 456));
            internationalShipment international = new internationalShipment("SH003", "International Shipment", 3.0m, 30.0m, new DeliveryAddress("789 Oak St", "Villageville", 789));

            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.AddShipment(standar);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);

            deliveryCenter.PrintAllShipments();
            deliveryCenter.PrintTrackingStatuses();


            ITrackable[] trackables = { standar, express, international };
            foreach (ITrackable t in trackables)
            Console.WriteLine(t.GetTrackingStatus());

            IInsurable[] insurables = { standar, express, international };
            foreach (IInsurable i in insurables)
           Console.WriteLine(i.CalculateInsurance());
            #endregion
        }
    }
}
