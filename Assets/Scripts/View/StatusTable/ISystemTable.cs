using System;

namespace Assets.Scripts.View.StatusTable
{
	public interface ISystemTable
	{
		/// <summary>
		/// 情報更新時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetUpdateTime();
		/// <summary>
		/// 現在の指示行動を取得する
		/// </summary>
		/// <returns></returns>
		public BehaviorId GetNowBehaviorId();
		/// <summary>
		/// 現在の指示行動名を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowBehaviorName();
		/// <summary>
		/// 日の入りの時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunSetTime();
		/// <summary>
		/// 日の出の時間を取得する
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunRiseTime();
		/// <summary>
		/// 天気を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowWeather();

		// 情報の更新（スタブ実装では固定値を保つため何もしない）
		public void SetUpdateTime(DateTime updateTime);
		public void SetNowBehavior(BehaviorId behaviorId, string behaviorName);
		public void SetSunTimes(DateTime sunRiseTime, DateTime sunSetTime);
		public void SetNowWeather(string nowWeather);
	}
}
