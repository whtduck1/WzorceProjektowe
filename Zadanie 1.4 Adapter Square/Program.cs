using System;

namespace AdapterKwadrat
{
    class Square
    {
        public double Side { get; set; }

        public Square(double side)
        {
            Side = side;
        }
    }

    interface IShape
    {
        double GetArea();
    }

    class SquareAdapter : IShape
    {
        private Square _square;

        public SquareAdapter(Square square)
        {
            _square = square;
        }

        public double GetArea()
        {
            return _square.Side * _square.Side;
        }
    }

    class Program
    {
        static void DrukowaniePola(IShape shape)
        {
            Console.WriteLine("Pole powierzchni wynosi: " + shape.GetArea());
        }

        static void Main()
        {
            Square kwadrat = new Square(5);
            SquareAdapter adapter = new SquareAdapter(kwadrat);

            DrukowaniePola(adapter);

            Console.ReadLine();
        }
    }
}