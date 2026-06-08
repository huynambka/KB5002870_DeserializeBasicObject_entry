using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPHoldInfo : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid HoldId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid CaseId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime HoldAddedDate { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime HoldDeletedDate { get; private set; }

	public SPHoldInfo(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("HoldId", out value) && value is Guid)
		{
			HoldId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("CaseId", out value) && value is Guid)
		{
			CaseId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("HoldAddedDate", out value) && value is DateTime)
		{
			HoldAddedDate = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("HoldDeletedDate", out value) && value is DateTime)
		{
			HoldDeletedDate = (DateTime)value;
		}
	}
}
