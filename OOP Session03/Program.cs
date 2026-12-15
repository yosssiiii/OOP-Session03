using OOP_Session03.smart_delivery;

namespace OOP_Session03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1

            /*
            a) What is the difference between Method Overloading and Method Overriding?
            -------------------------------------------------------------------------------
            1. Method Overloading (Compile-Time Polymorphism):
               - Occurs within the same class (or between base and derived classes).
               - Methods share the same name but MUST have different parameter lists
                 (different number, type, or order of parameters).
               - Return type alone is not enough to overload a method.
               - Does NOT require inheritance or special keywords (virtual/override).
               - Resolved at compile time (Static Binding).

            2. Method Overriding (Run-Time Polymorphism):
               - Occurs strictly between a Base class and a Derived class (requires inheritance).
               - Methods MUST have the exact same signature (same name, parameters, and return type).
               - Requires the 'virtual' (or 'abstract') keyword in the base class, and the
                 'override' keyword in the derived class.
               - Allows a child class to provide its own specific implementation of a base method.
               - Resolved at runtime (Dynamic Binding).



            b) What is the difference between Static Binding and Dynamic Binding?
            -------------------------------------------------------------------------------
            1. Static Binding (Early Binding):
               - The compiler resolves which method to call at COMPILE TIME.
               - Binding is based on the reference (declared) type, not the actual object type.
               - Examples: Method Overloading, static methods, private methods, and method hiding ('new').
               - Advantage: Slightly better performance since the decision is already made before running.

            2. Dynamic Binding (Late Binding):
               - The CLR resolves which method to call at RUNTIME.
               - Binding is based on the actual object type stored in memory (Heap).
               - Examples: Virtual methods overridden with 'override', abstract methods, and interface calls.
               - Advantage: Enables true runtime polymorphism and flexible, extensible code.
            */

            #endregion
            #region question 2
            /*
            
            a) What is the purpose of the sealed keyword when applied to a class?
            -------------------------------------------------------------------------------
            - When applied to a class `sealed` keyword prevents any other class from inheriting from it.
            - Purpose:
              1. Design & Security: Protects the class's logic and prevents unintended 
                 modifications or extensions through inheritance (similar to built-in C# 
                 classes like `string`).
              2. Freezing the Hierarchy: Marks the end of an inheritance chain when a class 
                 represents a final, complete concept.
              3. Performance: Allows the CLR/JIT compiler to optimize method calls since it 
                 knows no derived classes exist.
          
            b) What is the difference between a sealed class and a sealed method?
            -------------------------------------------------------------------------------
            1. Sealed Class:
               - Applied at the CLASS level (`sealed class X`).
               - Blocks inheritance completely—NO class can inherit from X at all.
               - Can be applied to any standalone or derived class.

            2. Sealed Method:
               - Applied at the METHOD level 
               - Other classes CAN still inherit from the class, and can still override 
                 other virtual methods—they are only blocked from overriding that specific 
                 sealed method.
               - In C#, `sealed` on a method MUST always be paired with `override` (you 
                 cannot seal a regular non-overridden method).

            c) Can a sealed method be overridden? Why?
            -------------------------------------------------------------------------------
            - No, a sealed method CANNOT be overridden by any further derived classes 
              (doing so causes a compile-time error).
            - Why?
              Because the whole point of `sealed override` is to lock and finalize that 
              specific method's implementation at that point in the inheritance hierarchy, 
              guaranteeing that child classes use that exact behavior without altering it.
              (Note: A child class could only hide it using the `new` keyword, which is 
              Method Hiding, not Overriding).
            */
            #endregion
            #region question 3
            Driver driver = new Driver(101, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter(10);
            center.Driver = driver;
            DeliveryAddress addr1 = new DeliveryAddress("10 Tahrir St", "Cairo", 24);
            DeliveryAddress addr2 = new DeliveryAddress("25 Nasr City", "Cairo", 34);
            DeliveryAddress addr3 = new DeliveryAddress("Alexanderplatz 1", "Berlin", 10);
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3m, 80m, addr1);
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m, 30m, addr2);
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8m, 120m, "Germany", 100m, addr3);
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            center.PrintAllShipments();

            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();
            Console.WriteLine("Updating Weight.");
            Console.WriteLine($"Original Weight: {standard.Weight} KG");

            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {standard.Weight} KG");

            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {standard.Weight} KG");
            Console.WriteLine();

            Console.WriteLine("Printing Using Shipment []");
            Shipment[] mixedShipments = new Shipment[]
            {
                standard,
                express,
                international
            };

            foreach (Shipment s in mixedShipments)
            {
                s.PrintShipment();
                Console.WriteLine();
            }

            Console.WriteLine("--- Demonstrating Sealed Class & Sealed Method ---");
            CompletedShipment completed = new CompletedShipment("SH004", "Headphones", 1m, 40m, addr1, DateTime.Now);
            completed.PrintShipment();
            Console.WriteLine();

            PriorityInternationalShipment priorityIntl = new PriorityInternationalShipment("SH005", "Medical Device", 4m, 150m, "USA", 200m, addr3);
            priorityIntl.GenerateCustomsReport();
            #endregion
        }
    }
}
