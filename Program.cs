using System.Net;
using System.Numerics;
using System.Timers;
using static System.Net.WebRequestMethods;

namespace oopAssiment2Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Object Copying 
            // a) Both variables will reference the same object in memory

            // b) No, assigning one object variable to another does not create a new object. It copies the reference, so both variables point to the same object in the heap

            //c) copying an object : creating a new object and assigning the values of the first object to it
            //copying a reference:means copying the reference, not the object itself. Both variables point to the same object in memory.    obj2=obj1

            #endregion

            #region Q2 Shallow Copy vs Deep Copy 
            // a) A shallow copy creates a new object and copies all the field values.
            //-Value types are copied with their actual values.
            //- Reference types are copied as references, so both objects share the same nested objects

            //b) Deep Copy: Creates a completely independent copy of an object, including all nested objects.


            //c)When a shallow copy is created, reference-type members are copied as references, so both objects point to the same nested object

            //d) Reference-type members are copied by creating new nested objects, so both objects are completely independent.

            //e) When creating a copy of a Student object, Deep Copy ensures that each student has independent data, so changes in one object do not affect the other

            #endregion

            #region Q3 Static Members 
            //a) A static field is shared by all objects of a class, while an instance field has a separate copy for each object.

            //b) A static method belongs to the class, not to a specific object. No, it cannot directly access instance members because they belong to objects

            //c)A static constructor is a parameterless constructor used to initialize static members. It is executed automatically once before the class is first used

            //d) A static class contains only static members. We cannot create an object from a static class. We access its members directly using the class name.
            #endregion

            #region Q4 Extension Methods 
            //a)Extension Method allows us to add new methods to an existing type without modifying its original code.
            //It is defined inside a static class, and the first parameter uses the this keyword to specify the type

            //b) this
            //c)An extension method must be declared inside a static class, and it must be a static method

            //d) No, an extension method cannot access private members of the class it extends.
            #endregion

            #region Q4  Partial Classes and Partial Methods 
            //a) Partial Class allows us to split a class definition into multiple files.All parts are combined into one class at compile time.

            //b) A developer may split one class into multiple files to organize the code, improve readability, and make it easier to maintain.

            //c) A Partial Method is a method declared in one part of a partial class and optionally implemented in another part of the same class.

            //d)  If a partial method has no implementation, the compiler removes its declaration and all calls to it during compilation, without generating an error.
            #endregion


            //1 copying 
            /*  DeliveryAddress desti = new DeliveryAddress(
                 "Tahrir Street", "Cairo", 10);
              Shipment shipment1 = new StandardShipment(
                         "SH001", 10m, "Standard Package", 50m, desti);


              Shipment shipment2 = shipment1;
              shipment2.Weight = 10;

              Console.WriteLine($"shipment1.Weight = {shipment1.Weight}");   // 10
              Console.WriteLine($"shipment2.Weight = {shipment2.Weight}");   // 10

              Shipment shipment3 = shipment1.CopyShipment();
              shipment3.Weight = 3;

              Console.WriteLine($"shipment1.Weight = {shipment1.Weight}");   // 10
              Console.WriteLine($"shipment3.Weight = {shipment3.Weight}");   // 3



              //2 shallow copy
              DeliveryAddress address = new DeliveryAddress("Nasr City", "Cairo", 10);

              Shipment shipment01 = new StandardShipment(
                  "SH001", 10m, "Package", 50m, address
              );

              Shipment shipment02 = shipment1.ShallowCopy();


              shipment02.Destination.City = "Giza";

              Console.WriteLine("Original Address: " + shipment1.Destination.City);
              Console.WriteLine("Copied Address: " + shipment2.Destination.City);

              Console.WriteLine(ReferenceEquals(shipment1, shipment2));
              Console.WriteLine(ReferenceEquals(shipment1.Destination, shipment2.Destination));

              //3 Deep copy

              Shipment original = new StandardShipment(
                    "SH001", 10m, "Package", 50m,
                 new DeliveryAddress("Nasr Street", "Cairo", 10)
                       );

              Shipment copied = original.DeepCopy();

              Console.WriteLine("Before change:");
              Console.WriteLine(original.Destination.City);
              Console.WriteLine(copied.Destination.City);

              copied.Destination.City = "Giza";

              Console.WriteLine("After changing copied address:");
              Console.WriteLine(original.Destination.City);
              Console.WriteLine(copied.Destination.City);

              Console.WriteLine(ReferenceEquals(
                  original.Destination,
                  copied.Destination
              ));

              //testing of static field 
              Console.WriteLine(Shipment.TotalShipmentsCreated);

              //static method calling 
              Console.WriteLine("Total Shipments Created : " + Shipment.GetTotalShipmentsCreated());

              // static class methods calling
              DeliveryUtilities.PrintSeparator();
              DeliveryUtilities.PrintSystemTitle();
              DeliveryUtilities.PrintSeparator();

              //8 extention method

              Console.WriteLine(shipment1.GetSummary());

              Console.WriteLine(shipment1.IsDelivered());

              //partial method call
              shipment1.UpdateTrackingStatus("Out For Delivery");*/


            ////////////////////////////////////////////////////////////////////
            Console.WriteLine("==========================================");
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            Console.WriteLine("==========================================");
            Console.WriteLine("Creating Shipments...");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            DeliveryAddress address1 = new DeliveryAddress("Street 1", "Cairo", 10);
            DeliveryAddress address2 = new DeliveryAddress("Street 2", "Giza", 20);
            DeliveryAddress address3 = new DeliveryAddress("Street 3", "Alex", 30);

            Shipment standard = new StandardShipment("SH001", 3m, "Standard", 50m, address1);
            Shipment express = new ExpressShipment("SH002", 2m, "Express", 60m, address2 ,500);
            Shipment international = new InternationalShipment("SH003", 8m, "International", 100m, address3, "Turky", 600);
            
            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine();

            Console.WriteLine("==========================================");
            Console.WriteLine("Object Copying");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            Shipment assignedShipment = standard;

            Console.WriteLine($"Original Shipment  : {standard.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {assignedShipment.TrackingCode}");

            Console.WriteLine();

            Console.WriteLine($"Same Object : {ReferenceEquals(standard, assignedShipment)}");

            // Shallow Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");

            Shipment shallowCopy = standard.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");

            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");

            shallowCopy.Destination.City = "Giza";

            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");

            Console.WriteLine();

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, shallowCopy.Destination)}");


            // Deep Copy
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");

            standard.Destination.City = "Cairo";

            Shipment deepCopy = standard.DeepCopy();

            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");

            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");

            deepCopy.Destination.City = "Giza";

            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {standard.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");

            Console.WriteLine();

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.Destination, deepCopy.Destination)}");

            Console.WriteLine("==========================================");
            Console.WriteLine("Extension Methods");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());

            Console.WriteLine();

            Console.WriteLine($"SH001 Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {international.IsDelivered()}");

            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            express.UpdateTrackingStatus("Out For Delivery");

            Console.WriteLine();
         

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine();

            Console.WriteLine("==========================================");
            Console.WriteLine("Partial Method");
            Console.WriteLine("==========================================");

            Console.WriteLine();

            international.UpdateTrackingStatus("Delivered");

            Console.WriteLine();

            Console.WriteLine("==========================================");
            Console.WriteLine("Assignment Completed");
            Console.WriteLine("==========================================");




        }
    }
}
