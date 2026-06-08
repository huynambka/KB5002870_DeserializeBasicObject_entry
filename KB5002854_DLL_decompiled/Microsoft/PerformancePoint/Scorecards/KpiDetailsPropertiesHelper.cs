using System;
using System.Globalization;

namespace Microsoft.PerformancePoint.Scorecards;

public static class KpiDetailsPropertiesHelper
{
	public static string GetPropertyName(KpiDetailsProperties e)
	{
		return GetPropertyName(Enum.GetName(typeof(KpiDetailsProperties), e));
	}

	public static string GetPropertyName(string property)
	{
		return string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[2]
		{
			Constants.InternalProperty.ToString("N"),
			property
		});
	}
}
