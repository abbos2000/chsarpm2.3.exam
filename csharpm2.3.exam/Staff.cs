using System;

namespace csharpm2._3.exam;

public class Staff
{
  private string name = "";
    private string address = "";
    public Person(string name, string address)
    {
        this.address = address;
        this.name = name;
    }
    public string GetName()
    {
        return name;
    }
    public string GetAddress()
    {
        return address;
    }
    public void SetAddress(string address)
    {
        this.address = address;
    }
    public override string ToString()
    {
        return $"Person [ name = {name}, address = {address}";
    }
}
