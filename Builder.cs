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

    public abstract void setSize(float size);
    public abstract void setGender(bool gender);
    public abstract void BuildSole(string sole);
    public abstract void BuildUpper(string upper);
    public abstract void BuildLaces(string lace);
    public abstract void SetColor(string color);
    public abstract void SetMaterial(string material);
    public abstract void AddCushioning(string cushion);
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
    public override void BuildSole(string sole)
    {
        sneaker.Sole = sole + " Sole";
    }

    public override void BuildUpper(string upper)
    {
        sneaker.Upper = upper + " Upper";
    }

    public override void BuildLaces(string lace)
    {
        sneaker.Laces = lace + " Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning(string cushion)
    {
        sneaker.Cushioning = cushion + " Cushioning";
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
    public override void BuildSole(string sole)
    {
        sneaker.Sole = sole + " Sole";
    }

    public override void BuildUpper(string upper)
    {
        sneaker.Upper = upper + " Upper";
    }

    public override void BuildLaces(string lace)
    {
        sneaker.Laces = lace + " Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning(string cushion)
    {
        sneaker.Cushioning = cushion + " Cushioning";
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
    public override void BuildSole(string sole)
    {
        sneaker.Sole = sole + " Outsole";
    }

    public override void BuildUpper(string upper)
    {
        sneaker.Upper =  upper + " Upper";
    }

    public override void BuildLaces(string lace)
    {
        sneaker.Laces = lace + " Laces";
    }

    public override void SetColor(string color)
    {
        sneaker.Color = color;
    }

    public override void SetMaterial(string material)
    {
        sneaker.Material = material;
    }

    public override void AddCushioning(string cushion)
    {
        sneaker.Cushioning = cushion + " Cushioning";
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
        builder.BuildSole("LightFoam Running");
        builder.BuildUpper("Breathable Mesh");
        builder.BuildLaces("Secure Running");
        builder.SetColor("Blue");
        builder.SetMaterial("Mesh");
        builder.AddCushioning("High");

        return builder.GetSneaker();
    }

    public Sneaker BuildCasualSneaker(CasualSneakerBuilder  builder, float size, bool gender)
    {
        builder.Reset();

        builder.setSize(size);
        builder.setGender(gender);
        builder.BuildSole("Standard");
        builder.BuildUpper("Classic Leather");
        builder.BuildLaces("Standard");
        builder.SetColor("White");
        builder.SetMaterial("Leather");
        builder.AddCushioning("Medium");

        return builder.GetSneaker();
    }

    public Sneaker BuildSoccerSneaker(SoccerSneakerBuilder  builder, float size, bool gender)
    {
        builder.Reset();

        builder.setSize(size);
        builder.setGender(gender);
        builder.BuildSole("Studded");
        builder.BuildUpper("Ball Control");
        builder.BuildLaces("Tight Fit");
        builder.SetColor("Black");
        builder.SetMaterial("Synthetic");
        builder.AddCushioning("Light");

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