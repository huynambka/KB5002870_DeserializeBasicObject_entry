namespace Cobalt;

public static class HostBlobStoreMetricsExt
{
	public static ulong GetEffectiveSize(ulong size, ulong granularity)
	{
		checked
		{
			if (size != 0)
			{
				if (size <= ulong.MaxValue - granularity)
				{
					return (unchecked(checked(size - 1) / granularity) + 1) * granularity;
				}
				return ulong.MaxValue;
			}
			return 0uL;
		}
	}
}
