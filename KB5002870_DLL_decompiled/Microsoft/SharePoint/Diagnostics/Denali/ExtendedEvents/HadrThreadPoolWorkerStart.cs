using System;
using System.Globalization;

namespace Microsoft.SharePoint.Diagnostics.Denali.ExtendedEvents;

internal sealed class HadrThreadPoolWorkerStart : SqlDenaliExtendedEvent
{
	public uint WorkerLimit { get; set; }

	public uint IdleWorkers { get; set; }

	public uint ActiveWorkers { get; set; }

	public bool WorkerStartSuccess { get; set; }

	public override string EventName => "sqlserver.hadr_thread_pool_worker_start";

	public override void SetData(int id, string value)
	{
		switch (id)
		{
		case 0:
			WorkerLimit = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 1:
			IdleWorkers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 2:
			ActiveWorkers = Convert.ToUInt32(value, CultureInfo.InvariantCulture);
			break;
		case 3:
			WorkerStartSuccess = Convert.ToBoolean(value, CultureInfo.InvariantCulture);
			break;
		}
	}
}
