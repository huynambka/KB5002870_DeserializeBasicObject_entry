using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.Microfeed;

internal class SPMicroblogUsageMonitoredScope : SPMonitoredScope
{
	internal Microsoft.Office.Server.Microfeed.SPMicroblogUsageEntry TelemetryEntry
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	internal SPMicroblogUsageMonitoredScope(string name)
	{
	}

	internal SPMicroblogUsageMonitoredScope(string name, Microsoft.Office.Server.Microfeed.SPMicroblogUsageField durationFieldName)
	{
	}

	protected override void OnDisposing()
	{
	}
}
