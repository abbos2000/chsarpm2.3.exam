using System;

namespace csharpm2._3.exam;

public class BigDog : Dog
{
  public BigDog(string name)
    {
        
    }
    public  void greets()
    {
        base.greets();
    }
    public override void greets(another : Dog)
    {
        System.Console.WriteLine("Wooow");
    }
    public override void greets(another : BigDog)
    {
        System.Console.WriteLine("Wooooow");
    }

}
