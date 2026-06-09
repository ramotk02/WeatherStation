using System;


namespace WeatherStation
{
    class DisplayObserver : IObserver
    {
        public void Update(int windSpeed)
        {
            Console.WriteLine("Display: " + windSpeed);
        }
    }
}
