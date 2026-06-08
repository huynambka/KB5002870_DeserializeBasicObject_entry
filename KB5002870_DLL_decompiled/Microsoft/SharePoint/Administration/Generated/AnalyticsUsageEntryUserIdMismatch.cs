using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class AnalyticsUsageEntryUserIdMismatch : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool Anonymous { get; private set; }

	public AnalyticsUsageEntryUserIdMismatch(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Anonymous", out var value) && value is bool)
		{
			Anonymous = (bool)value;
		}
	}
}
