using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPModernGroup : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid GroupId { get; private set; }

	public SPModernGroup(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("GroupId", out value) && value is Guid)
		{
			GroupId = (Guid)value;
		}
	}
}
