using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class SchedulerCreated : SqlDenaliExtendedEvent
{
	public uint Id { get; set; }

	public ushort NodeId { get; set; }

	public SqlosWorkerType WorkerType { get; set; }

	public uint Priority { get; set; }

	public ulong AffinityMask { get; set; }

	public uint IdealWorkerLimit { get; set; }

	public bool IsHidden { get; set; }

	public override string EventName => "sqlos.scheduler_created";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			Id = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			NodeId = Convert.ToUInt16(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			WorkerType = (SqlosWorkerType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			Priority = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			AffinityMask = Convert.ToUInt64(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			IdealWorkerLimit = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 6:
			IsHidden = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
