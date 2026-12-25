using System;

namespace Assets.Scripts.View.StatusTable
{
	internal class StubSystemTable : ISystemTable
	{
		private static Lazy<StubSystemTable> _lazy = new Lazy<StubSystemTable>(() => new(), isThreadSafe: true);
		public static ISystemTable Instance => _lazy.Value;

		private StubSystemTable()
		{

		}

		/// <summary>
		/// 情報更新時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetUpdateTime()
		{
			return DateTime.Now.Date.AddHours(6).AddMinutes(0);
		}

		/// <summary>
		/// 現在の指示行動を取得する
		/// </summary>
		/// <returns></returns>
		public BehaviorId GetNowBehaviorId()
		{
			return BehaviorId.Idle;
		}

		/// <summary>
		/// 現在の指示行動名を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowBehaviorName()
		{
			return BehaviorId.Idle.ToString();
		}

		/// <summary>
		/// 日の入りの時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunSetTime()
		{
			return DateTime.Now.Date.AddHours(19);
		}

		/// <summary>
		/// 日の出の時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunRiseTime()
		{
			return DateTime.Now.Date.AddHours(6);
		}

		/// <summary>
		/// 天気を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowWeather()
		{
			return "Clear";
		}

		// スタブは固定値を返すため、更新は受け付けない
		public void SetUpdateTime(DateTime updateTime) { }
		public void SetNowBehavior(BehaviorId behaviorId, string behaviorName) { }
		public void SetSunTimes(DateTime sunRiseTime, DateTime sunSetTime) { }
		public void SetNowWeather(string nowWeather) { }
	}
}
