using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class CpuThresholdExceeded : SqlDenaliExtendedEvent
{
	public ulong CpuTime { get; set; }

	public short SessionId { get; set; }

	public uint GroupId { get; set; }

	public override string EventName => "sqlserver.cpu_threshold_exceeded";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			SessionId = Convert.ToInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			GroupId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
