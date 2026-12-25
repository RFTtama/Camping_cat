using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using System.Text;

namespace Assets.Scripts.Model
{
	public class BehaviorTask : IDisposable
	{
		private static Lazy<BehaviorTask> _lazy = CreateLazy();

		private static Lazy<BehaviorTask> CreateLazy() => new Lazy<BehaviorTask>(() => new BehaviorTask(), isThreadSafe: true);
		public static BehaviorTask Instance => _lazy.Value;
		private IWeatherTask _weatherTask;
		private System.Threading.Timer _timer;

		//変数
		private int _currentWeather = -1;
		private DateTime _finalCalcTime = new DateTime();

		//定数
		private const string CONFIG_FILE = "config.json";
		private const int INTERVAL = 5000;

		// 1日を10分刻みの枠で表す（144枠）
		private const int MINUTES_PER_SLOT = 10;
		private const int SLOTS_PER_DAY = 24 * 60 / MINUTES_PER_SLOT;

		// 固定行動の枠番号（枠番号 * 10分 = 時刻）
		private const int MORNING_SLEEP_END = 42;    // 7:00まで睡眠
		private const int NIGHT_SLEEP_START = 138;   // 23:00から睡眠
		private const int BREAKFAST_START = 45;      // 7:30
		private const int BREAKFAST_END = 48;        // 8:00
		private const int LUNCH_START = 72;          // 12:00
		private const int LUNCH_END = 75;            // 12:30
		private const int DINNER_START = 114;        // 19:00
		private const int DINNER_END = 117;          // 19:30

		private DateTime DateTimeNow => FactorySystemDatas.Create().GetSystemDate();

		//シリアライズ用設定クラス
		[Serializable]
		private class Config
		{
			public string apiKey;
			public string city;
		}

		private BehaviorTask()
		{
			try
			{
				//設定ファイル読み込み
				string json = string.Empty;
				using (StreamReader sr = new StreamReader(CONFIG_FILE))
				{
					json = sr.ReadToEnd();
				}
				Config cfg = JsonUtility.FromJson<Config>(json);
				_weatherTask = FactoryWeatherTask.Create();
				_weatherTask.SetInitialData(cfg.apiKey, cfg.city);

				//今日の行動リスト初期化
				_todayBehavior = new BehaviorId[SLOTS_PER_DAY];
				Array.Fill(_todayBehavior, BehaviorId.Idle);

				//行動決定関数群初期化
				BehaviorDecideFuncs = new Action[]
				{
				SleepLayer,
				MealLayer,
				FuelFireLayer,
				RandomBehaviorLayer,
				};

				_timer = new System.Threading.Timer(TimerFunc, null, INTERVAL, INTERVAL);
			}
			catch (FileNotFoundException)
			{
				//設定ファイルが無い場合はデフォルトで作成
				using (StreamWriter sw = new StreamWriter(CONFIG_FILE, false))
				{
					sw.Write(JsonUtility.ToJson(new Config()));
				}
				UnityEngine.Debug.LogError($"Config file not found");
			}
		}

		//行動決定処理系

		//行動構造体
		private struct Behavior
		{
			public BehaviorId Id;
			public int Weight;
			public ulong Weather;
			public int MinTime;
			public int MaxTime;
		}

		//ランダム行動リスト
		private readonly Behavior[] Behaviors =
		{
		new Behavior{ Id = BehaviorId.FetchFirewood,     Weight = 5,
			Weather = (ulong)(WeatherCondition.Mist | WeatherCondition.Clear | WeatherCondition.Clouds),
			MinTime = 6, MaxTime = 12 },

		new Behavior{ Id = BehaviorId.Stroll,            Weight = 15,
			Weather = (ulong)(WeatherCondition.Mist | WeatherCondition.Clear | WeatherCondition.Clouds),
			MinTime = 3, MaxTime = 18 },

		new Behavior{ Id = BehaviorId.StrollInRain,      Weight = 15,
			Weather = (ulong)(WeatherCondition.Drizzle | WeatherCondition.Rain | WeatherCondition.Snow),
			MinTime = 3, MaxTime = 18 },

		new Behavior{ Id = BehaviorId.Sunbathing,        Weight = 10,
			Weather = (ulong)(WeatherCondition.Clear),
			MinTime = 3, MaxTime = 6 },

		new Behavior{ Id = BehaviorId.ReadBook,          Weight = 10,
			Weather = (ulong)(WeatherCondition.Clear | WeatherCondition.Clouds),
			MinTime = 1, MaxTime = 18 },

		new Behavior{ Id = BehaviorId.Grooming,         Weight = 5,
			Weather = (ulong)(WeatherCondition.All),
			MinTime = 1, MaxTime = 1 },

		new Behavior{ Id = BehaviorId.WatchingOutside,   Weight = 5,
			Weather = (ulong)(WeatherCondition.Drizzle | WeatherCondition.Rain | WeatherCondition.Snow),
			MinTime = 1, MaxTime = 1 },
	};

		//今日の行動リスト
		private readonly BehaviorId[] _todayBehavior;

		//行動決定関数
		private readonly Action[] BehaviorDecideFuncs;

		//各行動レイヤー関数群

		/// <summary>
		/// 睡眠レイヤー
		/// </summary>
		private void SleepLayer()
		{
			//朝の睡眠時間を設定
			for (int i = 0; i < MORNING_SLEEP_END; i++)
			{
				if (BehaviorId.Idle == _todayBehavior[i])
				{
					_todayBehavior[i] = BehaviorId.Sleep;
				}
			}

			//夜の睡眠時間を設定
			for (int i = NIGHT_SLEEP_START; i < _todayBehavior.Length; i++)
			{
				if (BehaviorId.Idle == _todayBehavior[i])
				{
					_todayBehavior[i] = BehaviorId.Sleep;
				}
			}
		}

		/// <summary>
		/// 食事レイヤー
		/// </summary>
		private void MealLayer()
		{
			//朝食時間を設定
			for (int i = BREAKFAST_START; i < BREAKFAST_END; i++)
			{
				if (BehaviorId.Idle == _todayBehavior[i])
				{
					_todayBehavior[i] = BehaviorId.Breakfast;
				}
			}

			//昼食時間を設定
			for (int i = LUNCH_START; i < LUNCH_END; i++)
			{
				if (BehaviorId.Idle == _todayBehavior[i])
				{
					_todayBehavior[i] = BehaviorId.Lunch;
				}
			}

			//夕食時間を設定
			for (int i = DINNER_START; i < DINNER_END; i++)
			{
				if (BehaviorId.Idle == _todayBehavior[i])
				{
					_todayBehavior[i] = BehaviorId.Dinner;
				}
			}
		}

		/// <summary>
		/// 薪くべレイヤー
		/// </summary>
		private void FuelFireLayer()
		{
			//日の入り時間を薪くべ時間に設定
			DateTime sunset = _weatherTask.GetSunsetTime().DateTime;
			TimeSpan ts = sunset - sunset.Date;
			int sunsetIndex = (int)(ts.TotalMinutes / MINUTES_PER_SLOT);
			sunsetIndex = Math.Clamp(sunsetIndex, 0, _todayBehavior.Length - 1);

			//算出した日の入り時間が睡眠時間と被らないように調整
			while (sunsetIndex > 0 && _todayBehavior[sunsetIndex] != BehaviorId.Idle)
			{
				sunsetIndex--;
			}

			if (_todayBehavior[sunsetIndex] == BehaviorId.Idle)
			{
				_todayBehavior[sunsetIndex] = BehaviorId.FuelFire;
			}
		}

		/// <summary>
		/// ランダム行動レイヤー
		/// </summary>
		private void RandomBehaviorLayer()
		{
			int ind = (int)((DateTimeNow - DateTimeNow.Date).TotalMinutes / MINUTES_PER_SLOT);
			BehaviorId befBehavior = BehaviorId.Idle;

			while (true)
			{
				//次のアイドル時間帯を探す
				for (; ind < _todayBehavior.Length; ind++)
				{
					if (BehaviorId.Idle == _todayBehavior[ind])
					{
						break;
					}
					befBehavior = _todayBehavior[ind];
				}

				//アイドル時間を数える
				int toTime = 0;
				for (int i = ind; i < _todayBehavior.Length; i++)
				{
					toTime++;
					if (BehaviorId.Idle != _todayBehavior[i])
					{
						break;
					}
				}

				//アイドル時間が無ければ終了
				if (0 == toTime)
				{
					break;
				}

				List<Behavior> selectedBehaviors = new List<Behavior>();
				int totalWeight = 0;

				WeatherIdsUtil util = new WeatherIdsUtil(_currentWeather);
				foreach (Behavior behavior in Behaviors)
				{
					//対象の天候かつ、行動可能時間内かつ、直前の行動と異なる場合は選択肢に追加
					if ((0 != (behavior.Weather & (ulong)util.WeatherCondition)) && (behavior.MinTime <= toTime) && (behavior.Id != befBehavior))
					{
						selectedBehaviors.Add(behavior);
						totalWeight += behavior.Weight;
					}
				}

				//選択肢が無ければ次のアイドル時間帯へ
				if (selectedBehaviors.Count == 0)
				{
					ind += toTime;
					continue;
				}

				System.Random rand = new System.Random();
				int selected = rand.Next() % totalWeight;

				totalWeight = 0;
				Behavior finalBehavior = selectedBehaviors[0];

				//重み付け抽選
				foreach (Behavior behavior in selectedBehaviors)
				{
					totalWeight += behavior.Weight;
					if (selected <= totalWeight)
					{
						finalBehavior = behavior;
						break;
					}
				}

				//行動時間決定＆設定
				if (finalBehavior.MinTime == finalBehavior.MaxTime)
				{
					for (int i = ind; i < ind + finalBehavior.MaxTime; i++)
					{
						_todayBehavior[i] = finalBehavior.Id;
					}
				}
				else if (toTime <= finalBehavior.MaxTime)
				{
					for (int i = ind; i < (ind + toTime) - 1; i++)
					{
						_todayBehavior[i] = finalBehavior.Id;
					}
				}
				else
				{
					selected = rand.Next() % (finalBehavior.MaxTime - finalBehavior.MinTime);
					for (int i = ind; i < ind + selected; i++)
					{
						_todayBehavior[i] = finalBehavior.Id;
					}
				}
			}
		}

		/// <summary>
		/// 周期的に実行する関数
		/// </summary>
		private void TimerFunc(object state)
		{
			//天候が変わっていなければ何もしない
			if (_weatherTask.GetWeatherId() == _currentWeather) return;
			//日付が変わっていなければ何もしない
			if (_finalCalcTime.Day == DateTimeNow.Day) return;

			_currentWeather = _weatherTask.GetWeatherId();

			ClearWithoutCompatibleBehavior();

			try
			{
				//各行動レイヤー関数を実行
				UnityEngine.Debug.Log("Behavior Recalculation");
				foreach (Action func in BehaviorDecideFuncs)
				{
					func();
				}
				_finalCalcTime = DateTimeNow;

				// デバッグ用出力
				StringBuilder sb = new();
				List<string> tl = new();
				DateTime dt = FactorySystemDatas.Create().GetSystemDate().Date;
				for (int i = 0; i < _todayBehavior.Length; i++)
				{
					tl.Add($"{dt.AddMinutes(i * MINUTES_PER_SLOT):HH:mm}");
				}

				List<string> wr = new();
				foreach (BehaviorId id in _todayBehavior)
				{
					wr.Add(id.ToString());
				}
				for (int i = 0; i < tl.Count; i++)
				{
					sb.Append($"tm: {tl[i]} bh: {wr[i]}\n");
				}
				using (StreamWriter sw = new ("modelupdatelog.txt", true))
				{
					sw.WriteLine(FactorySystemDatas.Create().GetSystemDate().ToString());
					sw.WriteLine(sb.ToString());
					sw.WriteLine();
				}
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogError($"Behavior Recalculation Error: {ex.Message}");
			}
		}

		/// <summary>
		/// 現在の行動を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowBehavior()
		{
			return _todayBehavior[GetNowBehaviorInd()].ToString();
		}

		/// <summary>
		/// 現在の行動IDを取得する
		/// </summary>
		/// <returns></returns>
		public BehaviorId GetNowBehaviorId()
		{
			return _todayBehavior[GetNowBehaviorInd()];
		}

		/// <summary>
		/// 現在の行動インデックスを取得する
		/// </summary>
		/// <returns></returns>
		private int GetNowBehaviorInd()
		{
			return (int)((DateTimeNow - DateTimeNow.Date).TotalMinutes / MINUTES_PER_SLOT);
		}

		/// <summary>
		/// 対応していない行動をクリアする
		/// </summary>
		private void ClearWithoutCompatibleBehavior()
		{
			int ind = GetNowBehaviorInd();
			BehaviorId nowBehv = _todayBehavior[ind];

			WeatherIdsUtil util = new WeatherIdsUtil(_currentWeather);

			bool isCompatible = false;

			foreach (Behavior bh in Behaviors)
			{
				if (bh.Id == nowBehv)
				{
					if (0 < (bh.Weather & (ulong)util.WeatherCondition))
					{
						isCompatible = true;
					}
					break;
				}
			}

			for (int i = 0; i < _todayBehavior.Length; i++)
			{
				int selectedInd = (i + ind) % _todayBehavior.Length;
				if ((nowBehv != _todayBehavior[selectedInd]) && isCompatible)
				{
					isCompatible = false;
				}

				if (!isCompatible)
				{
					_todayBehavior[selectedInd] = BehaviorId.Idle;
				}
			}
		}

		/// <summary>
		/// 日の入時間取得
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunSetTime()
		{
			return _weatherTask.GetSunsetTime().DateTime;
		}

		/// <summary>
		/// 日の出時間取得
		/// </summary>
		/// <returns></returns>
		public DateTime GetSunRiseTime()
		{
			return _weatherTask.GetSunriseTime().DateTime;
		}

		/// <summary>
		/// 天気を取得する
		/// </summary>
		/// <returns></returns>
		public string GetNowWeather()
		{
			// APIのID（802等）をカテゴリ名（Clouds等）に変換する
			return new WeatherIdsUtil(_weatherTask.GetWeatherId()).WeatherId.ToString();
		}

		public void Dispose()
		{
			_timer?.Dispose();
			_weatherTask?.Dispose();
			_lazy = CreateLazy();
		}
	}
}