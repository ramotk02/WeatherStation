using System;

namespace WeatherStation
{
    public interface IObserver
    {
        void Update(int windSpeed);
    }
}
