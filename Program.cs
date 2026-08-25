namespace AssignmentOOP05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            //a) What happens when you assign one object variable to another object variable?
            //Ans-> reference is copied and 2 objects refere to the same reference[object]

            //b) Does assigning one object to another create a new object? Explain.
            //Ans-> no,when you assign one object to another the reference is copied and 2 object refer to the same reference[object]

            //c) What is the difference between copying an object and copying its reference?
            //Ans-> copying an object create new object with same data but copying its reference create new reference refere to same object
            #endregion

            #region Q2
            //a) What is a Shallow Copy?
            //Ans-> way that create new object and copied all value types fields,reference for reference type copied[copy top level object]

            //b) What is a Deep Copy?
            //Ans-> way that create new object and copy all nested objects

            //c) What happens to reference-type members when a Shallow Copy is created?
            //Ans-> only reference is copied not object

            //d) What happens to reference-type members when a Deep Copy is created?
            //Ans-> object is copied[independent copy]

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.
            //Ans-> when you need an independent copy of an object and need not to change original copy
            #endregion

            #region Q3
            //a) What is a static field, and how is it different from an instance field?
            //Ans-> static field belong to class ,Accessed using class name ,one copy shared by all objects,created once
            //instance field belong to object ,Accessed using object reference, each object has it is own copy,created for each object

            //b) What is a static method? Can a static method directly access instance members?
            //Ans->  to call it you need to take an object of a class , no because instance members belong to a specific object

            //c) What is a static constructor, and when is it executed?
            //Ans-> used to initialize static members of a class ,run once automatically before any static member is used

            //d) What is a static class? Can you create an object from a static class?
            //Ans-> contains only static members , no

            #endregion

            #region Q4
            //a) What is an Extension Method?
            //Ans-> method that let you add new method to existing type without modifying the original type

            //b) What keyword must be used in the first parameter of an extension method?
            //Ans-> this

            //c) Where must an extension method be declared?
            //Ans-> inside static class

            //d) Can an extension method access private members of the class it extends?
            //Ans-> no
            #endregion

            #region Q5
            //a) What is a Partial Class?
            //Ans-> allow you to split the definition of a class into multiple files

            //b) Why would a developer split one class into multiple files?
            //Ans-> to improve readability,code organization and maintainability

            //c) What is a Partial Method?
            //Ans-> a method declaration without an implementation 


            //d) What happens if a declared partial method has no implementation?
            //Ans-> the compiler will remove its declaration
            #endregion

            #region Q6
            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            StandardShipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Main Street", 10));

            Console.WriteLine("Standard Shipment Created");

            ExpressShipment shipment2 = new ExpressShipment("SH002", "Phone", 2, 50,
                new DeliveryAddress("Cairo", "Nasr City", 20), 40);

            Console.WriteLine("Express Shipment Created");

            InternationalShipment shipment3 = new InternationalShipment("SH003", "Package", 8, 180,
                new DeliveryAddress("Cairo", "Heliopolis", 30), "Germany", 40);

            Console.WriteLine("International Shipment Created");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment assignedShipment = shipment1;

            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine($"Same Object : {shipment1 == assignedShipment}");

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");

            Shipment shallowCopy = shipment1.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {shipment1.Destination == shallowCopy.Destination}");

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");

            shipment1.Destination.City = "Cairo";
            Shipment deepCopy = shipment1.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");

            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {shipment1.Destination == deepCopy.Destination}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());
            Console.WriteLine();

            Console.WriteLine($"SH001 Is Delivered : {shipment1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {shipment3.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            shipment2.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSeparator();
            DeliveryUtilities.PrintSystemTitle();
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            shipment3.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
            #endregion
        }
    }
}
