using System;

namespace csharpm2._3.exam;

public abstract class Animal
{
  private  string _name;
  public  Animal(string name)
    {
        _name = name;
    }
    public Animal()
    {
    
    }
    public virtual void greets()
    {
        System.Console.WriteLine($"Animal sound");
    }
}
