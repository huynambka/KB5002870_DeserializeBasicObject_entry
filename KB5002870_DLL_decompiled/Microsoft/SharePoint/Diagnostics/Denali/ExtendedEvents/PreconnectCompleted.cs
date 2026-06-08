using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class PreconnectCompleted : SqlDenaliExtendedEvent
{
	public SqlserverPreconnectType PreconnectType { get; set; }

	public uint DatabaseId { get; set; }

	public int ObjectId { get; set; }

	public SqlserverObjectType ObjectType { get; set; }

	public ulong Duration { get; set; }

	public ulong CpuTime { get; set; }

	public ulong PhysicalReads { get; set; }

	public ulong LogicalReads { get; set; }

	public ulong Writes { get; set; }

	public int ErrorNumber { get; set; }

	public int ErrorState { get; set; }

	public string ObjectName { get; set; }

	public string WorkloadGroupName { get; set; }

	public string DatabaseName { get; set; }

	public override string EventName => "sqlserver.preconnect_completed";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			PreconnectType = (SqlserverPreconnectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			DatabaseId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ObjectId = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			ObjectType = (SqlserverObjectType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			Duration = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			CpuTime = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			PhysicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 7:
			LogicalReads = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 8:
			Writes = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 9:
			ErrorNumber = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 10:
			ErrorState = Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 11:
			ObjectName = value;
			break;
		case 12:
			WorkloadGroupName = value;
			break;
		case 13:
			DatabaseName = value;
			break;
		}
	}
}
