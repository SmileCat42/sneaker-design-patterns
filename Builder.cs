namespace BuilderPattern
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


public abstract class SneakerBuilder
{
    protected Sneaker sneaker = new Sneaker();

    public void Reset()
    {
        string temp=sneaker.Type;
        sneaker = new Sneaker();
        sneaker.Type=temp;
    }

    public abstract void setSize(float a);
    public abstract void setGender(bool b);
    public abstract void BuildSole();
    public abstract void BuildUpper();
    public abstract void BuildLaces();
    public abstract void SetColor(string color);
    public abstract void SetMaterial(string material);
    public abstract void AddCushioning();
}


public class RunningSneakerBuilder : SneakerBuilder
{
    public RunningSneakerBuilder()
    {
        Reset();
        sneaker.Type = "Running";
    }

    public override void setSize(float size)
    {
        sneaker.Size = size;
    }
    public override void setGender(bool gender)
    {
        sneaker.Gender = gender;
    }
    public override void BuildSole()
    {
        sneaker.Sole = "LightFoam Running Sole";
    }

    public override void BuildUpper()
    {
        sneaker.Upper = "Breathable Mesh Upper";
    }

    public override void BuildLaces()
    {
        sneaker.Laces = "Secure Running Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning()
    {
        sneaker.Cushioning = "High Cushioning";
    }
    public Sneaker GetSneaker()
    {
        return sneaker;
    }
}


public class CasualSneakerBuilder : SneakerBuilder
{
    public CasualSneakerBuilder()
    {
        Reset();
        sneaker.Type = "Casual";
    }
    public override void setSize(float size)
    {
        sneaker.Size = size;
    }
    public override void setGender(bool gender)
    {
        sneaker.Gender = gender;
    }
    public override void BuildSole()
    {
        sneaker.Sole = "Flat Rubber Sole";
    }

    public override void BuildUpper()
    {
        sneaker.Upper = "Classic Leather Upper";
    }

    public override void BuildLaces()
    {
        sneaker.Laces = "Standard Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning()
    {
        sneaker.Cushioning = "Medium Cushioning";
    }
    public Sneaker GetSneaker()
    {
        return sneaker;
    }
}



public class SoccerSneakerBuilder : SneakerBuilder
{
    public SoccerSneakerBuilder()
    {
        Reset();
        sneaker.Type = "Soccer";
    }

    public override void setSize(float size)
    {
        sneaker.Size = size;
    }
    public override void setGender(bool gender)
    {
        sneaker.Gender = gender;
    }
    public override void BuildSole()
    {
        sneaker.Sole = "Studded Outsole";
    }

    public override void BuildUpper()
    {
        sneaker.Upper = "Ball Control Upper";
    }

    public override void BuildLaces()
    {
        sneaker.Laces = "Tight Fit Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning()
    {
        sneaker.Cushioning = "Light Cushioning";
    }
    public Sneaker GetSneaker()
    {
        return sneaker;
    }
}


public class SneakerDirector
{
    public Sneaker BuildRunningSneaker(RunningSneakerBuilder builder, float size, bool gender)
    {
        builder.Reset();

        builder.setSize(size);
        builder.setGender(gender);
        builder.BuildSole();
        builder.BuildUpper();
        builder.BuildLaces();
        builder.SetColor("Blue");
        builder.SetMaterial("Mesh");
        builder.AddCushioning();

        return builder.GetSneaker();
    }

    public Sneaker BuildCasualSneaker(CasualSneakerBuilder  builder, float size, bool gender)
    {
        builder.Reset();

        builder.setSize(size);
        builder.setGender(gender);
        builder.BuildSole();
        builder.BuildUpper();
        builder.BuildLaces();
        builder.SetColor("White");
        builder.SetMaterial("Leather");
        builder.AddCushioning();

        return builder.GetSneaker();
    }

    public Sneaker BuildSoccerSneaker(SoccerSneakerBuilder  builder, float size, bool gender)
    {
        builder.Reset();

        builder.setSize(size);
        builder.setGender(gender);
        builder.BuildSole();
        builder.BuildUpper();
        builder.BuildLaces();
        builder.SetColor("Black");
        builder.SetMaterial("Synthetic");
        builder.AddCushioning();

        return builder.GetSneaker();
    }
}


class Builder
{
    static public void run()
    {
        SneakerDirector director = new SneakerDirector();

        // Create Running Sneaker
        RunningSneakerBuilder runningBuilder =
            new RunningSneakerBuilder();

        Sneaker running = director.BuildRunningSneaker(runningBuilder,42,true);

        Console.WriteLine("=== Running Sneaker ===");
        running.ShowDetails();


        // Create Casual Sneaker
        CasualSneakerBuilder casualBuilder =
            new CasualSneakerBuilder();

        Sneaker casual = director.BuildCasualSneaker(casualBuilder,37,false);

        Console.WriteLine("=== Casual Sneaker ===");
        casual.ShowDetails();


        // Create Soccer Sneaker
        SoccerSneakerBuilder soccerBuilder =
            new SoccerSneakerBuilder();

        Sneaker soccer = director.BuildSoccerSneaker(soccerBuilder,44,true);

        Console.WriteLine("=== Soccer Sneaker ===");
        soccer.ShowDetails();
    }
}
}