using System;


namespace WeatherStation
{
	class WeatherStation()
	{
		public void CheckWindSpeed (int windSpeed)
        {
            if (windSpeed >= 80)
            {
                DisplayObserver d = new DisplayObserver();
                AlarmObserver a = new AlarmObserver();
                LoggerObserver l = new LoggerObserver();

                d.Update(windSpeed);
                a.Update(windSpeed);
                l.Update(windSpeed);
            }
            else
            {
                Console.WriteLine("Wind unkritisch");
            }
        }
	}
}
