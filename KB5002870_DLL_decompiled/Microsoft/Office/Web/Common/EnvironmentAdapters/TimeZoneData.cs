using System;

namespace Microsoft.Office.Web.Common.EnvironmentAdapters;

public class TimeZoneData
{
	public TimeZoneInfo TimeZoneInfoObject { get; private set; }

	public TimeZoneInfo.AdjustmentRule AdjustmentRule { get; private set; }

	public TimeZoneData(TimeZoneInfo timeZoneInfo, TimeZoneInfo.AdjustmentRule currentRule)
	{
		TimeZoneInfoObject = timeZoneInfo;
		AdjustmentRule = currentRule;
	}
}
