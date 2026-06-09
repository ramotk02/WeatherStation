using WeatherStation;

namespace WeatherStation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            WeatherStation station = new WeatherStation();

            station.CheckWindSpeed(40);
            station.CheckWindSpeed(85);
            station.CheckWindSpeed(120);

            Console.ReadLine();
        }
    }
}