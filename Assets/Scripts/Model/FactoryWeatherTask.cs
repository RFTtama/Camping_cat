using Assets.Scripts.Model.ForDebug;

namespace Assets.Scripts.Model
{
	internal static class FactoryWeatherTask
	{
		public static IWeatherTask Create()
		{
			if (DebugSettings.WEATHER_TASK_STUB)
			{
				return StubWeatherTask.Instance;
			}
            return WeatherTask.Instance;

        }
    }
}
