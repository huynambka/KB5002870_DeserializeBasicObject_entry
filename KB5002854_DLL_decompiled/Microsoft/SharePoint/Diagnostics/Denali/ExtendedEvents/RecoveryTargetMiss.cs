using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RecoveryTargetMiss : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong TargetTime { get; set; }

	public ulong DirtyPageReadTime { get; set; }

	public ulong DirtyPageCount { get; set; }

	public override string EventName => "sqlserver.recovery_target_miss";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			TargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			DirtyPageReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			DirtyPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
