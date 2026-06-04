using System;

namespace OrderCoffee
{
    interface ICoffee
    {
        string GetDescription();
        double GetCost();
    }

    class SimpleCoffee : ICoffee
    {
        public string GetDescription() => "Americano";
        public double GetCost() => 8.00;
    }

    abstract class CoffeeDecorator : ICoffee
    {
        protected ICoffee _coffee;

        public CoffeeDecorator(ICoffee coffee)
        {
            _coffee = coffee;
        }

        public virtual string GetDescription() => _coffee.GetDescription();
        public virtual double GetCost() => _coffee.GetCost();
    }

    class MilkDecorator : CoffeeDecorator
    {
        public MilkDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => base.GetDescription() + ", Milk";
        public override double GetCost() => base.GetCost() + 2.50;
    }

    class SugarDecorator : CoffeeDecorator
    {
        public SugarDecorator(ICoffee coffee) : base(coffee) { }

        public override string GetDescription() => base.GetDescription() + ", Sugar";
        public override double GetCost() => base.GetCost() + 1.00;
    }

    class Program
    {
        static void Main()
        {
            ICoffee order = new SimpleCoffee();
            order = new MilkDecorator(order);
            order = new SugarDecorator(order);

            Console.WriteLine("Order: " + order.GetDescription());
            Console.WriteLine("Total: " + order.GetCost().ToString("F2") + " zł");

            Console.ReadLine();
        }
    }
}