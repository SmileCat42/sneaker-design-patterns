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
        result += "\n2. "+wear();
        return result;
    }
    public abstract string wear();
}

class Running : Sneaker
{
    public Running(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Running Sneaker";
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
    public override string wear()
    {
        return "Wear Casual Sneaker";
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
    public override string wear()
    {
        return "Wear Soccer Shoe";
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
    public override string wear()
    {
        return "Wear Adidas Running Sneaker";
    }
}

class NikeRunning : Running
{
    public NikeRunning(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Nike Running Sneaker";
    }
}

class NewBalanceRunning : Running
{
    public NewBalanceRunning(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear New Balance Running Sneaker";
    }
}

class AdidasCasual : Casual
{
    public AdidasCasual(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Adidas Casual Sneaker";
    }
}

class NikeCasual : Casual
{
    public NikeCasual(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Nike Casual Sneaker";
    }
}

class NewBalanceCasual : Casual
{
    public NewBalanceCasual(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear New Balance Casual Sneaker";
    }
}

class AdidasSoccer : Soccer
{
    public AdidasSoccer(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Adidas Soccer Shoe";
    }
}

class NikeSoccer : Soccer
{
    public NikeSoccer(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear Nike Soccer Shoe";
    }
}

class NewBalanceSoccer : Soccer
{
    public NewBalanceSoccer(float a, bool b): base(a,b){
    }
    public override string wear()
    {
        return "Wear New Balance Soccer Shoe";
    }
}

interface SneakerFactory
{
    Running createRunning();
    Casual createCasual();
    Soccer createSoccer();
}

class AdidasFactory : SneakerFactory
{
    float size;
    bool gender;
    public AdidasFactory(float a, bool b)
    {
        this.size = a;
        this.gender = b;
    }
    public Running createRunning()
    {
        return new AdidasRunning(size,gender);
    }
    public Casual createCasual()
    {
        return new AdidasCasual(size,gender);
    }
    public Soccer createSoccer()
    {
        return new AdidasSoccer(size,gender);
    }
}

class NikeFactory : SneakerFactory
{
    float size;
    bool gender;
    public NikeFactory(float a, bool b)
    {
        this.size = a;
        this.gender = b;
    }
    public Running createRunning()
    {
        return new NikeRunning(size,gender);
    }
    public Casual createCasual()
    {
        return new NikeCasual(size,gender);
    }
    public Soccer createSoccer()
    {
        return new NikeSoccer(size,gender);
    }
}

class NewBalanceFactory : SneakerFactory
{
    float size;
    bool gender;
    public NewBalanceFactory(float a, bool b)
    {
        this.size = a;
        this.gender = b;
    }
    public Running createRunning()
    {
        return new NewBalanceRunning(size,gender);
    }
    public Casual createCasual()
    {
        return new NewBalanceCasual(size,gender);
    }
    public Soccer createSoccer()
    {
        return new NewBalanceSoccer(size,gender);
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

    public void Process()
    {
        Running sneaker1 = factory.createRunning();
        Casual sneaker2 = factory.createCasual();
        Soccer sneaker3 = factory.createSoccer();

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
            new AdidasFactory(39, false)
        );

        client.Process();
    }
}
}