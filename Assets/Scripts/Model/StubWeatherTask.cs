using System;

namespace Assets.Scripts.Model.ForDebug
{
	internal class StubWeatherTask : IWeatherTask
	{
		public static int WeatherIdForDebug { get; set; } = 800;
		public static DateTimeOffset SunsetTimeForDebug { get; set; } = DateTimeOffset.Now.AddHours(6);

		private static Lazy<StubWeatherTask> _lazy = new Lazy<StubWeatherTask>(() => new StubWeatherTask(), isThreadSafe: true);
		public static StubWeatherTask Instance => _lazy.Value;

		public void SetInitialData(string apiKey, string cityName)
		{
			// デバッグ用モック実装
		}

		public int GetWeatherId()
		{
			// デバッグ用モック実装
			return 800; // 晴天を示すID
		}

		public DateTimeOffset GetSunsetTime()
		{
			// デバッグ用モック実装
			return DateTimeOffset.Now.Date.AddHours(19); // 19時
		}

        public DateTimeOffset GetSunriseTime()
		{
            // デバッグ用モック実装
            return DateTimeOffset.Now.Date.AddHours(6); // 6時
        }

        public void Dispose()
		{
			// デバッグ用モック実装
		}
	}
}
