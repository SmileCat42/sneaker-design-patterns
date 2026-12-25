namespace PrototypePattern
{

using System;
using System.Collections.Generic;

public abstract class Sneaker
{   
    public string type;
    public string model { get; set; } = "";
    public float size { get; set; }
    public bool gender { get; set; } = true;
    public string sole { get; set; } = "";
    public string upper { get; set; } = "";
    public string laces { get; set; } = "";
    public string color { get; set; } = "";
    

    public abstract Sneaker Clone();

    public void ShowDetails()
    {
        Console.WriteLine($"Model    : {model}");
        Console.WriteLine($"Size     : {size}");
        Console.WriteLine($"For      : {(gender ? "male" : "female")}");
        Console.WriteLine($"Sole     : {sole}");
        Console.WriteLine($"Upper    : {upper}");
        Console.WriteLine($"Lace     : {laces}");
        Console.WriteLine($"Color    : {color}");
        Console.WriteLine("---------------------------");
    }
}

class Running : Sneaker
{
    public override Sneaker Clone()
{
    return new Running
    {
        size = this.size,
        gender = this.gender,
        model = this.model,
        color = this.color,
        sole = this.sole,
        upper = this.upper,
        laces = this.laces
    };
}
        
}

class Casual : Sneaker
{
    public override Sneaker Clone()
{
    return new Casual
    {
        size = this.size,
        gender = this.gender,
        model = this.model,
        color = this.color,
        sole = this.sole,
        upper = this.upper,
        laces = this.laces
    };
}
        
}

class Soccer : Sneaker
{
    public override Soccer Clone()
{
    return new Soccer
    {
        size = this.size,
        gender = this.gender,
        model = this.model,
        color = this.color,
        sole = this.sole,
        upper = this.upper,
        laces = this.laces
    };
}
        
}

public class RunningBuilder
{
    public Sneaker running = new Running();

    public void Reset()
    {
        string temp=running.type;
        running = new Running();
        running.type=temp;
    }

    public RunningBuilder()
    {
        Reset();
        running.type = "Running";
    }

    public void setModel(string model)
    {
        running.model = model;
    }
    public void setSize(float size)
    {
        running.size = size;
    }
    public void setGender(bool gender)
    {
        running.gender = gender;
    }
    public void BuildSole(string sole)
    {
        running.sole = sole + " Sole";
    }

    public void BuildUpper(string upper)
    {
        running.upper = upper + " Upper";
    }

    public void BuildLaces(string lace)
    {
        running.laces = lace + " Laces";
    }

    public void SetColor(string color)
    {
        running.color = color;
    }
    public Sneaker GetSneaker()
    {
        return running;
    }
}


public class SneakerCollection
{
    private Dictionary<string, Sneaker> sneakers
        = new Dictionary<string, Sneaker>();

    public void AddNew(string model, Sneaker sneaker)
    {
        sneakers[model] = sneaker;
    }

    public Sneaker CloneById(string model)
    {
        if (sneakers.ContainsKey(model))
        {
            return sneakers[model].Clone();
        }

        throw new Exception("Sneaker model not found!");
    }
}

class Program{
    static void Main(string[] args)
    {
        SneakerCollection collection = new SneakerCollection();
        RunningBuilder builder = new RunningBuilder();

        builder.setSize(39);
        builder.setGender(false);
        builder.setModel("SN001");
        builder.BuildSole("LightFoam Running");
        builder.BuildUpper("Breathable Mesh");
        builder.BuildLaces("Secure Running");
        builder.SetColor("White");

        collection.AddNew(builder.running.model, builder.running);

        Sneaker sneaker1 = collection.CloneById("SN001");
        Sneaker sneaker2 = collection.CloneById("SN001");

        sneaker2.color = "Blue";
        sneaker2.model = "CL005";

        Console.WriteLine("Original Sneaker:");
        builder.running.ShowDetails();

        Console.WriteLine("Cloned Sneaker 1:");
        sneaker1.ShowDetails();

        Console.WriteLine("Cloned Sneaker 2:");
        sneaker2.ShowDetails();
    }
}
}