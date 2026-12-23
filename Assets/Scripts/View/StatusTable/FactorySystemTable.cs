namespace Assets.Scripts.View.StatusTable
{
	internal static class FactorySystemTable
	{
		public static ISystemTable Create()
		{
			if (DebugSettings.SYSTEM_TABLE_STUB)
			{
                return StubSystemTable.Instance;
            }
			return SystemTable.Instance;
		}
	}
}
