using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectDiagnosticAssert : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId2 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ProjectUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid AssignmentUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ErrorTag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorText { get; private set; }

	public ProjectDiagnosticAssert(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("SiteSubscriptionId2", out value) && value is Guid)
		{
			SiteSubscriptionId2 = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ProjectUid", out value) && value is Guid)
		{
			ProjectUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("AssignmentUid", out value) && value is Guid)
		{
			AssignmentUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorTag", out value) && value is long)
		{
			ErrorTag = (long)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorText", out value))
		{
			ErrorText = value as string;
		}
	}
}
