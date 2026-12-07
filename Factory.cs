using System;

abstract class Building
{
    public abstract string Location();
    public abstract string Color();
    public abstract string getName();
}

class SCO : Building
{
    public override string Location()
    {
        return "Behide the roundabout and Faculty of Humanities";
    }
    public override string Color()
    {
        return "Green Building";
    }
    public override string getName()
    {
        return "Faculty of Science ";
    }
}

class VKB : Building
{
    public override string Location()
    {
        return "The left of roundabout and Auditorium";
    }
    public override string Color()
    {
        return "Blue Building";   
    }
    public override string getName()
    {
        return "VKB";
    }
}

class SKB : Building
{
    public override string Location()
    {
        return "The next of TCB";
    }
    public override string Color()
    {
        return "Cream Building";
    }
    public override string getName()
    {
        return "SKB";
    }
}

abstract class AskBuilding
{   
    public string ask()
    {
        Building building = getBuilding();
        string result = "Asking Building.....\n";
        result += building.Location() + "\n + ";
        result += building.Color() + "\n = ";
        result += building.getName() + "\n";
        return result;
    }
    public abstract Building getBuilding();
}

class AskSCO : AskBuilding
{
    public override Building getBuilding()
    {
        return new SCO();
    }
}

class AskVKB : AskBuilding
{
    public override Building getBuilding()
    {
        return new VKB();
    }
}

class AskSKB : AskBuilding
{
    public override Building getBuilding()
    {
        return new SKB();
    }
}

class Factory
{
    static void visitor(AskBuilding obj1)
    {
        Console.WriteLine(obj1.ask());
    }

    static void run()
    {
        AskBuilding building1 = new AskSCO();
        visitor(building1);

        AskBuilding building2 = new AskVKB();
        visitor(building2);

        AskBuilding building3 = new AskSKB();
        visitor(building3);
    }
}