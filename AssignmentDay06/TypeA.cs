namespace AssignmentDay06
{
    class TypeA {
        private int _F; //Private Access Modifier : Only accessible within the class.
        internal int G; // Internal Access Modifier : Accessible within the same assembly, but not from another assembly. Assembly => Project
        public int H; // Public Access Modifier : Accessible from any other code in the same assembly or another assembly that references it. Assembly Ref means linke to the project in another project.
        public TypeA(int g)
        {
            G = g;
        }

        public TypeA()
        {
            
        }


        override public string ToString()
        {
            return $"F : {_F} | G : {G} | H : {H}";
        }
        public static void Method()
        {
            TypeA obj = new TypeA();
            obj._F = 10; // Accessing private field within the class is allowed.
        }

        /*
            Access modifiers are keywords that define the encapsulation level of a class member (fields, methods, properties). 
            They strictly control who can see and use that member and where it can be accessed from.
            limiting visibility is key to maintainability.
                Security: Hides sensitive data (like the implementation details of a payment gateway).
                Coupling: If you make everything public, other parts of your code might rely on things they shouldn't. If you change that code later, you break the entire system. private allows you to change internal logic without breaking the external "contract."
         */
    }
}
