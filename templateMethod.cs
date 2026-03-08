namespace module7hw;

public abstract class Beverage
{
    public abstract void Prepare();
}

public class Tea : Beverage
{
    public override void Prepare()
    {
        Console.WriteLine("Make a tea");
    }
}

public class Coffee : Beverage
{
    public override void Prepare()
    {
        Console.WriteLine("Make a coffee");
    }
}

public class HotChoco : Beverage
{
    public override void Prepare()
    {
        Console.WriteLine("Make a hot chocolate");
    }
}
