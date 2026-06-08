using System;

namespace Microsoft.Ceres.NlpBase.Dictionaries;

public static class SystemTime
{
	private static Func<DateTime> utcNow = () => DateTime.UtcNow;

	public static Func<DateTime> UtcNow
	{
		get
		{
			return utcNow;
		}
		set
		{
			utcNow = value;
		}
	}
}
