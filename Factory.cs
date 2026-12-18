namespace FactoryMethodPattern
{

using System;
    using System.Drawing;

    abstract class Sneaker
{
    float size;
    bool gender;

    public Sneaker(float size, bool gender)
    {
        this.size =size;
        this.gender=gender;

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
    public abstract string activity();
}

class Running : Sneaker
{
    public string type;
    public Running(float size, bool gender) : base(size, gender)
        {
            type = "Running Sneaker";
        }
    public override string activity()
    {
        return type + "and Go to run!";
    }
}

class Casual : Sneaker
{
    public string type;
    public Casual(float size, bool gender) : base(size, gender)
        {
            type = "Casual Sneaker";
        }
    public override string activity()
    {
        return type + "and Go to outside";
    }
}

class Soccer : Sneaker
{
    public string type;
    public Soccer(float size, bool gender) : base(size, gender)
        {
            type = "Soccer Shoe";
        }
    public override string activity()
    {
        return type + "and Go to play football!";
    }
}

abstract class CreateSneaker
{   
    public string play(float size, bool gender)
    {
        Sneaker sneaker = getSneaker(size,gender);
        string result = "Process sneaker.....\n";
        result += "1. Size: "+ sneaker.getSize() + " US, For " + sneaker.getGender() + "\n";
        result += "2. Wear "+ sneaker.activity() + "\n";
        result += "3. Complete!\n";
        return result;
    }
    public abstract Sneaker getSneaker(float size, bool gender);
}

class CreateRunning : CreateSneaker
{
    public override Sneaker getSneaker(float size, bool gender)
    {
        return new Running(size,gender);
    }
}

class CreateCasual : CreateSneaker
{
    public override Sneaker getSneaker(float size, bool gender)
    {
        return new Casual(size,gender);
    }
}

class CreateSoccer : CreateSneaker
{
    public override Sneaker getSneaker(float size, bool gender)
    {
        return new Soccer(size,gender);
    }
}

class Factory
{
    static void client(CreateSneaker obj1, float size, bool gender)
    {
        Console.WriteLine(obj1.play(size,gender));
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