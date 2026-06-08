using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectDiagnosticTimephasedError : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteSubscriptionId2 { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Store { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ProjectUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ObjectType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ObjectUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SubObjectType { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SubObjectUid { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public DateTime SegmentStart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorTagAsString { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public long ErrorTag { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorText { get; private set; }

	public ProjectDiagnosticTimephasedError(SPLogEventUsageEntry entry)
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
		if (entry.CustomProperties.TryGetValue("Store", out value))
		{
			Store = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ProjectUid", out value) && value is Guid)
		{
			ProjectUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ObjectType", out value))
		{
			ObjectType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ObjectUid", out value) && value is Guid)
		{
			ObjectUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SubObjectType", out value))
		{
			SubObjectType = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SubObjectUid", out value) && value is Guid)
		{
			SubObjectUid = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SegmentStart", out value) && value is DateTime)
		{
			SegmentStart = (DateTime)value;
		}
		if (entry.CustomProperties.TryGetValue("ErrorTagAsString", out value))
		{
			ErrorTagAsString = value as string;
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
