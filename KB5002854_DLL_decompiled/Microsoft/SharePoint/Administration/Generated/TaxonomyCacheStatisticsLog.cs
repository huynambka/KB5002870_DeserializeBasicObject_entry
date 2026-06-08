using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class TaxonomyCacheStatisticsLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ItemType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLookups { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CacheHits { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long CacheMisses { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long TotalLookupMilliseconds { get; private set; }

	public TaxonomyCacheStatisticsLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("ItemType", out var value))
		{
			ItemType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("TotalLookups", out value) && value is long)
		{
			TotalLookups = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CacheHits", out value) && value is long)
		{
			CacheHits = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("CacheMisses", out value) && value is long)
		{
			CacheMisses = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("TotalLookupMilliseconds", out value) && value is long)
		{
			TotalLookupMilliseconds = (long)value;
		}
	}
}
