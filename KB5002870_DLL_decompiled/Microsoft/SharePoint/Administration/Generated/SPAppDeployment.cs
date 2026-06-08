using System;
using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class SPAppDeployment : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string Operation { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string ErrorMessage { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPAppInstanceAppTitle { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPAppInstanceInstallationLocaleSettings { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SPAppInstanceSiteId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SPAppInstanceWebId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPAppAssetId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public Guid SPAppProductId { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPAppSource { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string SPAppVersionString { get; private set; }

	public SPAppDeployment(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("Operation", out var value))
		{
			Operation = value as string;
		}
		if (entry.CustomProperties.TryGetValue("ErrorMessage", out value))
		{
			ErrorMessage = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPAppInstanceAppTitle", out value))
		{
			SPAppInstanceAppTitle = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPAppInstanceInstallationLocaleSettings", out value))
		{
			SPAppInstanceInstallationLocaleSettings = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPAppInstanceSiteId", out value) && value is Guid)
		{
			SPAppInstanceSiteId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SPAppInstanceWebId", out value) && value is Guid)
		{
			SPAppInstanceWebId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SPAppAssetId", out value))
		{
			SPAppAssetId = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPAppProductId", out value) && value is Guid)
		{
			SPAppProductId = (Guid)value;
		}
		if (entry.CustomProperties.TryGetValue("SPAppSource", out value))
		{
			SPAppSource = value as string;
		}
		if (entry.CustomProperties.TryGetValue("SPAppVersionString", out value))
		{
			SPAppVersionString = value as string;
		}
	}
}
