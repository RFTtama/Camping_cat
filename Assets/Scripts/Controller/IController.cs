using System;
using Assets.Scripts.View;

namespace Assets.Scripts.Controller
{
	public interface IController : IDisposable
	{
		/// <summary>
		/// 初期化処理
		/// </summary>
		/// <param name="view">viewのインスタンス</param>
		/// <param name="model">modelのインスタンス</param>
		public void Initialize(IView view, IModel model);
	}
}
