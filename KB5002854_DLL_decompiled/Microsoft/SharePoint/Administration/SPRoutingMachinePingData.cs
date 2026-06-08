using System;

namespace Microsoft.SharePoint.Administration;

internal class SPRoutingMachinePingData : IComparable
{
	public DateTime RemovedTime { get; set; }

	public int LastLogLevel { get; set; }

	public string MachineName { get; set; }

	public int CompareTo(object obj)
	{
		if (!(obj is SPRoutingMachinePingData sPRoutingMachinePingData))
		{
			return 1;
		}
		return RemovedTime.CompareTo(sPRoutingMachinePingData.RemovedTime);
	}
}
