using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class RecoveryIncrementalCheckpoint : SqlDenaliExtendedEvent
{
	public uint DatabaseId { get; set; }

	public ulong RecoveryLogBytes { get; set; }

	public ulong RecoveryLogReadTimeEstimate { get; set; }

	public ulong RecoveryLogTargetTime { get; set; }

	public ulong DirtyPageReadTime { get; set; }

	public ulong DirtyPageCount { get; set; }

	public ulong DirtyPageTargetTime { get; set; }

	public ulong PageWritesLogged { get; set; }

	public ulong PageWritesNotLogged { get; set; }

	public override string EventName => "sqlserver.recovery_incremental_checkpoint";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			RecoveryLogBytes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			RecoveryLogReadTimeEstimate = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			RecoveryLogTargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			DirtyPageReadTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			DirtyPageCount = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DirtyPageTargetTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			PageWritesLogged = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			PageWritesNotLogged = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
