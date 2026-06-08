using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class Logout : SqlDenaliExtendedEvent
{
	public bool IsCached { get; set; }

	public bool IsDac { get; set; }

	public ulong Duration { get; set; }

	public ulong CpuTime { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public override string EventName => "sqlserver.logout";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			IsCached = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IsDac = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
