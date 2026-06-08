using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class LatchSuspendWarning : SqlDenaliExtendedEvent
{
	public string Address { get; set; }

	public SqlserverLatchMode Mode { get; set; }

	public SqlserverLatchClass Class { get; set; }

	public uint KeepCount { get; set; }

	public uint SharedCount { get; set; }

	public uint UpdateCount { get; set; }

	public uint ExclusiveCount { get; set; }

	public uint DestroyCount { get; set; }

	public bool HasWaiters { get; set; }

	public bool IsSuperlatch { get; set; }

	public bool IsPoisoned { get; set; }

	public ulong Duration { get; set; }

	public uint DatabaseId { get; set; }

	public ushort FileId { get; set; }

	public uint PageId { get; set; }

	public string TaskOwner { get; set; }

	public bool ContinueWait { get; set; }

	public override string EventName => "sqlserver.latch_suspend_warning";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = value;
			break;
		case 1:
			Mode = (SqlserverLatchMode)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 12:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 13:
			FileId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 14:
			PageId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 15:
			TaskOwner = value;
			break;
		case 16:
			ContinueWait = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
