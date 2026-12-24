namespace AbstractFactoryPattern
{
    using System;

    abstract class Sneaker
    {
        float size;
        bool gender;
        public Sneaker(float size, bool gender)
        {
            this.size = size;
            this.gender = gender;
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
        public virtual string detail()
        {
            string result = "";
            result += "\n1. Sneaker size " + getSize() + " US, " + getGender();
            result +=  activity();
            return result;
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
            string result = "\n2. Wear ";
            result += type + " and Go to run!";
            result += "\n3. " + calculateDistance(10, 2);
            return result;
        }

        public string calculateDistance(float speed, float time)
        {
            float distance = speed * time;
            return "Diatance = "+ distance + " km";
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
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. " + matchingColors("red");
            return result;
        }
        public string matchingColors(string color)
        {
            if (color.ToLower() == "red")
            {
                return "Colors Matched = White, Black, Pink";
            }
            else if (color.ToLower() == "blue")
            {
                return "Colors Matched = White, Gray, Black";
            }
            else if (color.ToLower() == "orange")
            {
                return "Colors Matched = White, Yellow, Red";
            }
            else if (color.ToLower() == "white")
            {
                return "Colors Matched = Black, Blue, Pink";
            }
            else
            {
                return "Colors Matched = White, Black, Gray";
            }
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
            string result = "\n2. Wear ";
            result += type + " and Go to play football!";
            result += "\n3. Goal rate: " + calculateGoalRate(7, 10);
            return result;
        }
        public float calculateGoalRate(int goals, int matches)
        {
            float rate = (float)goals / matches * 100;
            return rate;
        }
    }

    class AdidasRunning : Running
    {
        public AdidasRunning(float size, bool gender) : base(size, gender)
        {
            this.type = "Adidas Running Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + calculateDistance(10,2);
            return result;
        }
    }

    class NikeRunning : Running
    {
        public NikeRunning(float size, bool gender) : base(size, gender)
        {
            this.type = "Nike Running Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + calculateDistance(10,2);
            return result;
        }
    }

    class NewBalanceRunning : Running
    {
        public NewBalanceRunning(float size, bool gender) : base(size, gender)
        {
            this.type = "NewBalance Running Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + calculateDistance(10,2);
            return result;
        }
    }

    class AdidasCasual : Casual
    {
        public AdidasCasual(float size, bool gender) : base(size, gender)
        {
            this.type = "Adidas Casual Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + matchingColors("blue");
            return result;
        }
    }

    class NikeCasual : Casual
    {
        public NikeCasual(float size, bool gender) : base(size, gender)
        {
            this.type = "Nike Casual Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + matchingColors("white");
            return result;
        }
    }

    class NewBalanceCasual : Casual
    {
        public NewBalanceCasual(float size, bool gender) : base(size, gender)
        {
            this.type = "NewBalance Casual Sneaker";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to outside!";
            result += "\n3. Goal rate: " + matchingColors("red");
            return result;
        }
    }

    class AdidasSoccer : Soccer
    {
        public AdidasSoccer(float size, bool gender) : base(size, gender)
        {
            this.type = "Adidas Soccer Shoe";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to play football!";
            result += "\n3. Goal rate: " + calculateGoalRate(7, 10);
            return result;
        }
    }

    class NikeSoccer : Soccer
    {
        public NikeSoccer(float size, bool gender) : base(size, gender)
        {
            this.type = "Nike Soccer Shoe";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to play football!";
            result += "\n3. Goal rate: " + calculateGoalRate(7, 10);
            return result;
        }
    }

    class NewBalanceSoccer : Soccer
    {
        public NewBalanceSoccer(float size, bool gender) : base(size, gender)
        {
            this.type = "NewBalance Soccer Shoe";
        }
        public override string activity()
        {
            string result = "\n2. Wear ";
            result += type + " and Go to play football!";
            result += "\n3. Goal rate: " + calculateGoalRate(7, 10);
            return result;
        }
    }

    interface SneakerFactory
    {
        Running createRunning(float size, bool gender);
        Casual createCasual(float size, bool gender);
        Soccer createSoccer(float size, bool gender);
    }

    class AdidasFactory : SneakerFactory
    {
        public Running createRunning(float size, bool gender)
        {
            return new AdidasRunning(size, gender);
        }
        public Casual createCasual(float size, bool gender)
        {
            return new AdidasCasual(size, gender);
        }
        public Soccer createSoccer(float size, bool gender)
        {
            return new AdidasSoccer(size, gender);
        }
    }

    class NikeFactory : SneakerFactory
    {
        public Running createRunning(float size, bool gender)
        {
            return new NikeRunning(size, gender);
        }
        public Casual createCasual(float size, bool gender)
        {
            return new NikeCasual(size, gender);
        }
        public Soccer createSoccer(float size, bool gender)
        {
            return new NikeSoccer(size, gender);
        }
    }

    class NewBalanceFactory : SneakerFactory
    {
        public Running createRunning(float size, bool gender)
        {
            return new NewBalanceRunning(size, gender);
        }
        public Casual createCasual(float size, bool gender)
        {
            return new NewBalanceCasual(size, gender);
        }
        public Soccer createSoccer(float size, bool gender)
        {
            return new NewBalanceSoccer(size, gender);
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

        public void Process(float size, bool gender)
        {
            Running sneaker1 = factory.createRunning(size, gender);
            Casual sneaker2 = factory.createCasual(size, gender);
            Soccer sneaker3 = factory.createSoccer(size, gender);

            Console.WriteLine("\nRunning Process..."
                + sneaker1.detail());

            Console.WriteLine("\nCasual Process..."
                + sneaker2.detail());

            Console.WriteLine("\nSoccer Process..."
                + sneaker3.detail());
        }
    }

class Program{
    static void Main(string[] args)
        {
            Client client = new Client(
                new AdidasFactory()
            );

            client.Process(40, true);
            
            Client client2 = new Client(
                new NikeFactory()
            );

            client2.Process(38, false);
            
            Client client3 = new Client(
                new NewBalanceFactory()
            );

            client3.Process(42, true);
        }
    }
}