using Cil;

namespace Microsoft.SharePoint.Administration.Generated;

internal class ProjectCircuitBreakerWarmUpLog : BaseSlapiEvent
{
	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string TenantHost { get; private set; }

	[LoggingField(/*Could not decode attribute arguments.*/)]
	public string IncomingUrl { get; private set; }

	public ProjectCircuitBreakerWarmUpLog(SPLogEventUsageEntry entry)
		: base(entry)
	{
		if (entry.CustomProperties.TryGetValue("TenantHost", out var value))
		{
			TenantHost = value as string;
		}
		if (entry.CustomProperties.TryGetValue("IncomingUrl", out value))
		{
			IncomingUrl = value as string;
		}
	}
}
