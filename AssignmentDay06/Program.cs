namespace AssignmentDay06
{


    //struct Point
    //{
    //    public int X;
    //    public int Y;

    //    public Point()
    //    {
    //        X = 0;
    //        Y = 0;
    //    }

    //    public Point(int x, int y)
    //    {
    //        X = x;
    //        Y = y;
    //    }

    //    public override string ToString()
    //    {
    //        return $"X : {X} | Y : {Y}";
    //    }
    //}
    /*
    
     * •	Because struct in C# is a value type with copy-by-value semantics and special runtime treatment (it implicitly derives from System.ValueType), the language disallows inheritance between user-defined structs or from classes to avoid semantic, performance, and implementation complications. You can implement interfaces with a struct, but you cannot extend or derive from another struct or class.
    
            Why (concise technical reasons)
            •	Value-type semantics: struct values are copied on assignment. Inheritance implies polymorphic reference semantics (virtual dispatch, subtype substitutability) that conflict with simple value-copy behavior.
            •	CLR/runtime model: structs are represented differently (no object header for the inline value); they already implicitly inherit from System.ValueType. Allowing user-defined base classes would require changing how value types are laid out and referenced.
            •	Slicing and identity problems: allowing derivation would create slicing or require promoting values to reference semantics to preserve derived-only state—this breaks the expectations for structs.
            •	Performance complexity: virtual dispatch, vtables, and reference indirection would defeat many performance benefits of structs.
            •	Language simplicity: forbidding struct inheritance keeps the type system simpler and avoids many corner cases (constructors, default initialization, copying, disposal semantics).
     
     */

    struct Point
    {
        public int x;
        public int y;

        public Point(int x)
        {
            this.x = x; 
            y = 0;
        } 

        public Point(int x , int y)
        {
            this.x = x;
            this.y = y;
        }

        public Point()
        {
            x = 0;
            y = 0;
        }

        public override string ToString()
        {
            return $"X : {x} | Y : {y}";
        }
    }

    struct Employee
    {
        public int EmpId { get; set; }
        public double Salary { get; set; }
        private string _name;

        public string GetName() => _name;
        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be null or whitespace.");
            }
            else
            {
                _name = name;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //TypeA typeA = new();

            //typeA.G = 10; // Internal Accessible 
            //typeA.H = 5; // public accessible
            //             // typeA._F = 20; // Not accessible because it is private


            //Employee emp = new();
            //emp.EmpId = 123;
            //emp.Salary = 50000.0;
            //emp.SetName("John Doe");
            //Console.WriteLine($"Employee ID: {emp.EmpId}, Salary: {emp.Salary}, Name: {emp.GetName()}");
            ////Why is encapsulation critical in software design? 
            ///*
            // It is critical because it draws a boundary between what a class does (its public interface) and how it does it (its internal implementation).
            //    1. Data Integrity and Validation
            //    Without encapsulation, any part of your code can change the state of an object to something invalid.
            //    Encapsulation forces data access through controlled points (methods or properties),
            //    allowing you to validate changes before they happen.
            //    Flexibility and Maintainability 
            //    Encapsulation allows you to change the internal code without breaking the code that uses your class.
            //    As long as the public method signatures stay the same,
            //    you can completely rewrite the logic inside.
            //2. Abstraction and Complexity Management
            //    Encapsulation helps manage complexity by hiding the internal workings of a class.
            //    Users of the class only need to understand the public interface, not the implementation details.
            //    This abstraction allows developers to work with higher-level concepts without getting bogged down in details.
            //3. Reusability and Modularity
            //    Encapsulation promotes modular design. Each class can be developed, tested, and debugged independently.
            //    This modularity makes it easier to reuse code across different parts of an application or even in different projects.
            //4. less Coupling and Better Collaboration
            //    Encapsulation reduces coupling between different parts of a codebase. When classes are well-encapsulated, they can be developed and maintained by different teams without needing to understand each other's internal workings.
            //5. Security and Access Control
            //    Encapsulation allows you to restrict access to certain parts of your code, which can help prevent unintended interactions and enhance security.

            // */


            //// Overloading  : •	Overloading means declaring multiple members with the same name but different signatures (parameter type, number, or order) in the same scope.
            //// It applies to methods, constructorqs, and operators.
            //// The return type alone cannot distinguish overloads.
            //// The compiler selects the best match at call site using overload resolution rules.
            //// Constructor overloading usage and operator overloading
            //Point p1 = new(1);         // calls Point(int)
            //Point p2 = new(2, 3);      // calls Point(int, int)

            //Console.WriteLine($"p1: {p1}");
            //Console.WriteLine($"p2: {p2}");

            //Point p3 = p2;
            //Console.WriteLine(p3);
            //
            /*
             •	A struct constructor initializes an instance of a value type.
            It can be parameterized or, parameterless.
            A struct always has a default zero-initialized form,
            and any user-defined constructor must fully initialize the struct's fields before returning.
            •	Struct constructors can have accessibility modifiers (public, private, internal).
            •	Structs are value types — construction only initializes state; assignment copies the value
             */

            /*
             * •	Overriding ToString() gives a concise, human-readable description of an object. That single change makes debugging, logging, console output,
             * and error messages immediately more useful because any code that prints the object shows meaningful data instead of a type name.
             
             
             */


            // Write a program to demonstrate value type (struct) and reference type (class) behavior 
            //when passing them to methods.

            Point myStruct = new(5, 10);
            Console.WriteLine("=== Struct vs Class Behavior Demo ===\n");

            Console.WriteLine("1. Struct BEFORE method call: " + myStruct);

            ModifyStruct(myStruct);

            Console.WriteLine("2. Struct AFTER method call:  " + myStruct);
            Console.WriteLine("(Notice it did NOT change. The method modified a copy.)\n");



            TypeA myClass = new(15);

            Console.WriteLine("3. Class BEFORE method call:  " + myClass);

            ModifyClass(myClass);

            Console.WriteLine("4. Class AFTER method call:   " + myClass);
            Console.WriteLine("(Notice it DID change. The method modified the original object.)");


            //How does memory allocation differ for structs and classes in C#?

            /*
             * Structs live wherever they are declared. Classes always live on the Heap (with a pointer on the stack)
             


             The Class (Reference Type)
                When you write new MyClass(), you are not just allocating space for your variables. You are allocating a heavy "Object" container.

                Memory Overhead: Every class instance on the heap has two hidden fields before your actual data starts.

                Object Header (4-8 bytes)
                Method Table Pointer (4-8 bytes)
            Total Size: [Header] + [TypePtr] + [Your Data] + [Padding]

            The Struct (Value Type)
                When you write new MyStruct(), the runtime allocates zero overhead.

                No Header.

                No Type Pointer.

                Just Data.

            Total Size: [Your Data] + [Alignment Padding]


            Context  |  Struct Allocation                                           Class Allocation
            Local    |  Variable,Stack (usually). Lives in the CPU cache.,          Heap. Stack only holds a pointer (address).
            Field    |  in Class,Heap. It is embedded inside the class object.,     Heap. The parent class holds a pointer to a separate heap object.
            Array    |  Element,Inline in Array. One giant block of data.,          Pointer Array. An array of addresses pointing to scattered objects.
             */

        }

        private static void ModifyStruct(Point myStruct)
        {

            myStruct.x += 10;
            myStruct.y += 20;

            Console.WriteLine("Struct in the Method" + myStruct);

        }

        private static void ModifyClass(TypeA myClass)
        {
            myClass.G += 10;

            Console.WriteLine("Class In the Method" + myClass);
        }
    }
}
