namespace PrototypePattern
{

using System;
using System.Collections.Generic;

public abstract class Sneaker
{   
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
        Console.WriteLine($"For      : {(gender ? "Male" : "Female")}");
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
    public override Sneaker Clone()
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
        running = new Running();
    }

    public RunningBuilder()
    {
        Reset();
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

    static public RunningBuilder SN001Director()
        {
            RunningBuilder original = new RunningBuilder();
            original.setSize(39);
            original.setGender(false);
            original.setModel("SN001");
            original.BuildSole("LightFoam Running");
            original.BuildUpper("Breathable Mesh");
            original.BuildLaces("Secure Running");
            original.SetColor("White");
            return original;
        }
    
    static public Sneaker newCollection(Sneaker clone)
        {
            clone.color = "Cream";
            clone.model = "SN002";
            return clone;
        }
    static void Main(string[] args)
    {
        SneakerCollection collection = new SneakerCollection();
        RunningBuilder original = SN001Director();

        collection.AddNew(original.running.model, original.running);

        Sneaker clone1 = collection.CloneById("SN001");
        Sneaker clone2 = collection.CloneById("SN001");

        clone2 = newCollection(clone2);

        collection.AddNew(clone2.model, clone2.running);

        Console.WriteLine("Original Sneaker:");
        builder.running.ShowDetails();

        Console.WriteLine("Cloned Sneaker 1:");
        sneaker1.ShowDetails();

        Console.WriteLine("Cloned Sneaker 2:");
        sneaker2.ShowDetails();
    }
}
}