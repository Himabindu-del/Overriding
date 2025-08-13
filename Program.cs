using System;

namespace Overiding
{
    /*
     * Having multiple method with same name and same signature in a combination
     * of base and derived class is called function overriding.
     * Overriding is a feature of object-oriented programming that allows a derived class to provide a specific implementation of a method that is already defined in its base class.
     * Overriding for base class we should use the `virtual` keyword in base class method and `override` keyword in derived class method.
     * can we override a single class?
     * No, we cannot override a single class. Overriding is only applicable when there is a base class and a derived class.
     * 
     * what do you mean by same signature?
     * same signature means that the method has the same name, return type, and parameter types.
     * same number of parameters and same type of parameters and same order of parameters.
     * In function overriding both methods return type should be same.
     * Function overriding is depending on inheritance.
     * virtual:
     * virtual keyword is used in the base class method to indicate that the method can be overridden in a derived class.
     * Override:
     * override keyword is used in the derived class method to indicate that the method is overriding a base class method.
     */
    class BaseClass
    {
        public virtual void Display()
        {
            Console.WriteLine("Display method from BaseClass");
        }
    }
    class DerivedClass : BaseClass
    {
        public override void Display()
        {
            Console.WriteLine("Display method from DerivedClass");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            BaseClass baseObj = new BaseClass();
            baseObj.Display(); // Output: Display method from BaseClass
            DerivedClass derivedObj = new DerivedClass();
            derivedObj.Display(); // Output: Display method from DerivedClass
            //BaseClass polymorphic
            BaseClass polymorphicObj = new DerivedClass();
            polymorphicObj.Display(); // Output: Display method from DerivedClass
        }
    }
}
