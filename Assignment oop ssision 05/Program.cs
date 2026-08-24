
//using Assignment_oop_5;
//using System.ComponentModel;
//using System.Reflection.Metadata;
//using static System.Net.WebRequestMethods;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace Assignmint_oop_05
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            //#region Q1
////            a) What happens when you assign one object variable to another object variable?

////When you assign one object variable to another, both variables refer to the same object in memory.

////b) Does assigning one object to another create a new object? Explain.

////No.Assigning one object variable to another does not create a new object.It only copies the reference to the existing object.

////c) What is the difference between copying an object and copying its reference?

////Copying an object creates a separate object with its own data, while copying a reference makes two variables point to the same object.


////            //    #endregion

////            //#region Q2
////            a) What is a Shallow Copy?

////A Shallow Copy creates a new object, but its reference - type members still refer to the same objects as the original object.

////b) What is a Deep Copy?

////A Deep Copy creates a new object and also creates separate copies of its reference-type members.

////c) What happens to reference-type members when a Shallow Copy is created?

////The reference - type members are copied as references, so the original and copied objects share the same referenced objects.

////d) What happens to reference-type members when a Deep Copy is created?

////New separate objects are created for the reference-type members, so the original and copied objects do not share them.

////e) Give one situation where Deep Copy would be safer than Shallow Copy.

////Deep Copy would be safer when modifying the copied object must not affect the original object, such as copying a shipment with its DeliveryAddress.


////            //    #endregion
////            //#region Q3

////                a) What is a static field, and how is it different from an instance field ?

////A static field belongs to the class itself and is shared by all objects of that class. An instance field belongs to a specific object, so each object has its own value.

////b) What is a static method? Can a static method directly access instance members?

////A static method belongs to the class rather than a specific object. A static method cannot directly access instance members because it does not belong to a specific object.

////c) What is a static constructor, and when is it executed?

////A static constructor is used to initialize static members.It is executed automatically once before the class is first used.

////d) What is a static class? Can you create an object from a static class?

////A static class is a class that contains only static members.No, you cannot create an object from a static class.

////            //    #endregion
////            //#region Q4

////            a) What is an Extension Method?

////An Extension Method is a method that allows you to add new functionality to an existing type without modifying its original source code.

////b) What keyword must be used in the first parameter of an extension method?

////The this keyword must be used in the first parameter of an extension method.

////c) Where must an extension method be declared?

////An extension method must be declared inside a static class.

////d) Can an extension method access private members of the class it extends?

////No.An extension method cannot directly access private members of the class it extends.

////            //    #endregion
////        #region Q5
////            a) What is a Partial Class?

////A Partial Class is a class that can be divided into multiple files.All parts are combined by the compiler into one class.

////b) Why would a developer split one class into multiple files?

////A developer may split a class into multiple files to organize the code, make it easier to maintain, and separate different responsibilities.

////c) What is a Partial Method?

////A Partial Method is a method that can be declared in one part of a partial class and implemented in another part of the same class.

////d) What happens if a declared partial method has no implementation?

////If a partial method has no implementation, its declaration is removed by the compiler and it has no effect on the program.
////        #endregion



//            Console.Write("Enter Delivery Center Name: ");
//            string centerName = Console.ReadLine();

//            DeliveryCenter center = new DeliveryCenter(centerName);

//            DeliveryAddress addr = new DeliveryAddress { City = "Cairo", Strreet = "Tahrir", Building = "10" };

//            center.AddShipment(new StandarShipment("SH001", "Laptop", 3, 80, addr));
//            center.AddShipment(new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30));
//            center.AddShipment(new InternationalShipment("SH003", "Television", 8, 120, addr, "Germany", 100));

//            center.PrintAllShipment();

//            Console.Write("\nEnter Tracking Code to Remove: ");
//            string codeToRemove = Console.ReadLine();

//            if (center.RemoveShipment(codeToRemove))
//            {
//                Console.WriteLine("\nShipment Removed Successfully.\n");
//            }

//            center.PrintAllShipment();

//            Console.WriteLine("==================================");
//            Console.WriteLine("Testing sealed class & sealed Method...\n");

//            CompletedShipment completed = new CompletedShipment("SH999", "Delivered package", 4.50m, 50m, addr, DateTime.Now);
//            Console.WriteLine($"Completed Shipment Created for Date : {completed.compeletDate.ToShortDateString()}");

//            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH004", "Express tv", 10, 150, addr, "France", 120);
//            priority.GenerateCustomsReport();


//            Console.WriteLine("\n==================================");
//            Console.WriteLine("Testing ITrackable & IInsurable Interfaces\n");


//            ITrackable[] trackableShipments = {
//                new StandarShipment("SH001", "Laptop", 3, 80, addr),
//                new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30),
//                new InternationalShipment("SH003", "Television", 8, 120, addr, "Germany", 100)
//            };

//            Console.WriteLine("--- Tracking Statuses ---");
//            foreach (var item in trackableShipments)
//            {
//                DeliveryReport.PrintSiipment(item);
//            }

//            IInsurable[] insurableShipments = {
//                new StandarShipment("SH001", "Laptop", 3, 80, addr),
//                new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30),
//                new InternationalShipment("SH003", "Television", 8, 120, addr, "Germany", 100)
//            };

//            Console.WriteLine("\n--- Insurance Calculations ---");
//            foreach (var item in insurableShipments)
//            {
//                DeliveryReport.PrintSiipment(item);
//            }
//            DeliveryUtillities.PrintSystemTitle();
//            DeliveryUtillities.PrintSeparator();

            
//            DeliveryAddress address = new DeliveryAddress
//            {
//                City = "Cairo",
//                Strreet = "El-Tahrir",
//                Building = "10"
//            };

//            StandarShipment original = new StandarShipment("SH101", "Electronics", 2.5m, 50m, address);

//            Console.WriteLine("--- Original Shipment ---");
//            original.PrintShipment();
//            DeliveryUtillities.PrintSeparator();

            
//            StandarShipment shallowCopy = (StandarShipment)original.ShallowCaping();
//            Console.WriteLine("--- Shallow Copy ---");
//            shallowCopy.PrintShipment();
//            DeliveryUtillities.PrintSeparator();

            
//            StandarShipment deepCopy = (StandarShipment)original.DeepCaping();
//            deepCopy.Destination = new DeliveryAddress
//            {
//                City = "Alexandria",
//                Strreet = "Corniche",
//                Building = "5"
//            };

//            Console.WriteLine("--- Deep Copy (After Address Change) ---");
//            deepCopy.PrintShipment();
//            DeliveryUtillities.PrintSeparator();

//            Console.WriteLine("--- Original Shipment (After Deep Copy Change) ---");
//            original.PrintShipment();
//            DeliveryUtillities.PrintSeparator();

           
//            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentCreated()}");
//            DeliveryUtillities.PrintSeparator();

           
//            Console.WriteLine(original.GetSummary());
//            Console.WriteLine($"Is Original Delivered? {original.IsDelveres()}");
//        }
//    }
//}
