using System;
using System.Collections.Generic;

namespace WeatherStationSystem
{
    interface IObserver
    {
        void Update(double temperature);
    }

    class WeatherStation
    {
        private List<IObserver> _observers = new List<IObserver>();
        private double _temperature;

        public void RegisterObserver(IObserver observer)
        {
            _observers.Add(observer);
        }

        public void RemoveObserver(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            foreach (var observer in _observers)
            {
                observer.Update(_temperature);
            }
        }

        public void SetTemperature(double temperature)
        {
            _temperature = temperature;
            NotifyObservers();
        }
    }

    class CurrentConditionsDisplay : IObserver
    {
        public void Update(double temperature)
        {
            Console.WriteLine($"[Current] Temperature: {temperature}°C");
        }
    }

    class ForecastDisplay : IObserver
    {
        public void Update(double temperature)
        {
            if (temperature > 20)
            {
                Console.WriteLine("[Forecast] Warm and Sunny");
            }
            else
            {
                Console.WriteLine("[Forecast] Cold and Rainy");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            WeatherStation station = new WeatherStation();

            CurrentConditionsDisplay currentDisplay = new CurrentConditionsDisplay();
            ForecastDisplay forecastDisplay = new ForecastDisplay();

            station.RegisterObserver(currentDisplay);
            station.RegisterObserver(forecastDisplay);
            station.SetTemperature(24.5);
            Console.WriteLine();

            station.SetTemperature(15.0);

            Console.ReadLine();
        }
    }
}