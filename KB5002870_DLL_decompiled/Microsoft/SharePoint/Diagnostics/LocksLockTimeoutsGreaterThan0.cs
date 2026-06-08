using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class LocksLockTimeoutsGreaterThan0 : SqlExtendedEvent
{
	public ulong Count { get; set; }

	public ulong LockType { get; set; }

	public override string EventName => "sqlserver.locks_lock_timeouts_greater_than_0";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Count = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			LockType = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
