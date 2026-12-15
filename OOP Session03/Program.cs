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
        }
    }
}
