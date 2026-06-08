using System;
using Microsoft.SharePoint;
using Microsoft.SharePoint.AzureTelemetry;

namespace Microsoft.FileServices;

internal class AzureTelemetryMonitoredScope : SPAzureTelemetryMonitoredScope, IAzureTelemetryMonitoredScope, IDisposable
{
	private const string TenantId = "Microsoft_FileServices";

	private const string WorkloadId = "SPO-FilesAPI";

	protected override bool IsEnabled => SPGlobal.IsSPO;

	internal AzureTelemetryMonitoredScope(string stage)
		: base("Microsoft_FileServices", "SPO-FilesAPI", stage)
	{
	}
}
