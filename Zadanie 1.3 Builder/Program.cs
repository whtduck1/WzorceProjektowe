using System;

namespace BuilderPizza
{
    class Pizza
    {
        public string Spod { get; set; } = "Brak";
        public string Wedlina { get; set; } = "Brak";
        public string Ser { get; set; } = "Brak";
        public string Warzywa { get; set; } = "Brak";
        public string Przyprawy { get; set; } = "Brak";

        public void PokazSkladniki()
        {
            Console.WriteLine($"Ciasto: {Spod} | Dodatki: {Wedlina}, {Ser}, {Warzywa}, {Przyprawy}");
        }
    }

    interface IPizzaBuilder
    {
        void Reset();
        void DodajSpod();
        void DodajWedline();
        void DodajSer();
        void DodajWarzywa();
        void DodajPrzyprawy();
        Pizza GetPizza();
    }

    class PizzaBuilder : IPizzaBuilder
    {
        private Pizza _pizza;

        public PizzaBuilder()
        {
            Reset();
        }

        public void Reset()
        {
            _pizza = new Pizza();
        }

        public void DodajSpod() => _pizza.Spod = "Cienkie";
        public void DodajWedline() => _pizza.Wedlina = "Szynka";
        public void DodajSer() => _pizza.Ser = "Mozzarella";
        public void DodajWarzywa() => _pizza.Warzywa = "Pieczarki";
        public void DodajPrzyprawy() => _pizza.Przyprawy = "Oregano";

        public Pizza GetPizza()
        {
            Pizza gotowaPizza = _pizza;
            Reset();
            return gotowaPizza;
        }
    }

    class Director
    {
        private IPizzaBuilder _builder;

        public Director(IPizzaBuilder builder)
        {
            _builder = builder;
        }

        public void ZbudujMargherite()
        {
            _builder.Reset();
            _builder.DodajSpod();
            _builder.DodajSer();
            _builder.DodajPrzyprawy();
        }

        public void ZbudujCapriciosa()
        {
            _builder.Reset();
            _builder.DodajSpod();
            _builder.DodajSer();
            _builder.DodajWedline();
            _builder.DodajWarzywa();
        }
    }

    class Program
    {
        static void Main()
        {
            PizzaBuilder builder = new PizzaBuilder();
            Director director = new Director(builder);

            Console.WriteLine("--- Margherita z menu ---");
            director.ZbudujMargherite();
            Pizza m = builder.GetPizza();
            m.PokazSkladniki();

            Console.WriteLine("\n--- Pizza wlasna ---");
            builder.Reset();
            builder.DodajSpod();
            builder.DodajWedline();
            Pizza w = builder.GetPizza();
            w.PokazSkladniki();

            Console.ReadLine();
        }
    }
}