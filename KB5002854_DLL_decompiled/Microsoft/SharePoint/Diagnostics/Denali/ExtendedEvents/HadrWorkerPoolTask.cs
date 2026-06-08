using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrWorkerPoolTask : SqlDenaliExtendedEvent
{
	public string TaskId { get; set; }

	public uint ThreadId { get; set; }

	public uint Status { get; set; }

	public uint WaitTime { get; set; }

	public SqlserverHadrThreadPoolTaskType TaskType { get; set; }

	public SqlserverHadrThreadPoolTaskState TaskState { get; set; }

	public override string EventName => "sqlserver.hadr_worker_pool_task";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			TaskId = value;
			break;
		case 1:
			ThreadId = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			Status = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			WaitTime = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 4:
			TaskType = (SqlserverHadrThreadPoolTaskType)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		case 5:
			TaskState = (SqlserverHadrThreadPoolTaskState)Convert.ToInt32(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
