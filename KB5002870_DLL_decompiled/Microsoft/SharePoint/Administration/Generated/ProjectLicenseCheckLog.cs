using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectLicenseCheckLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Method { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string LicenseName { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SiteId { get; private set; }

	public ProjectLicenseCheckLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Method", out var value))
		{
			Method = value as string;
		}
		if (entry.CustomProperties.TryGetValue("LicenseName", out value))
		{
			LicenseName = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SiteId", out value) && value is Guid)
		{
			SiteId = (Guid)value;
		}
	}
}
