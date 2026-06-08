using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics;

internal sealed class LatchPromoted : SqlExtendedEvent
{
	public long Address { get; set; }

	public SqlserverLatchClass Class { get; set; }

	public uint KeepCount { get; set; }

	public uint SharedCount { get; set; }

	public uint UpdateCount { get; set; }

	public uint ExclusiveCount { get; set; }

	public uint DestroyCount { get; set; }

	public bool HasWaiters { get; set; }

	public bool IsSuperlatch { get; set; }

	public bool IsPoisoned { get; set; }

	public override string EventName => "sqlserver.latch_promoted";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Address = Convert.ToInt64(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			Class = (SqlserverLatchClass)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			KeepCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			SharedCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			UpdateCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			ExclusiveCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			DestroyCount = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			HasWaiters = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			IsSuperlatch = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			IsPoisoned = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
