using System;


namespace WeatherStation
{
    class AlarmObserver : IObserver
    {
        public void Update(int windSpeed)
        {
            Console.WriteLine("Alarm!");
        }
    }
}
