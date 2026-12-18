namespace Prototype
{
public class Sneaker
{   
    public string Type { get; set; } = "";
    public float Size { get; set; } = 0;
    public bool Gender = true;
    public string Sole { get; set; } = "";
    public string Upper { get; set; } = "";
    public string Laces { get; set; } = "";
    public string Color { get; set; } = "";
    public string Material { get; set; } = "";
    public string Cushioning { get; set; } = "";

    public string getGender()
    {
        if (Gender == true)
        {
            return "Male";
        }
        else
        {
            return "Female";
        }
    }

    public void ShowDetails()
    {
        Console.WriteLine(".......Building Sneaker..........");
        Console.WriteLine($"Type       : {Type}");
        Console.WriteLine($"Size       : {Size}");
        Console.WriteLine($"For        : {getGender()}");
        Console.WriteLine($"Sole       : {Sole}");
        Console.WriteLine($"Upper      : {Upper}");
        Console.WriteLine($"Laces      : {Laces}");
        Console.WriteLine($"Color      : {Color}");
        Console.WriteLine($"Material   : {Material}");
        Console.WriteLine($"Cushioning : {Cushioning}");
        Console.WriteLine("---------------------------");
    }
}


}