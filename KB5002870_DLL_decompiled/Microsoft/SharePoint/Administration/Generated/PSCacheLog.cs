using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class PSCacheLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LoggingKey { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string CacheContainer { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsCacheHit { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int DurationMilliseconds { get; private set; }

	public PSCacheLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("LoggingKey", out var value))
		{
			LoggingKey = value as string;
		}
		if (entry.CustomProperties.TryGetValue("CacheContainer", out value))
		{
			CacheContainer = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsCacheHit", out value) && value is bool)
		{
			IsCacheHit = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("DurationMilliseconds", out value) && value is int)
		{
			DurationMilliseconds = (int)value;
		}
	}
}
