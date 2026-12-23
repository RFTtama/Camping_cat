using System;

namespace Assets.Scripts.View.StatusTable
{
    [Serializable]
    public class SystemTable : ISystemTable
	{
		private static Lazy<SystemTable> _lazy = new Lazy<SystemTable>(() => new SystemTable(), isThreadSafe: true);
		public static SystemTable Instance => _lazy.Value;

		private SystemTable()
		{
			UpdateTime = new();
			NowBehaviorId = BehaviorId.Idle;
		}

		// 要素定義
		public string UpdateTimeString; //ログ用時間
        public string SunSetTimeString; //ログ用時間
        public string SunRiseTimeString; //ログ用時間

        public DateTime UpdateTime;

		public BehaviorId NowBehaviorId;

		public string NowBehaviorName;

		public DateTime SunSetTime;
		public DateTime SunRiseTime;

		public string NowWeather;


        // 取得関数

        /// <summary>
        /// 情報更新時間を取得する
        /// </summary>
        /// <returns></returns>
        public DateTime GetUpdateTime()
		{
			return UpdateTime;
		}

		/// <summary>
		/// 現在の指示行動を取得する
		/// </summary>
		/// <returns></returns>

		public BehaviorId GetNowBehaviorId()
		{
			return NowBehaviorId;
		}

		/// <summary>
		/// 現在の指示行動名を取得する
		/// </summary>
		/// <returns></returns>

		public string GetNowBehaviorName()
		{
			return NowBehaviorName;
		}

		/// <summary>
		/// 日の入りの時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunSetTime()
		{
			return SunSetTime;
		}

		/// <summary>
		/// 日の出の時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunRiseTime()
		{
			return SunRiseTime;
		}

		/// <summary>
		/// 天気を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowWeather()
		{
			return NowWeather;
		}

		public void SetUpdateTime(DateTime updateTime)
		{
			UpdateTime = updateTime;
			UpdateTimeString = updateTime.ToString();
		}

		public void SetNowBehavior(BehaviorId behaviorId, string behaviorName)
		{
			NowBehaviorId = behaviorId;
			NowBehaviorName = behaviorName;
		}

		public void SetSunTimes(DateTime sunRiseTime, DateTime sunSetTime)
		{
			SunRiseTime = sunRiseTime;
			SunSetTime = sunSetTime;
			SunRiseTimeString = sunRiseTime.ToString();
			SunSetTimeString = sunSetTime.ToString();
		}

		public void SetNowWeather(string nowWeather)
		{
			NowWeather = nowWeather;
		}
	}
}
