using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PerfobjectProcess : SqlDenaliExtendedEvent
{
	public ulong PercentPrivilegedTime { get; set; }

	public ulong PercentProcessorTime { get; set; }

	public ulong PercentUserTime { get; set; }

	public ulong VirtualBytes { get; set; }

	public ulong VirtualBytesPeak { get; set; }

	public ulong WorkingSet { get; set; }

	public ulong WorkingSetPrivate { get; set; }

	public ulong WorkingSetPeak { get; set; }

	public string InstanceName { get; set; }

	public override string EventName => "sqlserver.perfobject_process";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PercentPrivilegedTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			PercentProcessorTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			PercentUserTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			VirtualBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			VirtualBytesPeak = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			WorkingSet = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			WorkingSetPrivate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			WorkingSetPeak = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			InstanceName = value;
			break;
		}
	}
}
