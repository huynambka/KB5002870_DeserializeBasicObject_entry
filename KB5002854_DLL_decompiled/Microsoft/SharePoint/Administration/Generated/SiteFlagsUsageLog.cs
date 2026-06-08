using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SiteFlagsUsageLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long UserId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PropertyName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PropertyOldValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long PropertyNewValue { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ProcessName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ProcessId { get; private set; }

	public SiteFlagsUsageLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("UserId", out var value) && value is long)
		{
			UserId = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PropertyName", out value))
		{
			PropertyName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PropertyOldValue", out value) && value is long)
		{
			PropertyOldValue = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("PropertyNewValue", out value) && value is long)
		{
			PropertyNewValue = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ProcessName", out value))
		{
			ProcessName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProcessId", out value) && value is long)
		{
			ProcessId = (long)value;
		}
	}
}
