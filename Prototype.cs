namespace PrototypePattern
{

using System;
using System.Collections.Generic;
public class Sneaker
{
    public string Model { get; set; } = "";
    public string Color { get; set; } = "";
    public string Material { get; set; } = "";
    public string Pattern { get; set; } = "";
    public int Size { get; set; }

    public Sneaker Clone()
    {
        return (Sneaker)this.MemberwiseClone();
    }

    public void ShowDetails()
    {
        Console.WriteLine($"Model    : {Model}");
        Console.WriteLine($"Color    : {Color}");
        Console.WriteLine($"Material : {Material}");
        Console.WriteLine($"Pattern  : {Pattern}");
        Console.WriteLine($"Size     : {Size}");
        Console.WriteLine("---------------------------");
    }
}

public class SneakerCollection
{
    private Dictionary<string, Sneaker> sneakers
        = new Dictionary<string, Sneaker>();

    public void AddNew(string id, Sneaker sneaker)
    {
        sneakers[id] = sneaker;
    }

    public Sneaker CloneById(string id)
    {
        if (sneakers.ContainsKey(id))
        {
            return sneakers[id].Clone();
        }

        throw new Exception("Sneaker ID not found!");
    }
}

class Prototype
{
    public static void run()
    {
        SneakerCollection collection = new SneakerCollection();

        Sneaker whiteSneaker = new Sneaker
        {
            Model = "Classic Low",
            Color = "White",
            Material = "Leather",
            Pattern = "Plain",
            Size = 40
        };

        collection.AddNew("SN001", whiteSneaker);

        Sneaker sneaker1 = collection.CloneById("SN001");
        Sneaker sneaker2 = collection.CloneById("SN001");

        sneaker2.Color = "Blue";
        sneaker2.Pattern = "Graphic";

        Console.WriteLine("Original Sneaker:");
        whiteSneaker.ShowDetails();

        Console.WriteLine("Cloned Sneaker 1:");
        sneaker1.ShowDetails();

        Console.WriteLine("Cloned Sneaker 2:");
        sneaker2.ShowDetails();
    }
}
}