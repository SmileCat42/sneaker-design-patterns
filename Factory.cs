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

abstract class ActiveSneaker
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

class ActiveRunning : ActiveSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Running(a,b);
    }
}

class ActiveCasual : ActiveSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Casual(a,b);
    }
}

class ActiveSoccer : ActiveSneaker
{
    public override Sneaker getSneaker(float a, bool b)
    {
        return new Soccer(a,b);
    }
}

class Factory
{
    static void client(ActiveSneaker obj1, float a, bool b)
    {
        Console.WriteLine(obj1.play(a,b));
    }

    public static void run()
    {
        ActiveSneaker sneaker1 = new ActiveRunning();
        client(sneaker1,41,true);

        ActiveSneaker sneaker2 = new ActiveCasual();
        client(sneaker2,38,false);

        ActiveSneaker sneaker3 = new ActiveSoccer();
        client(sneaker3,43,true);
    }
}
}