namespace System.Web.OData;

internal class TimeZoneInfoHelper
{
	private static TimeZoneInfo _defaultTimeZoneInfo;

	public static TimeZoneInfo TimeZone
	{
		get
		{
			if (_defaultTimeZoneInfo == null)
			{
				return TimeZoneInfo.Local;
			}
			return _defaultTimeZoneInfo;
		}
		set
		{
			_defaultTimeZoneInfo = value;
		}
	}
}
