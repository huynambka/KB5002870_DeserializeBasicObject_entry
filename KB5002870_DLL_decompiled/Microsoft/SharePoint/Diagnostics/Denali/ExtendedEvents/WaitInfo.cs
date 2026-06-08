using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class WaitInfo : SqlDenaliExtendedEvent
{
	public SqlosWaitTypes WaitType { get; set; }

	public SqlosEventOpcode Opcode { get; set; }

	public ulong Duration { get; set; }

	public ulong SignalDuration { get; set; }

	public override string EventName => "sqlos.wait_info";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WaitType = (SqlosWaitTypes)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Opcode = (SqlosEventOpcode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SignalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
