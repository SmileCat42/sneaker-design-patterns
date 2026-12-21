namespace AbstractFactoryPattern
{
using System;

abstract class Sneaker
{
    float size;
    bool gender;
    public Sneaker(float a, bool b){
        this.size = a;
        this.gender = b;
    }
    public float getSize()
    {
        return size;
    }
    public string getGender()
    {
        if (this.gender == true)
        {
            return "Male";
        }
        else
        {
            return "Female";
        }
    }
    public virtual string detail(){
        string result = "";
        result += "\n1. Sneaker size "+getSize()+" US, "+getGender();
        result += "\n2. "+activity();
        return result;
    }
    public abstract string activity();
}

class Running : Sneaker
{
    public Running(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Running Sneaker";
    }
    public string run()
    {
        return "Go to run...";
    }
}

class Casual : Sneaker
{
    public Casual(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Casual Sneaker";
    }
    public string walk()
    {
        return "Go to outside";
    }
}

class Soccer : Sneaker
{
    public Soccer(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Soccer Shoe";
    }
    public string playFootball()
    {
        return "Go to play football";
    }
}

class AdidasRunning : Running
{
    public AdidasRunning(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Adidas Running Sneaker";
    }
}

class NikeRunning : Running
{
    public NikeRunning(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Nike Running Sneaker";
    }
}

class NewBalanceRunning : Running
{
    public NewBalanceRunning(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity New Balance Running Sneaker";
    }
}

class AdidasCasual : Casual
{
    public AdidasCasual(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Adidas Casual Sneaker";
    }
}

class NikeCasual : Casual
{
    public NikeCasual(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Nike Casual Sneaker";
    }
}

class NewBalanceCasual : Casual
{
    public NewBalanceCasual(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity New Balance Casual Sneaker";
    }
}

class AdidasSoccer : Soccer
{
    public AdidasSoccer(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Adidas Soccer Shoe";
    }
}

class NikeSoccer : Soccer
{
    public NikeSoccer(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity Nike Soccer Shoe";
    }
}

class NewBalanceSoccer : Soccer
{
    public NewBalanceSoccer(float a, bool b): base(a,b){
    }
    public override string activity()
    {
        return "Activity New Balance Soccer Shoe";
    }
}

interface SneakerFactory
{
    Running createRunning(float a, bool b);
    Casual createCasual(float a, bool b);
    Soccer createSoccer(float a, bool b);
}

class AdidasFactory : SneakerFactory
{
    public Running createRunning(float a, bool b)
    {
        return new AdidasRunning(a,b);
    }
    public Casual createCasual(float a, bool b)
    {
        return new AdidasCasual(a,b);
    }
    public Soccer createSoccer(float a, bool b)
    {
        return new AdidasSoccer(a,b);
    }
}

class NikeFactory : SneakerFactory
{
    public Running createRunning(float a, bool b)
    {
        return new NikeRunning(a,b);
    }
    public Casual createCasual(float a, bool b)
    {
        return new NikeCasual(a,b);
    }
    public Soccer createSoccer(float a, bool b)
    {
        return new NikeSoccer(a,b);
    }
}

class NewBalanceFactory : SneakerFactory
{
    public Running createRunning(float a, bool b)
    {
        return new NewBalanceRunning(a,b);
    }
    public Casual createCasual(float a, bool b)
    {
        return new NewBalanceCasual(a,b);
    }
    public Soccer createSoccer(float a, bool b)
    {
        return new NewBalanceSoccer(a,b);
    }
}

class Client
{
    // Attribute ของ Client
    private SneakerFactory factory;

    // Constructor รับ Factory เข้ามาเก็บไว้
    public Client(SneakerFactory factory)
    {
        this.factory = factory;
    }

    public void Process(float a, bool b)
    {
        Running sneaker1 = factory.createRunning(a,b);
        Casual sneaker2 = factory.createCasual(a,b);
        Soccer sneaker3 = factory.createSoccer(a,b);

        Console.WriteLine("\nRunning Process..."
            + sneaker1.detail() + "\n3. " + sneaker1.run());

        Console.WriteLine("\nCasual Process..."
            + sneaker2.detail() + "\n3. " + sneaker2.walk());

        Console.WriteLine("\nSoccer Process..."
            + sneaker3.detail() + "\n3. " + sneaker3.playFootball());
    }
}

class AbstractFactory
{
    static public void run()
    {
        Client client = new Client(
            new AdidasFactory()
        );

        client.Process(39,true);
    }
}
}