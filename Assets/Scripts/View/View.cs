using UnityEngine;
using System;
using Assets.Scripts.View.StatusTable;
using System.IO;
using System.Text;

namespace Assets.Scripts.View
{
	public class View : IDisposable, IView
	{
		private static Lazy<View> _lazy = new Lazy<View>(() => new View(), isThreadSafe: true);
		public static View Instance => _lazy.Value;

		// テーブル
		IStatusTables statusTable;


		public void Dispose()
		{

		}

		private View()
		{
			statusTable = FactoryStatusTable.GetInstance();
		}

		/// <summary>
		/// 情報の更新通知
		/// </summary>
		/// <param name="arg">通知する情報</param>
		public void Update(ViewUpdateData arg)
		{
			ISystemDatas sd = FactorySystemDatas.Create();

			// 各テーブルの情報を更新する（スタブ設定時はスタブ側に書く）
			ISystemTable systemTable = statusTable.SystemTbl;
			systemTable.SetUpdateTime(sd.GetSystemDate());
			systemTable.SetNowBehavior(arg.BehaviorId, arg.BehaviorName);
			systemTable.SetSunTimes(arg.SunRiseTime, arg.SunSetTime);
			systemTable.SetNowWeather(arg.NowWeather);

			UnityEngine.Debug.Log("View Update Executed");

#if UNITY_EDITOR
			StringBuilder sb = new();

			string json = JsonUtility.ToJson(systemTable);

			sb.Append(json);

			using (StreamWriter sw = new("viewupdatelog.txt", true))
			{
				sw.WriteLine(json);
				sw.WriteLine();
				UnityEngine.Debug.Log("View Log Wrote");
			}
#endif
		}
	}
}
