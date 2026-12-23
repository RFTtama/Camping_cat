namespace Assets.Scripts
{
	internal static class FactorySystemDatas
	{
		public static ISystemDatas Create()
		{
			if (DebugSettings.SYSTEM_DATA_STUB)
			{
				return StubSystemDatas.Instance;
			}

			return SystemDatas.Instance;
		}
	}
}
