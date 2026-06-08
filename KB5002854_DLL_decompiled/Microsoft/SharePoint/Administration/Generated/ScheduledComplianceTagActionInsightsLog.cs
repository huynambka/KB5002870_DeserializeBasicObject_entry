using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ScheduledComplianceTagActionInsightsLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TenantId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid TagId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TagName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool AutoDelete { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockDelete { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool BlockEdit { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int TagDuration { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ReviewerEmail { get; private set; }

	public ScheduledComplianceTagActionInsightsLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantId", out var value) && value is Guid)
		{
			TenantId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TagId", out value) && value is Guid)
		{
			TagId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("TagName", out value))
		{
			TagName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("AutoDelete", out value) && value is bool)
		{
			AutoDelete = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockDelete", out value) && value is bool)
		{
			BlockDelete = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("BlockEdit", out value) && value is bool)
		{
			BlockEdit = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("TagDuration", out value) && value is int)
		{
			TagDuration = (int)value;
		}
		if (entry.CustomProperties.TryGetValue("ReviewerEmail", out value))
		{
			ReviewerEmail = value as string;
		}
	}
}
