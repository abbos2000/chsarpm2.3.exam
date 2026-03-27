using System;

namespace csharpm2._3.exam;

public class Dog :Animal
{
 
 public Dog(string name)
    {
        
    }
    public void greets()
    {
        System.Console.WriteLine($"Woof");
    }
    public virtual void greets(another : BigDog)
    {
        System.Console.WriteLine($"Woof");
    }
}
