using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectUsageData : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Action { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Entity { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Source { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid EntityUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PropertyBag { get; private set; }

	public ProjectUsageData(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Action", out value))
		{
			Action = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Entity", out value))
		{
			Entity = value as string;
		}
		if (entry.CustomProperties.TryGetValue("Source", out value))
		{
			Source = value as string;
		}
		if (entry.CustomProperties.TryGetValue("EntityUid", out value) && value is Guid)
		{
			EntityUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PropertyBag", out value))
		{
			PropertyBag = value as string;
		}
	}
}
