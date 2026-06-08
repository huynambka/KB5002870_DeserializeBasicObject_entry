using System;

namespace Microsoft.Ceres.InteractionEngine.Processing.BuiltIn.Parsing.Kql;

public class TimeZoneInfoWrapper : ITimeZoneConverter
{
	private readonly TimeZoneInfo tzInfo;

	public TimeZoneInfoWrapper(TimeZoneInfo tzInfo)
	{
		if (tzInfo == null)
		{
			throw new ArgumentNullException("tzInfo");
		}
		this.tzInfo = tzInfo;
	}

	public DateTime LocalTimeToUtc(DateTime dateTime)
	{
		return TimeZoneInfo.ConvertTimeToUtc(dateTime, tzInfo);
	}

	public DateTime UtcToLocalTime(DateTime dateTime)
	{
		return TimeZoneInfo.ConvertTimeFromUtc(dateTime, tzInfo);
	}
}
