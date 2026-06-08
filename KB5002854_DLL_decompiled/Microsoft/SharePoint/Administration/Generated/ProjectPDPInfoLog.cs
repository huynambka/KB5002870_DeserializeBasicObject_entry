using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectPDPInfoLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid WebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid ProjectId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid PDPId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PDPName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PDPWebPartId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string PDPWebPartTypeName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public bool IsProjectWebPart { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SiteUrl { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public int PDPFieldCount { get; private set; }

	public ProjectPDPInfoLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("SiteId", out var value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("WebId", out value) && value is Guid)
		{
			WebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("ProjectId", out value) && value is Guid)
		{
			ProjectId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PDPId", out value) && value is Guid)
		{
			PDPId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("PDPName", out value))
		{
			PDPName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PDPWebPartId", out value))
		{
			PDPWebPartId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PDPWebPartTypeName", out value))
		{
			PDPWebPartTypeName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IsProjectWebPart", out value) && value is bool)
		{
			IsProjectWebPart = (bool)value;
		}
		if (entry.CustomProperties.TryGetValue("SiteUrl", out value))
		{
			SiteUrl = value as string;
		}
		if (entry.CustomProperties.TryGetValue("PDPFieldCount", out value) && value is int)
		{
			PDPFieldCount = (int)value;
		}
	}
}
