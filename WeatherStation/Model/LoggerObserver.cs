using System;


namespace WeatherStation
{
    class LoggerObserver : IObserver
    {
        public void Update(int windSpeed)
        {
            Console.WriteLine("Log gespeichert");
        }
    }
}
