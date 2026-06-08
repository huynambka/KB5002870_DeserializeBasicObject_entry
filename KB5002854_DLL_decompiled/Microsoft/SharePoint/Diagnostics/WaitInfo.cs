using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class WaitInfo : SqlExtendedEvent
{
	public SqlosWaitTypes WaitType { get; set; }

	public SqlosEventOpcode Opcode { get; set; }

	public ulong Duration { get; set; }

	public ulong MaxDuration { get; set; }

	public ulong TotalDuration { get; set; }

	public ulong SignalDuration { get; set; }

	public ulong CompletedCount { get; set; }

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
			MaxDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TotalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			SignalDuration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			CompletedCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
