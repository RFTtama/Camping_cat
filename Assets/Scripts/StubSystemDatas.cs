using System;

namespace Assets.Scripts
{
	internal class StubSystemDatas : ISystemDatas
	{
		private static Lazy<StubSystemDatas> _lazy = new Lazy<StubSystemDatas>(() => new(), isThreadSafe: true);
		public static ISystemDatas Instance => _lazy.Value;

		private StubSystemDatas() { }

		/// <summary>
		/// システム上の時間情報を取得する
		/// </summary>
		/// <returns>時間情報</returns>
		public DateTime GetSystemDate()
		{
			return DateTime.Now.Date.AddHours(19);
		}
	}
}
