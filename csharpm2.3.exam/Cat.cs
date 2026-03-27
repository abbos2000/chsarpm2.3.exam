using System;

namespace csharpm2._3.exam;

public class Cat : Animal
{


public override Cat (string name)
    {
       _name = name ;
    }
    public virtual void Catgreets ()
    {
        System.Console.WriteLine($"Meow");
    }
}
