namespace FactoryMethodPattern
{

using System;
    using System.Drawing;

    abstract class Sneaker
{
    float size;
    bool gender;

    public Sneaker(float a, bool b)
    {
        this.size =a;
        this.gender=b;

    }
    public float getSize()
    {
        return this.size;
    }
    public string getGender()
    {
        if(this.gender == true)
        {
            return "Male";
        }
        else
        {
            return "Female";
        }
    }
    public abstract string wear();
}

class Running : Sneaker
{
    public Running(float a, bool b) : base(a, b)
    {
    }
    public override string wear()
    {
        return "Wear Running Sneaker";
    }
}

class Casual : Sneaker
{
    public Casual(float a, bool b) : base(a, b)
    {
    }
    public override string wear()
    {
        return "Wear Casual Sneaker";
    }
}

class Soccer : Sneaker
{
    public Soccer(float a, bool b) : base(a, b)
    {
    }
    public override string wear()
    {
        return "Wear Soccer Shoe";
    }
}

abstract class CreateSneaker
{   
    public string play(float a, bool b)
    {
        Sneaker sneaker = getSneaker(a,b);
        string result = "Process sneaker.....\n";
        result += "1. Size: "+ sneaker.getSize() + " US, For " + sneaker.getGender() + "\n";
        result += "2. "+ sneaker.wear() + "\n";
        result += "3. Complete!\n";
        return result;
    }
    public abstract Sneaker getSneaker(float a, bool b);
}

class CreateRunning : CreateSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Running(a,b);
    }
}

class CreateCasual : CreateSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Casual(a,b);
    }
}

class CreateSoccer : CreateSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Soccer(a,b);
    }
}

class Factory
{
    static void client(CreateSneaker obj1, float a, bool b)
    {
        Console.WriteLine(obj1.play(a,b));
    }

    public static void run()
    {
        CreateSneaker sneaker1 = new CreateRunning();
        client(sneaker1,41,true);

        CreateSneaker sneaker2 = new CreateCasual();
        client(sneaker2,38,false);

        CreateSneaker sneaker3 = new CreateSoccer();
        client(sneaker3,43,true);
    }
}
}